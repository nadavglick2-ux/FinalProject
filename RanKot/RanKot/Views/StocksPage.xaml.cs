using Microsoft.Extensions.DependencyInjection;
using RanKot.Models;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class StocksPage : ContentPage
{
    public StocksPage()
    {
        InitializeComponent();
        var vm = IPlatformApplication.Current!.Services.GetRequiredService<StocksViewModel>();
        BindingContext = vm;
        vm.StockSelected += async s => await Navigation.PushAsync(new StockDetailsPage(s));
    }
}
