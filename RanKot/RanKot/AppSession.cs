using RanKot.Models;

namespace RanKot;

// מחזיקה את מצב ההתחברות של האפליקציה לאורך כל ההפעלה
public static class AppSession
{
    // המשתמש המחובר כרגע; null אם המשתמש אינו מחובר - מצב "האורח"
    // (לפני התחברות או אחרי התנתקות)
    public static User? CurrentUser { get; set; }

    // האם המשתמש המחובר הוא מנהל - נקבע לפי התפקיד השמור במסד הנתונים;
    // הממשק משתמש בערך זה כדי להציג או להסתיר כפתורי ניהול
    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == UserRoles.Administrator;
}
