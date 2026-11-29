using RanKot.Models;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class StocksPage : ContentPage
{
    public StocksPage()
    {
        InitializeComponent();
        var vm = new StocksViewModel();
        BindingContext = vm;
        vm.StockSelected += async s => await Navigation.PushAsync(new StockDetailsPage(s));
    }
}