-- ============================================================
-- RanKot - CreateMyProjectDB.sql
-- יצירת טבלאות מסד הנתונים של האפליקציה
-- בהתאם למחלקות בתיקיית Models
-- ============================================================

-- --------------------------------------------------------
-- טבלת Users - משתמשים רשומים באפליקציה
-- תואם ל- Models\User.cs
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Users (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,  -- מזהה אוטומטי
    Username TEXT    NOT NULL UNIQUE,            -- שם משתמש ייחודי
    Email    TEXT    NOT NULL,                   -- אימייל
    Password TEXT    NOT NULL                    -- סיסמה מוצפנת (Hash)
);

-- --------------------------------------------------------
-- טבלת Stocks - מניות למערכת ההמלצות
-- תואם ל- Models\Stock.cs
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Stocks (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,  -- מזהה אוטומטי
    Symbol        TEXT    NOT NULL UNIQUE,            -- סימול המניה (לדוגמה AAPL)
    Name          TEXT    NOT NULL,                   -- שם החברה
    Price         REAL    NOT NULL,                   -- מחיר אחרון
    ChangePercent REAL    NOT NULL,                   -- אחוז שינוי יומי
    Rating        TEXT                                -- דירוג נוכחי
);

-- --------------------------------------------------------
-- טבלת Signals - אותות (המלצות) שנוצרו עבור מניה
-- תואם ל- Models\Signal.cs
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Signals (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,  -- מזהה אוטומטי
    StockId    INTEGER NOT NULL,                   -- קישור למניה (Foreign Key)
    Rating     TEXT    NOT NULL,                   -- דירוג ההמלצה
    Score      REAL    NOT NULL,                   -- ציון מספרי
    Confidence REAL    NOT NULL,                   -- רמת ביטחון
    CreatedAt  TEXT    NOT NULL,                   -- תאריך יצירה
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);

-- אינדקס לסינון מהיר של אותות לפי מניה
CREATE INDEX IF NOT EXISTS IX_Signals_StockId ON Signals (StockId);

-- --------------------------------------------------------
-- טבלת Comments - תגובות של משתמשים על מניות
-- תואם ל- Models\Comment.cs
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Comments (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,  -- מזהה אוטומטי
    UserId    INTEGER NOT NULL,                   -- מי כתב את התגובה
    StockId   INTEGER NOT NULL,                   -- על איזו מניה
    Text      TEXT    NOT NULL,                   -- תוכן התגובה
    CreatedAt TEXT    NOT NULL,                   -- תאריך כתיבה
    FOREIGN KEY (UserId)  REFERENCES Users(Id),
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);

-- אינדקסים לסינון מהיר
CREATE INDEX IF NOT EXISTS IX_Comments_UserId  ON Comments (UserId);
CREATE INDEX IF NOT EXISTS IX_Comments_StockId ON Comments (StockId);

-- --------------------------------------------------------
-- טבלת Watchlist - מניות במעקב של משתמש
-- תואם ל- Models\WatchlistItem.cs
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS Watchlist (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,  -- מזהה אוטומטי
    UserId  INTEGER NOT NULL,                   -- המשתמש
    StockId INTEGER NOT NULL,                   -- המניה במעקב
    FOREIGN KEY (UserId)  REFERENCES Users(Id),
    FOREIGN KEY (StockId) REFERENCES Stocks(Id)
);

-- אינדקסים לסינון מהיר
CREATE INDEX IF NOT EXISTS IX_Watchlist_UserId  ON Watchlist (UserId);
CREATE INDEX IF NOT EXISTS IX_Watchlist_StockId ON Watchlist (StockId);