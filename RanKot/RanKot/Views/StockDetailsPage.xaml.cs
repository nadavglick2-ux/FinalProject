using RanKot.Models;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class StockDetailsPage : ContentPage
{
    // בונה את מסך פרטי המניה עבור המניה שסופקה מהרשימה
    public StockDetailsPage(Stock stock)
    {
        InitializeComponent();
        BindingContext = new StockDetailsViewModel(stock);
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