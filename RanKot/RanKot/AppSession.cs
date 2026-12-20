using RanKot.Models;

namespace RanKot;

// מחזיקה את מצב ההתחברות של האפליקציה לאורך כל ההפעלה
public static class AppSession
{
    // המשתמש המחובר כרגע; null אם המשתמש אינו מחובר (לפני התחברות או אחרי התנתקות)
    public static User? CurrentUser { get; set; }
}
