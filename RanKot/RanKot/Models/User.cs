using SQLite;

namespace RanKot.Models;

// משתמש במערכת - מאוחסן בטבלת Users
[Table("Users")]
public class User
{
    // מזהה ייחודי - מספר עוקב
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // שם משתמש - חייב להיות ייחודי במערכת
    [Unique]
    public string Username { get; set; } = "";

    // כתובת האימייל של המשתמש
    public string Email { get; set; } = "";

    // סיסמה מוצפנת בשיטת PBKDF2 - ראה PasswordHelper
    public string Password { get; set; } = "";

    // תפקיד המשתמש בהרשאות - "User" או "Administrator" (רמת "אורח" אינה נשמרת,
    // היא מצב של משתמש שלא התחבר - ראה AppSession ו-UserRoles)
    [NotNull]
    public string Role { get; set; } = UserRoles.User;

    // האם החשבון חסום על ידי מנהל - משתמש חסום אינו יכול להיכנס למערכת
    public bool IsBlocked { get; set; }
}
