using System.Windows.Input;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של מסך ההתחברות - מנהל את שדות הטופס ומבצע אימות מול מסד הנתונים
public class LoginViewModel : BaseViewModel
{
    // שירות מסד הנתונים - משמש לאימות המשתמש
    private readonly IDatabaseService databaseService;

    // שם המשתמש שהוקלד בטופס
    private string username = "";
    public string Username { get => username; set => SetProperty(ref username, value); }

    // הסיסמה שהוקלדה בטופס
    private string password = "";
    public string Password { get => password; set => SetProperty(ref password, value); }

    // הודעה למשתמש - הודעות שגיאה או הודעת הצלחה
    private string message = "";
    public string Message { get => message; set => SetProperty(ref message, value); }

    // פקודת ההתחברות ופקודת המעבר למסך ההרשמה
    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    // אירועי ניווט - העמוד המחבר אותם מבצע את המעבר בפועל
    public event Action? GoToRegister;
    public event Action? LoggedIn;

    public LoginViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;
        LoginCommand = new Command(async () => await OnLogin());
        GoToRegisterCommand = new Command(() => GoToRegister?.Invoke());
    }

    // בודק שהשדות מולאו, מאמת מול המסד,
    // ופותח את המסך הראשי אם ההתחברות הצליחה
    private async Task OnLogin()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש למלא שם משתמש וסיסמה";
            return;
        }
        var user = await databaseService.ValidateUserAsync(Username, Password);
        if (user == null)
        {
            Message = "שם משתמש או סיסמה שגויים";
            return;
        }
        // משתמש שחסם אותו מנהל אינו יכול להיכנס למערכת
        if (user.IsBlocked)
        {
            Message = "החשבון חסום. פנה למנהל המערכת.";
            return;
        }

        AppSession.CurrentUser = user;
        Message = "התחברת בהצלחה";
        LoggedIn?.Invoke();
    }
}
