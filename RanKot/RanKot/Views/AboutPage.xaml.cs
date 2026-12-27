using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class AboutPage : ContentPage
{
    // בונה את מסך "אודות" ומקשר את ה-ViewModel
    public AboutPage()
    {
        InitializeComponent();
        BindingContext = new AboutViewModel();
    }

    // עדכון מצב לחצני הניווט בכל הופעה מחודשת של העמוד
    protected override void OnAppearing()
    {
        base.OnAppearing();
        BackButton.IsEnabled = AppNavigation.CanGoBack(Navigation);
        ForwardButton.IsEnabled = AppNavigation.CanGoForward;
        // זיהוי המשתמש לפי סוג החשבון: מנהל או משתמש רשום
        if (AppSession.CurrentUser != null)
        {
            string roleLabel = AppSession.IsAdmin ? "מנהל" : "משתמש";
            UserNameLabel.Text = $"{roleLabel}: {AppSession.CurrentUser.Username}";
        }
    }

    // לחצן "חזרה" בסרגל הניווט - חוזר לעמוד הקודם בהיסטוריה
    private async void OnBackClicked(object? sender, EventArgs e)
        => await AppNavigation.GoBackAsync(Navigation);

    // לחצן "הבא" בסרגל הניווט - חוזר לעמוד שנשמר במחסנית ה"הבא"
    private async void OnForwardClicked(object? sender, EventArgs e)
        => await AppNavigation.GoForwardAsync(Navigation);
}