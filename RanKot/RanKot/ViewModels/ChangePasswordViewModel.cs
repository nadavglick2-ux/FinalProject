using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של מסך שינוי הסיסמה - זמין לכל משתמש מחובר (רמת "משתמש" ומעלה).
// המשתמש מזין את הסיסמה הנוכחית ואת החדשה פעמיים; העדכון מתבצע דרך השירות
// רק אם הסיסמה הנוכחית אומתה מול ה-hash השמור במסד.
public class ChangePasswordViewModel : BaseViewModel
{
    // מזהה המשתמש המחובר - העמוד בונה את ה-ViewModel עם הפרמטר הזה
    private readonly int userId;
    // שירות מסד הנתונים - אימות הסיסמה הנוכחית עדכון הסיסמה
    private readonly IDatabaseService databaseService;

    // הסיסמה הנוכחית שהוקלדה בטופס
    private string currentPassword = "";
    public string CurrentPassword { get => currentPassword; set => SetProperty(ref currentPassword, value); }

    // הסיסמה החדשה שהוקלדה בטופס
    private string newPassword = "";
    public string NewPassword { get => newPassword; set => SetProperty(ref newPassword, value); }

    // אימות הסיסמה החדשה - חייב להתאים לסיסמה שהוקלדה
    private string confirmPassword = "";
    public string ConfirmPassword { get => confirmPassword; set => SetProperty(ref confirmPassword, value); }

    // הודעה למשתמש - שגיאת ולידציה או תוצאת העדכון
    private string message = "";
    public string Message { get => message; set => SetProperty(ref message, value); }

    // פקודת שמירת הסיסמה החדשה
    public ICommand ChangePasswordCommand { get; }

    public ChangePasswordViewModel(int userId, IDatabaseService databaseService)
    {
        this.userId = userId;
        this.databaseService = databaseService;
        ChangePasswordCommand = new Command(async () => await OnChangePassword());
    }

    // ולידציית שדות ריקים והתאמת הסיסמאות, קריאה לשירות לעדכון
    // והצגת התוצאה - הסיסמה הנוכחית נבדקת מול ה-hash השמור במסד
    private async Task OnChangePassword()
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            Message = "יש למלא את כל השדות";
            return;
        }
        if (NewPassword != ConfirmPassword)
        {
            Message = "הסיסמאות החדשות אינן תואמות";
            return;
        }

        bool changed = await databaseService.ChangePasswordAsync(userId, CurrentPassword, NewPassword);
        Message = changed ? "הסיסמה שונתה בהצלחה" : "הסיסמה הנוכחית שגויה";
    }
}