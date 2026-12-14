namespace RanKot;

public static class Constants
{
    public const string DatabaseFilename = "RanKotSQLite.db3";
    public const SQLite.SQLiteOpenFlags DatabaseFlags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create |
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
