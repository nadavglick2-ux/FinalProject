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
}
