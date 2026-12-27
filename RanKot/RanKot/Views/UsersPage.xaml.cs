using Microsoft.Extensions.DependencyInjection;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class UsersPage : ContentPage
{
    // בונה את מסך ניהול המשתמשים: מקשר את ה-ViewModel ממכולת התלויות
    public UsersPage()
    {
        InitializeComponent();
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<UsersViewModel>();
        BindingContext = vm;
    }

    // עדכון מצב לחצני הניווט ושם המשתמש בכל הופעה מחודשת של העמוד;
    // שכבת ביטחון נוספת - המסך מיועד למנהל בלבד (הכפתור בתפריט מוסתר
    // למשתמשים רגילים), ולכן כל הופעה ללא הרשאת מנהל מחזירה אחורה
    protected override async void OnAppearing()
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

        if (!AppSession.IsAdmin)
            await AppNavigation.GoBackAsync(Navigation);
    }

    // לחצן "חזרה" בסרגל הניווט - חוזר לעמוד הקודם בהיסטוריה
    private async void OnBackClicked(object? sender, EventArgs e)
        => await AppNavigation.GoBackAsync(Navigation);

    // לחצן "הבא" בסרגל הניווט - חוזר לעמוד שנשמר במחסנית ה"הבא"
    private async void OnForwardClicked(object? sender, EventArgs e)
        => await AppNavigation.GoForwardAsync(Navigation);
}