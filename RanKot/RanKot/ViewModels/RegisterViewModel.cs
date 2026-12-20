using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של מסך ההרשמה - מנהל את שדות הטופס
// ומבצע ולידציה לפני שמירת המשתמש החדש במסד הנתונים
public class RegisterViewModel : BaseViewModel
{
    // שירות מסד הנתונים - משמש לבדיקת קיום משתמש ולשמירה
    private readonly IDatabaseService databaseService;

    // שם המשתמש שהוקלד בטופס
    private string username = "";
    public string Username { get => username; set => SetProperty(ref username, value); }

    // כתובת האימייל שהוקלדה בטופס
    private string email = "";
    public string Email { get => email; set => SetProperty(ref email, value); }

    // הסיסמה שהוקלדה בטופס
    private string password = "";
    public string Password { get => password; set => SetProperty(ref password, value); }

    // אימות הסיסמה - חייב להתאים לסיסמה שהוקלדה
    private string confirmPassword = "";
    public string ConfirmPassword { get => confirmPassword; set => SetProperty(ref confirmPassword, value); }

    // הודעה למשתמש - הודעות שגיאה או הודעת הצלחה
    private string message = "";
    public string Message { get => message; set => SetProperty(ref message, value); }

    // פקודת ההרשמה ופקודת החזרה למסך ההתחברות
    public ICommand RegisterCommand { get; }
    public ICommand BackCommand { get; }

    // אירועי ניווט - העמוד המחבר אותם מבצע את המעבר בפועל
    public event Action? Registered;
    public event Action? Back;

    public RegisterViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;
        RegisterCommand = new Command(async () => await OnRegister());
        BackCommand = new Command(() => Back?.Invoke());
    }

    // ולידציית שדות ריקים, התאמת סיסמאות ובדיקת שם משתמש קיים,
    // ולאחר מכן שמירת המשתמש החדש במסד
    private async Task OnRegister()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            Message = "יש למלא את כל השדות";
            return;
        }
        if (Password != ConfirmPassword)
        {
            Message = "הסיסמאות אינן תואמות";
            return;
        }
        if (await databaseService.DoesUserExistAsync(Username))
        {
            Message = "שם המשתמש כבר קיים";
            return;
        }

        var user = new User { Username = Username, Email = Email, Password = Password };
        if (await databaseService.RegisterUserAsync(user))
        {
            Message = "החשבון נשמר בהצלחה";
            Registered?.Invoke();
        }
        else
        {
            Message = "שם המשתמש כבר קיים";
        }
    }
}
