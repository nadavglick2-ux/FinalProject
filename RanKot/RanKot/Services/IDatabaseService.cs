using RanKot.Models;

namespace RanKot.Services;

// ממשק שירות מסד הנתונים - חוזה כל הפעולות שהאפליקציה מבצעת על SQLite
public interface IDatabaseService
{
    // אתחול המסד: יצירת טבלאות ומילוי נתוני התחלה אם המסד ריק
    Task InitializeAsync();
    // שליפת משתמש לפי שם משתמש (לא תלוי רישיות); מחזיר null אם לא נמצא
    Task<User?> GetUserAsync(string username);
    // בדיקה האם שם המשתמש כבר תפוס
    Task<bool> DoesUserExistAsync(string username);
    // הרשמת משתמש חדש; מחזיר false אם שם המשתמש כבר קיים
    Task<bool> RegisterUserAsync(User user);
    // אימות משתמש וסיסמה בהתחברות; מחזיר את המשתמש אם הפרטים נכונים
    Task<User?> ValidateUserAsync(string username, string password);

    // שליפת כל המשתמשים במערכת - לרשימת ניהול המשתמשים של המנהל
    Task<List<User>> GetAllUsersAsync();
    // שמירת משתמש קיים (Update) - למשל אחרי העברת תפקיד או חסימה על ידי מנהל
    Task<int> SaveUserAsync(User user);
    // מחיקת משתמש יחד עם התגובות ורשימות המעקב שכתב - פעולת מנהל
    Task<int> DeleteUserAsync(int userId);
    // שינוי סיסמה של משתמש: מאמתת את הסיסמה הנוכחית ומצפינה את החדשה
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

    // שליפת רשימת כל המניות
    Task<List<Stock>> GetStocksAsync();
    // שמירת מניה חדשה או עדכון מניה קיימת
    Task<int> SaveStockAsync(Stock stock);
    // מחיקת מניה יחד עם כל התגובות שמשויכות אליה
    Task<int> DeleteStockAsync(int stockId);
    // שליפת כל התגובות למניה מסוימת
    Task<List<Comment>> GetCommentsByStockAsync(int stockId);
    // שמירת תגובה חדשה או עדכון תגובה קיימת
    Task<int> SaveCommentAsync(Comment comment);
}
