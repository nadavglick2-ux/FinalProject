using RanKot.Models;
using RanKot.ViewModels;

namespace RanKot.Views;

public partial class StockDetailsPage : ContentPage
{
    public StockDetailsPage(Stock stock)
    {
        InitializeComponent();
        BindingContext = new StockDetailsViewModel(stock);
    }
}