using Microsoft.Extensions.DependencyInjection;
using RanKot.Models;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class StocksPage : ContentPage
{
    private readonly StocksViewModel vm;

    // בונה את מסך רשימת המניות: מקשר את ה-ViewModel ומגדיר את אירוע הבחירה
    public StocksPage()
    {
        InitializeComponent();
        // שליפת ה-ViewModel ממכולת התלויות
        vm = IPlatformApplication.Current!.Services.GetRequiredService<StocksViewModel>();
        BindingContext = vm;
        // מעבר למסך פרטי המניה - דרך שירות הניווט לניהול היסטוריית "הבא"
        vm.StockSelected += async s => await AppNavigation.PushAsync(Navigation, new StockDetailsPage(s));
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

    // עצירת טיימר הרענון כשעוזבים את המסך, כדי שלא ירוץ ברקע לחינם
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.StopRefresh();
    }

    // לחצן "חזרה" בסרגל הניווט - חוזר לעמוד הקודם בהיסטוריה
    private async void OnBackClicked(object? sender, EventArgs e)
        => await AppNavigation.GoBackAsync(Navigation);

    // לחצן "הבא" בסרגל הניווט - חוזר לעמוד שנשמר במחסנית ה"הבא"
    private async void OnForwardClicked(object? sender, EventArgs e)
        => await AppNavigation.GoForwardAsync(Navigation);
}
