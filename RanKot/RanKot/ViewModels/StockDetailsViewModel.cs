using RanKot.Models;

namespace RanKot.ViewModels;

public class StockDetailsViewModel : BaseViewModel
{
    private Stock stock = new();
    public Stock Stock { get => stock; set => SetProperty(ref stock, value); }

    public StockDetailsViewModel(Stock stock)
    {
        Stock = stock;
    }
}