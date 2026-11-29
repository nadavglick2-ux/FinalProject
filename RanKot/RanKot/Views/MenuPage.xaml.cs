using RanKot.ViewModels;

namespace RanKot.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
        var vm = new MenuViewModel();
        BindingContext = vm;
        vm.GoToStocks += async () => await Navigation.PushAsync(new StocksPage());
        vm.GoToAbout += async () => await Navigation.PushAsync(new AboutPage());
        vm.Logout += async () => await Navigation.PopToRootAsync();
    }
}