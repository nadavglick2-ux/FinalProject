using RanKot.Models;

namespace RanKot.ViewModels;

// שורת משתמש במסך ניהול המשתמשים - עוטפת את מודל המשתמש ומוסיפה
// את הטקסטים המוצגים, כך שה-XAML נשאר פשוט ולא צריך ממירים מיוחדים.
// מחזיקה גם הפניה למודל המקורי כדי שפעולות הניהול יעדכנו וישמרו אותו.
public class UserRow
{
    public UserRow(User user)
    {
        User = user;
        Id = user.Id;
        Username = user.Username;
        Email = user.Email;
        IsBlocked = user.IsBlocked;

        // הטקסט המוצג ותלוי התפקיד - אחרי העברת תפקיד הרשימה נטענת מחדש
        RoleText = user.Role == UserRoles.Administrator ? "מנהל" : "משתמש";
        StatusText = user.IsBlocked ? "חסום" : "פעיל";
    }

    // המודל המקורי מהמסד - העדכון נעשה עליו ונשמר דרך השירות
    public User User { get; }

    public int Id { get; }
    public string Username { get; }
    public string Email { get; }
    public bool IsBlocked { get; }

    // שם התפקיד בעברית - "מנהל" או "משתמש"
    public string RoleText { get; }

    // סטטוס החשבון - "פעיל" או "חסום"
    public string StatusText { get; }
}