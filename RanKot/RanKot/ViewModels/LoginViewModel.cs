using System.Windows.Input;
using RanKot.Services;

namespace RanKot.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private string username = "";
    public string Username { get => username; set => SetProperty(ref username, value); }

    private string password = "";
    public string Password { get => password; set => SetProperty(ref password, value); }

    private string message = "";
    public string Message { get => message; set => SetProperty(ref message, value); }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public event Action? GoToRegister;
    public event Action? LoggedIn;

    public LoginViewModel()
    {
        LoginCommand = new Command(async () => await OnLogin());
        GoToRegisterCommand = new Command(() => GoToRegister?.Invoke());
    }

    private async Task OnLogin()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש למלא שם משתמש וסיסמה";
            return;
        }
        if (await AuthService.Login(Username, Password))
        {
            Message = "התחברת בהצלחה";
            LoggedIn?.Invoke();
        }
        else
            Message = "שם משתמש או סיסמה שגויים";
    }
}
