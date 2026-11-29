using SQLite;
using RanKot.Models;

namespace RanKot.Services;

public static class AuthService
{
    private static SQLiteAsyncConnection? db;

    private static async Task<SQLiteAsyncConnection> GetDb()
    {
        if (db == null)
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "app.db");
            db = new SQLiteAsyncConnection(path);
            await db.CreateTableAsync<User>();
        }
        return db;
    }

    public static async Task<bool> Register(User user)
    {
        try
        {
            var connection = await GetDb();
            await connection.InsertAsync(user);
            return true;
        }
        catch
        {
            return false; // שם המשתמש כבר קיים
        }
    }

    public static async Task<bool> Login(string username, string password)
    {
        var connection = await GetDb();
        var user = await connection.Table<User>()
            .Where(u => u.Username == username && u.Password == password)
            .FirstOrDefaultAsync();
        return user != null;
    }
}
