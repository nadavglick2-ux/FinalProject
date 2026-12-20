using Microsoft.Extensions.DependencyInjection;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class RegisterPage : ContentPage
{
    // בונה את מסך ההרשמה: מקשר את ה-ViewModel ומגדיר את אירועי הניווט
    public RegisterPage()
    {
        InitializeComponent();
        // שליפת ה-ViewModel ממכולת התלויות
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<RegisterViewModel>();
        BindingContext = vm;
        // לאחר הרשמה מוצלחת - חוזרים למסך ההתחברות (העמוד נשמר בהיסטוריית הניווט)
        vm.Registered += async () => await AppNavigation.GoBackAsync(Navigation);
        // לחצן "חזרה" בטופס ההרשמה - חוזר למסך ההתחברות
        vm.Back += async () => await AppNavigation.GoBackAsync(Navigation);
    }

    // עדכון מצב לחצני הניווט בכל הופעה מחודשת של העמוד
    protected override void OnAppearing()
    {
        base.OnAppearing();
        BackButton.IsEnabled = AppNavigation.CanGoBack(Navigation);
        ForwardButton.IsEnabled = AppNavigation.CanGoForward;
    }

    // לחצן "חזרה" בסרגל הניווט - חוזר לעמוד הקודם בהיסטוריה
    private async void OnBackClicked(object? sender, EventArgs e)
        => await AppNavigation.GoBackAsync(Navigation);

    // לחצן "הבא" בסרגל הניווט - חוזר לעמוד שנשמר במחסנית ה"הבא"
    private async void OnForwardClicked(object? sender, EventArgs e)
        => await AppNavigation.GoForwardAsync(Navigation);
}
