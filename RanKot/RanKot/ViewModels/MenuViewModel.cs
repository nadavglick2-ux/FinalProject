using System.Windows.Input;

namespace RanKot.ViewModels;

public class MenuViewModel : BaseViewModel
{
    public ICommand StocksCommand { get; }
    public ICommand AboutCommand { get; }
    public ICommand LogoutCommand { get; }

    public event Action? GoToStocks;
    public event Action? GoToAbout;
    public event Action? Logout;

    public MenuViewModel()
    {
        StocksCommand = new Command(() => GoToStocks?.Invoke());
        AboutCommand = new Command(() => GoToAbout?.Invoke());
        LogoutCommand = new Command(() => { AppSession.CurrentUser = null; Logout?.Invoke(); });
    }
}