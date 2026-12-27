using SQLite;
using RanKot.Models;

namespace RanKot.Services;

// מימוש שירות מסד הנתונים באמצעות SQLite - כל הפעולות על הטבלאות עוברות דרכו
public class SQLiteDatabaseService : IDatabaseService
{
    // חיבור אסינכרוני למסד הנתונים - נפתח פעם אחת במהלך האתחול
    private SQLiteAsyncConnection? connection;
    // משימת האתחול - מבטיחה שהאתחול מתבצע פעם אחת בלבד, גם מקריאות מקבילות
    private Task? initializeTask;

    // אתחול המסד בפעם הראשונה שמופעל; בהמשך מחזיר את משימת האתחול שכבר קיימת
    public Task InitializeAsync()
    {
        initializeTask ??= InitializeCoreAsync();
        return initializeTask;
    }

    // יוצרת את החיבור, את כל הטבלאות וממלאת נתוני התחלה
    private async Task InitializeCoreAsync()
    {
        connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.DatabaseFlags);
        await connection.CreateTableAsync<User>();
        await connection.CreateTableAsync<Stock>();
        await connection.CreateTableAsync<Signal>();
        await connection.CreateTableAsync<Comment>();
        await connection.CreateTableAsync<WatchlistItem>();
        // התאמת מסד קיים: הוספת עמודות ההרשאות למשתמשים שנוצרו לפני התכונה
        await EnsureUserPermissionColumnsAsync();
        await SeedInitialDataAsync();
    }

    // מיפוי שורה אחת מתוצאת PRAGMA table_info - שם העמודה בטבלה
    private sealed class TableColumnInfo
    {
        [Column("name")]
        public string Name { get; set; } = "";
    }

    // sqlite-net לא מוסיף עמודות לטבלאות שכבר קיימות, לכן מסד ישן (שנוצר
    // לפני תוספת שדות ההרשאות) מקבל את העמודות ב-ALTER TABLE ידני.
    // המשתמש admin שהוזרע בהפעלות ישנות מקבל תפקיד מנהל כדי לא לאבד גישה.
    private async Task EnsureUserPermissionColumnsAsync()
    {
        var columns = await connection!.QueryAsync<TableColumnInfo>("PRAGMA table_info(Users)");
        bool hasRole = columns.Any(c => c.Name == "Role");
        bool hasBlocked = columns.Any(c => c.Name == "IsBlocked");

        if (!hasRole)
            await connection.ExecuteAsync("ALTER TABLE Users ADD COLUMN Role TEXT NOT NULL DEFAULT 'User'");
        if (!hasBlocked)
            await connection.ExecuteAsync("ALTER TABLE Users ADD COLUMN IsBlocked INTEGER NOT NULL DEFAULT 0");

        if (!hasRole)
            await connection.ExecuteAsync("UPDATE Users SET Role = 'Administrator' WHERE Username = 'admin'");
    }

    // ממלאת נתוני דוגמה - רק במסד חדש לחלוטין (כשאין משתמשים בטבלה)
    private async Task SeedInitialDataAsync()
    {
        var conn = connection!;
        // Single gate: only a completely fresh database gets the demo data.
        // Never reseed just because the user deleted some rows later.
        if (await conn.Table<User>().CountAsync() != 0)
            return;

        // משתמש המנהל הראשוני - התפקיד Administrator מאפשר לנהל משתמשים כבר מההתחלה
        var admin = new User
        {
            Username = "admin",
            Email = "admin@rankot.local",
            Password = PasswordHelper.Hash("admin123"),
            Role = UserRoles.Administrator
        };
        await conn.InsertAsync(admin);

        var stocks = new List<Stock>
        {
            new Stock { Symbol = "NVDA", Name = "NVIDIA",   Price = 145.2, ChangePercent =  2.8, Rating = "STRONG_BUY"  },
            new Stock { Symbol = "AAPL", Name = "Apple",    Price = 230.5, ChangePercent =  1.2, Rating = "BUY"         },
            new Stock { Symbol = "MSFT", Name = "Microsoft",Price = 420.1, ChangePercent =  0.4, Rating = "HOLD"        },
            new Stock { Symbol = "TSLA", Name = "Tesla",    Price = 245.8, ChangePercent = -1.9, Rating = "SELL"        },
            new Stock { Symbol = "TEVA", Name = "Teva",     Price =  16.3, ChangePercent = -3.1, Rating = "STRONG_SELL" },
        };
        foreach (var stock in stocks)
            await conn.InsertAsync(stock);

        // Sample comments linked to the freshly inserted stocks.
        await conn.InsertAsync(new Comment { UserId = admin.Id, StockId = stocks[0].Id, Text = "NVDA חזקה, כדאי להמשיך לעקוב." });
        await conn.InsertAsync(new Comment { UserId = admin.Id, StockId = stocks[1].Id, Text = "אפל יציבה, מתאימה להחזקה ארוכה." });
    }

    // חיפוש משתמש לפי שם משתמש ללא תלות ברישיות (אמצעות LOWER)
    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        // Note: SQLite LOWER() folds ASCII only, which is enough for English usernames.
        var users = await connection!.QueryAsync<User>(
            "SELECT * FROM Users WHERE LOWER(Username) = LOWER(?)", username);
        return users.FirstOrDefault();
    }

    // בדיקה האם שם המשתמש כבר קיים במסד
    public async Task<bool> DoesUserExistAsync(string username)
    {
        return await GetUserAsync(username) != null;
    }

    // הרשמת משתמש חדש - הסיסמה מוצפנת לפני השמירה במסד
    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();
        if (await DoesUserExistAsync(user.Username))
            return false;

        // כל משתמש שנרשם מקבל את התפקיד הרגיל User - הרשאת מנהל מוענקת רק על ידי מנהל קיים
        var toInsert = new User
        {
            Username = user.Username,
            Email = user.Email,
            Password = PasswordHelper.Hash(user.Password),
            Role = UserRoles.User
        };
        try
        {
            return await connection!.InsertAsync(toInsert) == 1;
        }
        catch (SQLiteException)
        {
            return false; // username was taken between the check and the insert
        }
    }

    // אימות משתמש וסיסמה - מחזיר את המשתמש אם האימות תקין, אחרת null
    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        User? user = await GetUserAsync(username);
        if (user == null)
            return null;
        return PasswordHelper.Verify(password, user.Password) ? user : null;
    }

    // שליפת כל המשתמשים, ממוינים לפי המזהה - למסך ניהול המשתמשים
    public async Task<List<User>> GetAllUsersAsync()
    {
        await InitializeAsync();
        return await connection!.Table<User>().OrderBy(u => u.Id).ToListAsync();
    }

    // שמירת משתמש קיים - Update בלבד (שינוי תפקיד, חסימה או פרטים אחרים)
    public async Task<int> SaveUserAsync(User user)
    {
        await InitializeAsync();
        return await connection!.UpdateAsync(user);
    }

    // מחיקת משתמש יחד עם התגובות ורשימות המעקב שכתב - הכל בתוך טרנזקציה אחת
    public async Task<int> DeleteUserAsync(int userId)
    {
        await InitializeAsync();
        int deleted = 0;
        await connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Comments WHERE UserId = ?", userId);
            conn.Execute("DELETE FROM Watchlist WHERE UserId = ?", userId);
            deleted = conn.Execute("DELETE FROM Users WHERE Id = ?", userId);
        });
        return deleted;
    }

    // שינוי סיסמה: אימות הסיסמה הנוכחית מול ה-hash השמור,
    // הצפנת הסיסמה החדשה ב-PBKDF2 ושמירתה במקום
    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        await InitializeAsync();
        var user = await connection!.Table<User>().Where(u => u.Id == userId).FirstOrDefaultAsync();
        if (user == null)
            return false;
        if (!PasswordHelper.Verify(currentPassword, user.Password))
            return false;

        user.Password = PasswordHelper.Hash(newPassword);
        return await connection!.UpdateAsync(user) == 1;
    }

    // שליפת כל המניות, ממוינות לפי המזהה
    public async Task<List<Stock>> GetStocksAsync()
    {
        await InitializeAsync();
        return await connection!.Table<Stock>().OrderBy(s => s.Id).ToListAsync();
    }

    // הוספת מניה חדשה (Id == 0) או עדכון מניה קיימת
    public async Task<int> SaveStockAsync(Stock stock)
    {
        await InitializeAsync();
        return stock.Id == 0
            ? await connection!.InsertAsync(stock)
            : await connection!.UpdateAsync(stock);
    }

    // מחיקת מניה יחד עם כל התגובות שמשויכות אליה - הכל בתוך טרנזקציה אחת
    public async Task<int> DeleteStockAsync(int stockId)
    {
        await InitializeAsync();
        int deleted = 0;
        await connection!.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Comments WHERE StockId = ?", stockId);
            deleted = conn.Execute("DELETE FROM Stocks WHERE Id = ?", stockId);
        });
        return deleted;
    }

    // שליפת כל התגובות למניה נתונה
    public async Task<List<Comment>> GetCommentsByStockAsync(int stockId)
    {
        await InitializeAsync();
        return await connection!.Table<Comment>().Where(c => c.StockId == stockId).ToListAsync();
    }

    // שמירת תגובה חדשה (Id == 0) או עדכון תגובה קיימת
    public async Task<int> SaveCommentAsync(Comment comment)
    {
        await InitializeAsync();
        return comment.Id == 0
            ? await connection!.InsertAsync(comment)
            : await connection!.UpdateAsync(comment);
    }
}
