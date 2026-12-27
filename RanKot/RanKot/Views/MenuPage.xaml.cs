using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class MenuPage : ContentPage
{
    // בונה את המסך הראשי: מקשר את ה-ViewModel ומגדיר את אירועי הניווט
    public MenuPage()
    {
        InitializeComponent();
        var vm = new MenuViewModel();
        BindingContext = vm;
        // מעבר לרשימת המניות - דרך שירות הניווט לניהול היסטוריית "הבא"
        vm.GoToStocks += async () => await AppNavigation.PushAsync(Navigation, new StocksPage());
        // מעבר למסך "אודות"
        vm.GoToAbout += async () => await AppNavigation.PushAsync(Navigation, new AboutPage());
        // התנתקות: איפוס היסטוריית הניווט וחזרה לעמוד השורש (מסך ההתחברות)
        vm.Logout += async () => { AppNavigation.ClearHistory(); await Navigation.PopToRootAsync(); };
    }

    // עדכון מצב לחצני הניווט בכל הופעה מחודשת של העמוד
    protected override void OnAppearing()
    {
        base.OnAppearing();
        BackButton.IsEnabled = AppNavigation.CanGoBack(Navigation);
        ForwardButton.IsEnabled = AppNavigation.CanGoForward;
        if (AppSession.CurrentUser != null)
            UserNameLabel.Text = $"משתמש: {AppSession.CurrentUser.Username}";
    }

    // לחצן "חזרה" בסרגל הניווט - חוזר לעמוד הקודם בהיסטוריה
    private async void OnBackClicked(object? sender, EventArgs e)
        => await AppNavigation.GoBackAsync(Navigation);

    // לחצן "הבא" בסרגל הניווט - חוזר לעמוד שנשמר במחסנית ה"הבא"
    private async void OnForwardClicked(object? sender, EventArgs e)
        => await AppNavigation.GoForwardAsync(Navigation);
}