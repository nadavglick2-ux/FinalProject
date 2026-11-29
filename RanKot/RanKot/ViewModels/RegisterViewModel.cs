using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private string username = "";
    public string Username { get => username; set => SetProperty(ref username, value); }

    private string email = "";
    public string Email { get => email; set => SetProperty(ref email, value); }

    private string password = "";
    public string Password { get => password; set => SetProperty(ref password, value); }

    private string confirmPassword = "";
    public string ConfirmPassword { get => confirmPassword; set => SetProperty(ref confirmPassword, value); }

    private string message = "";
    public string Message { get => message; set => SetProperty(ref message, value); }

    public ICommand RegisterCommand { get; }
    public ICommand BackCommand { get; }

    public event Action? Registered;
    public event Action? Back;

    public RegisterViewModel()
    {
        RegisterCommand = new Command(async () => await OnRegister());
        BackCommand = new Command(() => Back?.Invoke());
    }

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

        var user = new User { Username = Username, Email = Email, Password = Password };
        if (await AuthService.Register(user))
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
