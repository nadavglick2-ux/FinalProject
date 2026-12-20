using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של רשימת המניות - טוען את המניות מהמסד ומנהל בחירת מניה
public class StocksViewModel : BaseViewModel
{
    // שירות מסד הנתונים - משמש לטעינת המניות
    private readonly IDatabaseService databaseService;

    // אוסף המניות המוצג ברשימה - מתעדכן אוטומטית בממשק
    public ObservableCollection<Stock> Stocks { get; } = new();

    // פקודת בחירת מניה מהרשימה
    public ICommand SelectCommand { get; }
    // אירוע בחירת מניה - העמוד המחבר פותח את מסך פרטי המניה
    public event Action<Stock>? StockSelected;

    public StocksViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;
        SelectCommand = new Command<Stock>(s => { if (s != null) StockSelected?.Invoke(s); });
        _ = LoadStocksAsync();
    }

    // טוען את כל המניות מהמסד וממלא את הרשימה;
    // בשגיאה רושם את הפרטים לפלט הדיבוג ולא שובר את האפליקציה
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
