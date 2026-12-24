"""Local stock data sidecar for the MVVMBBasic ticker page.

Runs on the user's laptop only (127.0.0.1), never exposed to the network.
Primary source: yfinance. Fallback source: Twelve Data (API key below).
Cache TTL is 15 minutes so the laptop refreshes once per quarter hour
instead of once per open app.

Endpoints:
  GET /quote?symbol=AAPL     -> quote JSON for one symbol
  GET /search?q=apple        -> list of matching symbols
  GET /health                -> {"status":"ok","yfinance":bool,"twelvedata":bool}
"""

from __future__ import annotations

import json
import os
import time
import urllib.error
import urllib.parse
import urllib.request
from datetime import datetime, timezone
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

HOST = "127.0.0.1"
PORT = int(os.environ.get("STOCK_API_PORT", "8756"))
CACHE_TTL_SECONDS = 15 * 60
TWELVE_DATA_KEY = os.environ.get(
    "TWELVE_DATA_API_KEY", "870086cadadd4a96bc97f8257c68f76c"
)
TWELVE_DATA_BASE = "https://api.twelvedata.com"

HAS_YFINANCE = False
try:
    import yfinance as yf

    HAS_YFINANCE = True
except Exception:
    yf = None

_quote_cache: dict[str, tuple[float, dict]] = {}
_search_cache: dict[str, tuple[float, dict]] = {}


def _cache_get(cache: dict, key: str) -> dict | None:
    hit = cache.get(key)
    if not hit:
        return None
    stamped, payload = hit
    if time.time() - stamped > CACHE_TTL_SECONDS:
        cache.pop(key, None)
        return None
    return payload


def _cache_put(cache: dict, key: str, payload: dict) -> None:
    if len(cache) > 512:
        cache.clear()
    cache[key] = (time.time(), payload)


def _iso_now() -> str:
    return datetime.now(timezone.utc).isoformat(timespec="seconds")


def _num(value) -> float | None:
    try:
        parsed = float(value)
    except (TypeError, ValueError):
        return None
    return parsed


def _twelve_get(path: str, params: dict) -> dict | None:
    query = dict(params)
    query["apikey"] = TWELVE_DATA_KEY
    url = f"{TWELVE_DATA_BASE}/{path}?{urllib.parse.urlencode(query)}"
    try:
        with urllib.request.urlopen(url, timeout=20) as response:
            payload = json.loads(response.read().decode("utf-8"))
    except (urllib.error.URLError, TimeoutError, json.JSONDecodeError, OSError):
        return None
    if isinstance(payload, dict) and payload.get("status") == "error":
        return None
    return payload


def _quote_from_yfinance(symbol: str) -> dict | None:
    if not HAS_YFINANCE:
        return None
    try:
        history = yf.Ticker(symbol).history(period="5d", interval="1d")
    except Exception:
        return None
    if history is None or history.empty:
        return None

    closes = history["Close"].dropna()
    if closes.empty:
        return None

    last = float(closes.iloc[-1])
    previous = float(closes.iloc[-2]) if len(closes) >= 2 else last
    change = last - previous
    percent = (change / previous * 100.0) if previous else 0.0

    volume = None
    if "Volume" in history:
        volumes = history["Volume"].dropna()
        if not volumes.empty:
            volume = int(volumes.iloc[-1])

    name = symbol
    try:
        info = yf.Ticker(symbol).info or {}
        name = info.get("shortName") or info.get("longName") or symbol
    except Exception:
        pass

    return {
        "symbol": symbol.upper(),
        "name": name,
        "price": round(last, 4),
        "previousClose": round(previous, 4),
        "change": round(change, 4),
        "percentChange": round(percent, 4),
        "volume": volume,
        "currency": "USD",
        "source": "yfinance",
        "fetchedAt": _iso_now(),
    }


