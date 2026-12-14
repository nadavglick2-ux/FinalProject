using Microsoft.Extensions.DependencyInjection;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<RegisterViewModel>();
        BindingContext = vm;
        vm.Registered += async () => await Navigation.PopAsync();
        vm.Back += async () => await Navigation.PopAsync();
    }
}
