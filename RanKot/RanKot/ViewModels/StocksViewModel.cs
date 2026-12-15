using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

public class StocksViewModel : BaseViewModel
{
    private readonly IDatabaseService databaseService;

    public ObservableCollection<Stock> Stocks { get; } = new();

    public ICommand SelectCommand { get; }
    public event Action<Stock>? StockSelected;

    public StocksViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;
        SelectCommand = new Command<Stock>(s => { if (s != null) StockSelected?.Invoke(s); });
        _ = LoadStocksAsync();
    }

    private async Task LoadStocksAsync()
    {
        try
        {
            var stocks = await databaseService.GetStocksAsync();
            Stocks.Clear();
            foreach (var stock in stocks)
                Stocks.Add(stock);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to load stocks: {ex.Message}");
        }
    }
}
