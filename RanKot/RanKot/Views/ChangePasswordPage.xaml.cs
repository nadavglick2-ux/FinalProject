using Microsoft.Extensions.DependencyInjection;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class ChangePasswordPage : ContentPage
{
    // בונה את מסך שינוי הסיסמה: ה-ViewModel נבנה עם מזהה המשתמש המחובר
    // (בדומה ל-StockDetailsViewModel שמקבל פרמטר בבנייה) ושירות מסד הנתונים
    public ChangePasswordPage()
    {
        InitializeComponent();
        var databaseService = IPlatformApplication.Current!.Services.GetRequiredService<IDatabaseService>();
        BindingContext = new ChangePasswordViewModel(AppSession.CurrentUser!.Id, databaseService);
    }

    // עדכון מצב לחצני הניווט ושם המשתמש בכל הופעה מחודשת של העמוד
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