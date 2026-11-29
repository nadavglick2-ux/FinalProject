using RanKot.ViewModels;

namespace RanKot.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        var vm = new LoginViewModel();
        BindingContext = vm;
        vm.GoToRegister += async () => await Navigation.PushAsync(new RegisterPage());
        vm.LoggedIn += async () => await Navigation.PushAsync(new MenuPage());
    }
}
