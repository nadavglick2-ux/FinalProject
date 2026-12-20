using Microsoft.Extensions.DependencyInjection;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class LoginPage : ContentPage
{
    // בונה את מסך ההתחברות: מקשר את ה-ViewModel ומגדיר את אירועי הניווט
    public LoginPage()
    {
        InitializeComponent();
        // שליפת ה-ViewModel ממכולת התלויות
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<LoginViewModel>();
        BindingContext = vm;
        // מעבר למסך ההרשמה - דרך שירות הניווט כדי לנהל היסטוריית "הבא"
        vm.GoToRegister += async () => await AppNavigation.PushAsync(Navigation, new RegisterPage());
        // מעבר לתפריט הראשי לאחר התחברות מוצלחת
        vm.LoggedIn += async () => await AppNavigation.PushAsync(Navigation, new MenuPage());
    }
}
