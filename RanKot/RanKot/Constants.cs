namespace RanKot;

// ערכים קבועים הקשורים למסד הנתונים של האפליקציה
public static class Constants
{
    // שם קובץ מסד הנתונים (SQLite)
    public const string DatabaseFilename = "RanKotSQLite.db3";
    // דרישות פתיחת החיבור: קריאה וכתיבה, יצירה אם הקובץ אינו קיים, ומחסן משותף
    public const SQLite.SQLiteOpenFlags DatabaseFlags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create |
        SQLite.SQLiteOpenFlags.SharedCache;

    // נתיב מלא לקובץ המסד בתיקיית הנתונים של האפליקציה
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
