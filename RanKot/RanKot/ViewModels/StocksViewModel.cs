using System.Collections.ObjectModel;
using System.Windows.Input;
using RanKot.Models;

namespace RanKot.ViewModels;

public class StocksViewModel : BaseViewModel
{
    public ObservableCollection<Stock> Stocks { get; } = new();

    public ICommand SelectCommand { get; }
    public event Action<Stock>? StockSelected;

    public StocksViewModel()
    {
        SelectCommand = new Command<Stock>(s => { if (s != null) StockSelected?.Invoke(s); });

        Stocks.Add(new Stock { Symbol = "NVDA", Name = "NVIDIA", Price = 145.2, ChangePercent = 2.8, Rating = "STRONG_BUY" });
        Stocks.Add(new Stock { Symbol = "AAPL", Name = "Apple", Price = 230.5, ChangePercent = 1.2, Rating = "BUY" });
        Stocks.Add(new Stock { Symbol = "MSFT", Name = "Microsoft", Price = 420.1, ChangePercent = 0.4, Rating = "HOLD" });
        Stocks.Add(new Stock { Symbol = "TSLA", Name = "Tesla", Price = 245.8, ChangePercent = -1.9, Rating = "SELL" });
        Stocks.Add(new Stock { Symbol = "TEVA", Name = "Teva", Price = 16.3, ChangePercent = -3.1, Rating = "STRONG_SELL" });
    }
}