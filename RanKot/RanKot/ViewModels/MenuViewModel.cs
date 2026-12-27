using System.Windows.Input;

namespace RanKot.ViewModels;

// ה-ViewModel של המסך הראשי (התפריט) - נקודת המעבר לכל שאר המסכים
public class MenuViewModel : BaseViewModel
{
    // פקודות התפריט: רשימת מניות, ניהול משתמשים (מנהל בלבד),
    // שינוי סיסמה (כל משתמש מחובר), אודות והתנתקות
    public ICommand StocksCommand { get; }
    public ICommand UsersCommand { get; }
    public ICommand ChangePasswordCommand { get; }
    public ICommand AboutCommand { get; }
    public ICommand LogoutCommand { get; }

    // אירועי ניווט - העמוד המחבר אותם מבצע את המעבר בפועל
    public event Action? GoToStocks;
    public event Action? GoToUsers;
    public event Action? GoToChangePassword;
    public event Action? GoToAbout;
    public event Action? Logout;

    public MenuViewModel()
    {
        StocksCommand = new Command(() => GoToStocks?.Invoke());
        UsersCommand = new Command(() => GoToUsers?.Invoke());
        ChangePasswordCommand = new Command(() => GoToChangePassword?.Invoke());
        AboutCommand = new Command(() => GoToAbout?.Invoke());

        // ההתנתקות מנקה את המשתמש המחובר ומחזירה למסך ההתחברות
        LogoutCommand = new Command(() => { AppSession.CurrentUser = null; Logout?.Invoke(); });
    }
}