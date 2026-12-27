namespace RanKot.Models;

// רמות ההרשאה במערכת - שלוש רמות:
// אורח (Guest) - משתמש שלא התחבר; רמה זו אינה נשמרת בטבלת המשתמשים,
//               והמצב זוהה באמצעות AppSession.CurrentUser == null.
// משתמש רשום (User) - כל משתמש שנוצר דרך מסך ההרשמה.
// מנהל (Administrator) - רשאי לנהל את כל המשתמשים: מחיקה, חסימה והעברת תפקיד.
public static class UserRoles
{
    // משתמש רשום רגיל - ברירת המחדל של כל משתמש חדש
    public const string User = "User";

    // מנהל מערכת - רשאת הניהול הגבוהה ביותר
    public const string Administrator = "Administrator";
}