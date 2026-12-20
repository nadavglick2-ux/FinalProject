using System.Security.Cryptography;

namespace RanKot.Services;

// PBKDF2-SHA256 helper: stores "iterations.salt.hash" (Base64 parts).
// עזר הצפנת סיסמאות בשיטת PBKDF2-SHA256 - הסיסמה מאוחסנת כמחרוזת
// בפורמט "מספר הסיבובים.salt.hash" (חלקי Base64).
// PBKDF2 הוא אלגוריתם גזירת מפתח איטי, שמגנה על הסיסמאות מפני התקפות מילת מילון.
public static class PasswordHelper
{
    // מספר סיבובי הגזירה - העלאת המספר מגבירה את עלות ההתקפה
    private const int Iterations = 100_000;
    // אורך ערך ה-salt בבייטים - ערך אקראי ייחודי לכל סיסמה
    private const int SaltBytes = 16;
    // אורך תוצאת ה-hash בבייטים
    private const int HashBytes = 32;

    // מצפינה סיסמה יחד עם salt אקראי ומחזירה מחרוזת מוכנה לשמירה במסד הנתונים
    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltBytes);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashBytes);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    // מאמתת סיסמה קלט מול הערך השמור במסד הנתונים
    // מחזירה true אם הסיסמה תואמת; ההשוואה מתבצעת בקצב קבוע (FixedTimeEquals)
    // כדי למנוע התקפות מדידת זמן
    public static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations))
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
