-- ===================================================
-- CreateMyProjectDB.sql - RanKot database (SQLite)
-- Column names match the sqlite-net model classes
-- ===================================================

PRAGMA foreign_keys = ON;

-- Users: registered app users (login / register)
-- Role: permission level - 'User' (registered) or 'Administrator'; the 'Guest'
--       level is not a row - it is the logged-out state (no current user)
-- IsBlocked: 1 when an administrator blocked the account from logging in
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Email TEXT NOT NULL,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'User',
    IsBlocked INTEGER NOT NULL DEFAULT 0
);

-- Stocks: stocks shown in the app, from the TA Signal Engine website
CREATE TABLE IF NOT EXISTS Stocks (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Symbol TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL DEFAULT '',
    Price REAL NOT NULL DEFAULT 0,
    ChangePercent REAL NOT NULL DEFAULT 0,
    Rating TEXT NOT NULL DEFAULT 'HOLD'
);

-- Watchlist: stocks a user follows (many-to-many Users <-> Stocks)
CREATE TABLE IF NOT EXISTS Watchlist (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    StockId INTEGER NOT NULL,
    UNIQUE (UserId, StockId),
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);

-- Comments: comments users post on stocks
CREATE TABLE IF NOT EXISTS Comments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    StockId INTEGER NOT NULL,
    Text TEXT NOT NULL,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);

-- Signals: saved analysis signals (rating, score, confidence) per stock
CREATE TABLE IF NOT EXISTS Signals (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StockId INTEGER NOT NULL,
    Rating TEXT NOT NULL DEFAULT 'HOLD',
    Score REAL NOT NULL DEFAULT 0,
    Confidence REAL NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);
