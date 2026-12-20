using RanKot.Models;

namespace RanKot.ViewModels;

// ה-ViewModel של מסך פרטי המניה - מציג את נתוני המניה שנבחרה
public class StockDetailsViewModel : BaseViewModel
{
    // המניה המוצגת במסך
    private Stock stock = new();
    public Stock Stock { get => stock; set => SetProperty(ref stock, value); }

    public StockDetailsViewModel(Stock stock)
    {
        Stock = stock;
    }
}