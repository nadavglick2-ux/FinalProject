using SQLite;
using RanKot.Models;

namespace RanKot.Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? connection;
    private Task? initializeTask;

    public Task InitializeAsync()
    {
        initializeTask ??= InitializeCoreAsync();
        return initializeTask;
    }

    private async Task InitializeCoreAsync()
    {
        connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.DatabaseFlags);
        await connection.CreateTableAsync<User>();
        await connection.CreateTableAsync<Stock>();
        await connection.CreateTableAsync<Signal>();
        await connection.CreateTableAsync<Comment>();
        await connection.CreateTableAsync<WatchlistItem>();
        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        var conn = connection!;
        // Single gate: only a completely fresh database gets the demo data.
        // Never reseed just because the user deleted some rows later.
        if (await conn.Table<User>().CountAsync() != 0)
            return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@rankot.local",
            Password = PasswordHelper.Hash("admin123")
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
        await conn.InsertAsync(new Comment { UserId = admin.Id, StockId = stocks[0].Id, Text = "NVDA ׳—׳–׳§׳”, ׳›׳“׳׳™ ׳׳”׳׳©׳™׳ ׳׳¢׳§׳•׳‘." });
        await conn.InsertAsync(new Comment { UserId = admin.Id, StockId = stocks[1].Id, Text = "׳׳₪׳ ׳™׳¦׳™׳‘׳”, ׳׳×׳׳™׳׳” ׳׳”׳—׳–׳§׳” ׳׳¨׳•׳›׳”." });
    }

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        // Note: SQLite LOWER() folds ASCII only, which is enough for English usernames.
        var users = await connection!.QueryAsync<User>(
            "SELECT * FROM Users WHERE LOWER(Username) = LOWER(?)", username);
        return users.FirstOrDefault();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        return await GetUserAsync(username) != null;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();
        if (await DoesUserExistAsync(user.Username))
            return false;

        var toInsert = new User
        {
            Username = user.Username,
            Email = user.Email,
            Password = PasswordHelper.Hash(user.Password)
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

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        User? user = await GetUserAsync(username);
        if (user == null)
            return null;
        return PasswordHelper.Verify(password, user.Password) ? user : null;
    }

    public async Task<List<Stock>> GetStocksAsync()
    {
        await InitializeAsync();
        return await connection!.Table<Stock>().OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<int> SaveStockAsync(Stock stock)
    {
        await InitializeAsync();
        return stock.Id == 0
            ? await connection!.InsertAsync(stock)
            : await connection!.UpdateAsync(stock);
    }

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

    public async Task<List<Comment>> GetCommentsByStockAsync(int stockId)
    {
        await InitializeAsync();
        return await connection!.Table<Comment>().Where(c => c.StockId == stockId).ToListAsync();
    }

    public async Task<int> SaveCommentAsync(Comment comment)
    {
        await InitializeAsync();
        return comment.Id == 0
            ? await connection!.InsertAsync(comment)
            : await connection!.UpdateAsync(comment);
    }
}
