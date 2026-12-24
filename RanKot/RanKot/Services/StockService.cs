using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RanKot.Services;

// ציטוט מניה בודד שהתקבל משירות הנתונים
public sealed class StockQuote
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("price")]
    public double Price { get; set; }

    [JsonPropertyName("previousClose")]
    public double PreviousClose { get; set; }

    [JsonPropertyName("change")]
    public double Change { get; set; }

    [JsonPropertyName("percentChange")]
    public double PercentChange { get; set; }

    [JsonPropertyName("volume")]
    public long Volume { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    [JsonPropertyName("source")]
    public string Source { get; set; } = "";

    [JsonPropertyName("fetchedAt")]
    public string FetchedAt { get; set; } = "";

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    // האם המניה עלתה היום - קובע את הצבע בממשק (ירוק / אדום)
    public bool IsUp => Change >= 0;
}

// תוצאת חיפוש טיקר - סימול אחד מתוך רשימת ההצעות
public sealed class StockSearchResult
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("exchange")]
    public string Exchange { get; set; } = "";

    // הטקסט שמוצג למשתמש ברשימת ההצעות
    public string Display => string.IsNullOrWhiteSpace(Exchange)
        ? $"{Symbol} · {Name}"
        : $"{Symbol} · {Name} ({Exchange})";
}

// ממשק שירות נתוני המניות - מאפשר להחליף מימוש בבדיקות
public interface IStockService
{
    Task<bool> StartAsync();
    Task<StockQuote?> GetQuoteAsync(string symbol, CancellationToken token = default);
    Task<List<StockSearchResult>> SearchAsync(string term, CancellationToken token = default);
    void Dispose();
}

// מימוש שירות נתוני המניות: מפעיל שרת פייתון מקומי על המחשב הזה בלבד
// ומדבר איתו ב-HTTP. השרת מחזיר נתונים מ-yfinance, ואם זה נכשל -
// מ-Twelve Data עם מפתח ה-API. התוצאות נשמרות במטמון של 15 דקות.
public sealed class StockService : IStockService
{
    private const int Port = 8756;
    private static readonly Uri BaseUri = new($"http://127.0.0.1:{Port}/");

    private readonly HttpClient http;
    private Process? sidecar;
    private bool disposed;

    public StockService()
    {
        http = new HttpClient { Timeout = TimeSpan.FromSeconds(45) };
    }

    // האם השרת המקומי מוכן לשימוש
    public bool IsReady { get; private set; }

    // הודעת השגיאה האחרונה אם השרת לא עלה
    public string? LastError { get; private set; }

    // מפעיל את שרת הפייתון אם הוא לא רץ; אם הוא כבר רץ - מתחבר אליו
    public async Task<bool> StartAsync()
    {
        if (IsReady) return true;

        if (await PingAsync())
        {
            IsReady = true;
            LastError = null;
            return true;
        }

        string scriptPath = Path.Combine(AppContext.BaseDirectory, "stock_api", "stock_server.py");
        if (!File.Exists(scriptPath))
        {
            LastError = $"לא נמצא קובץ השרת: {scriptPath}";
            return false;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "py",
                Arguments = $"-3.14 \"{scriptPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(scriptPath)!
            };

            sidecar = Process.Start(startInfo);
            if (sidecar == null)
            {
                LastError = "לא ניתן היה להפעיל את שרת הנתונים.";
                return false;
            }

            // המתנה עד 15 שניות שהשרת יתחיל להגיב
            for (int attempt = 0; attempt < 30; attempt++)
            {
                await Task.Delay(500);
                if (await PingAsync())
                {
                    IsReady = true;
                    LastError = null;
                    return true;
                }
                if (sidecar.HasExited) break;
            }

            LastError = "השרת לא הגיב בזמן.";
            return false;
        }
        catch (Exception ex)
        {
            LastError = $"שגיאה בהפעלת השרת: {ex.Message}";
            Debug.WriteLine(LastError);
            return false;
        }
    }

    // בדיקה מהירה שהשרת חי ומגיב
    private async Task<bool> PingAsync()
    {
        try
        {
            using var response = await http.GetAsync(new Uri(BaseUri, "health"));
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // שליפת ציטוט עבור סימול בודד; מחזיר null אם אין נתונים
    public async Task<StockQuote?> GetQuoteAsync(string symbol, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(symbol)) return null;

        string url = $"quote?symbol={Uri.EscapeDataString(symbol.Trim().ToUpperInvariant())}";
        try
        {
            using var response = await http.GetAsync(new Uri(BaseUri, url), token);
            if (!response.IsSuccessStatusCode) return null;

            string json = await response.Content.ReadAsStringAsync(token);
            var quote = JsonSerializer.Deserialize<StockQuote>(json);
            if (quote == null || !string.IsNullOrEmpty(quote.Error)) return null;
            return quote;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Quote failed for {symbol}: {ex.Message}");
            return null;
        }
    }

    // חיפוש סימולים לפי טקסט חופשי (סימול או שם חברה)
    public async Task<List<StockSearchResult>> SearchAsync(string term, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(term)) return new List<StockSearchResult>();

        string url = $"search?q={Uri.EscapeDataString(term.Trim())}";
        try
        {
            using var response = await http.GetAsync(new Uri(BaseUri, url), token);
            if (!response.IsSuccessStatusCode) return new List<StockSearchResult>();

            string json = await response.Content.ReadAsStringAsync(token);
            using var document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty("results", out var results))
                return new List<StockSearchResult>();

            var list = JsonSerializer.Deserialize<List<StockSearchResult>>(results.GetRawText());
            return list ?? new List<StockSearchResult>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Search failed for {term}: {ex.Message}");
            return new List<StockSearchResult>();
        }
    }

    // סגירת השרת ושחרור המשאבים
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        http.Dispose();

        try
        {
            if (sidecar != null && !sidecar.HasExited)
            {
                sidecar.Kill(entireProcessTree: true);
                sidecar.Dispose();
            }
        }
        catch
        {
            // התהליך כבר הסתיים - אין צורך לעשות דבר
        }
    }
}