def _quote_from_twelve(symbol: str) -> dict | None:
    payload = _twelve_get("quote", {"symbol": symbol})
    if not payload:
        return None
    price = _num(payload.get("close"))
    if price is None:
        return None
    previous = _num(payload.get("previous_close")) or price
    change = _num(payload.get("change"))
    if change is None:
        change = price - previous
    percent = _num(payload.get("percent_change"))
    if percent is None:
        percent = (change / previous * 100.0) if previous else 0.0
    return {
        "symbol": (payload.get("symbol") or symbol).upper(),
        "name": payload.get("name") or symbol,
        "price": round(price, 4),
        "previousClose": round(previous, 4),
        "change": round(change, 4),
        "percentChange": round(percent, 4),
        "volume": int(_num(payload.get("volume")) or 0),
        "currency": payload.get("currency") or "USD",
        "source": "twelvedata",
        "fetchedAt": _iso_now(),
    }


def get_quote(symbol: str) -> dict:
    symbol = (symbol or "").strip().upper()
    if not symbol:
        return {"error": "missing symbol"}

    cached = _cache_get(_quote_cache, symbol)
    if cached is not None:
        return cached

    quote = _quote_from_yfinance(symbol)
    if quote is None:
        quote = _quote_from_twelve(symbol)
    if quote is None:
        return {"error": f"no data for {symbol}"}

    _cache_put(_quote_cache, symbol, quote)
    return quote


def search_symbols(term: str) -> dict:
    term = (term or "").strip()
    if not term:
        return {"results": []}

    key = term.lower()
    cached = _cache_get(_search_cache, key)
    if cached is not None:
        return cached

    results: list[dict] = []

    if HAS_YFINANCE:
        try:
            search = yf.Search(term, max_results=12)
            for quote in getattr(search, "quotes", []) or []:
                quote_type = quote.get("quoteType") or ""
                if quote_type not in ("EQUITY", "ETF", "MUTUALFUND", "INDEX"):
                    continue
                results.append(
                    {
                        "symbol": quote.get("symbol", ""),
                        "name": quote.get("longname") or quote.get("shortname") or "",
                        "exchange": quote.get("exchDisp", ""),
                    }
                )
        except Exception:
            results = []

    if not results:
        payload = _twelve_get("symbol_search", {"symbol": term})
        for row in (payload or {}).get("data", []) or []:
            if row.get("instrument_type") not in ("Common Stock", "ETF"):
                continue
            results.append(
                {
                    "symbol": row.get("symbol", ""),
                    "name": row.get("instrument_name", ""),
                    "exchange": row.get("exchange", ""),
                }
            )

    seen: set[str] = set()
    unique: list[dict] = []
    for item in results:
        symbol = item["symbol"]
        if not symbol or symbol in seen:
            continue
        seen.add(symbol)
        unique.append(item)
        if len(unique) >= 12:
            break

    payload = {"results": unique}
    _cache_put(_search_cache, key, payload)
    return payload


class StockHandler(BaseHTTPRequestHandler):
    server_version = "StockSidecar/1.0"

    def log_message(self, fmt, *args):
        pass

    def _send(self, payload: dict, status: int = 200) -> None:
        body = json.dumps(payload).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Cache-Control", "no-store")
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self) -> None:
        parsed = urllib.parse.urlparse(self.path)
        params = urllib.parse.parse_qs(parsed.query)

        if parsed.path == "/health":
            self._send(
                {
                    "status": "ok",
                    "yfinance": HAS_YFINANCE,
                    "twelvedata": bool(TWELVE_DATA_KEY),
                    "cacheTtlSeconds": CACHE_TTL_SECONDS,
                }
            )
            return

        if parsed.path == "/quote":
            symbol = (params.get("symbol") or [""])[0]
            self._send(get_quote(symbol))
            return

        if parsed.path == "/search":
            term = (params.get("q") or [""])[0]
            self._send(search_symbols(term))
            return

        self._send({"error": "unknown endpoint"}, status=404)


def main() -> None:
    server = ThreadingHTTPServer((HOST, PORT), StockHandler)
    print(f"stock sidecar listening on http://{HOST}:{PORT}")
    print(f"yfinance available: {HAS_YFINANCE}")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


if __name__ == "__main__":
    main()
