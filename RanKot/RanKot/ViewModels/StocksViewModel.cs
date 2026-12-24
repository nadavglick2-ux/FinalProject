using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של רשימת המניות:
// טוען את המניות מהמסד, מחפש טיקרים חדשים דרך שירות הנתונים המקומי,
// ורענון אוטומטי של המחירים כל 15 דקות (רק על המחשב הזה).
public class StocksViewModel : BaseViewModel
{
    // שירות מסד הנתונים - משמש לטעינה ולשמירה של המניות
    private readonly IDatabaseService databaseService;
    // שירות נתוני השוק - yfinance עם גיבוי ל-Twelve Data
    private readonly IStockService stockService;

    // טיימר הרענון האוטומטי - פועל כל 15 דקות
    private System.Timers.Timer? refreshTimer;

    private string searchText = "";
    private string statusMessage = "";
    private bool isBusy;
    private StockSearchResult? selectedSuggestion;

    // אוסף המניות המוצג ברשימה - מתעדכן אוטומטית בממשק
    public ObservableCollection<StockRow> Stocks { get; } = new();

    // הצעות החיפוש שמוצגות מתחת לתיבת החיפוש
    public ObservableCollection<StockSearchResult> Suggestions { get; } = new();

    // פקודת בחירת מניה מהרשימה
    public ICommand SelectCommand { get; }
    // פקודת חיפוש טיקר
    public ICommand SearchCommand { get; }
    // פקודת רענון ידני של כל המחירים
    public ICommand RefreshCommand { get; }
    // פקודת הוספת ההצעה הנבחרת לרשימה
    public ICommand AddStockCommand { get; }

    // אירוע בחירת מניה - העמוד המחבר פותח את מסך פרטי המניה
    public event Action<Stock>? StockSelected;

    public StocksViewModel(IDatabaseService databaseService, IStockService stockService)
    {
        this.databaseService = databaseService;
        this.stockService = stockService;

        SelectCommand = new Command<StockRow>(row =>
        {
            if (row != null) OpenStock(row.Symbol);
        });

        SearchCommand = new Command(async () => await SearchAsync());
        RefreshCommand = new Command(async () => await RefreshAllQuotesAsync());
        AddStockCommand = new Command<StockSearchResult>(async s => await AddStockAsync(s));

        _ = InitializeAsync();
    }

    // טקסט החיפוש שהמשתמש מקליד
    public string SearchText
    {
        get => searchText;
        set => SetProperty(ref searchText, value);
    }

    // הודעת מצב: מקור הנתונים, זמן העדכון או שגיאה
    public string StatusMessage
    {
        get => statusMessage;
        set => SetProperty(ref statusMessage, value);
    }

    // האם מתבצעת פעולה ברקע - משמש למחוון הטעינה
    public bool IsBusy
    {
        get => isBusy;
        set => SetProperty(ref isBusy, value);
    }

    // ההצעה שנבחרה מרשימת החיפוש
    public StockSearchResult? SelectedSuggestion
    {
        get => selectedSuggestion;
        set => SetProperty(ref selectedSuggestion, value);
    }

    // טוען את המניות מהמסד, מפעיל את השרת ומתחיל את הרענון האוטומטי
    private async Task InitializeAsync()
    {
        await LoadStocksAsync();

        bool started = await stockService.StartAsync();
        if (!started)
        {
            StatusMessage = "שירות הנתונים לא זמין - מוצגים המחירים השמורים.";
            return;
        }

        StartRefreshTimer();
        await RefreshAllQuotesAsync();
    }

    // מפעיל טיימר שירענן את המחירים כל 15 דקות כל עוד האפליקציה רצה
    private void StartRefreshTimer()
    {
        StopRefreshTimer();
        refreshTimer = new System.Timers.Timer(TimeSpan.FromMinutes(15).TotalMilliseconds)
        {
            AutoReset = true
        };
        refreshTimer.Elapsed += async (_, _) => await RefreshAllQuotesAsync();
        refreshTimer.Start();
    }

    // עוצר ומשחרר את הטיימר
    private void StopRefreshTimer()
    {
        if (refreshTimer != null)
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();
            refreshTimer = null;
        }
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
                Stocks.Add(new StockRow(stock));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to load stocks: {ex.Message}");
        }
    }

    // מביא מחיר מעודכן לכל מניה ברשימה, שומר במסד ומרענן את התצוגה
    private async Task RefreshAllQuotesAsync()
    {
        if (Stocks.Count == 0) return;

        IsBusy = true;
        int updated = 0;

        try
        {
            var stocks = await databaseService.GetStocksAsync();
            foreach (var stock in stocks)
            {
                var quote = await stockService.GetQuoteAsync(stock.Symbol);
                if (quote == null) continue;

                stock.Price = quote.Price;
                stock.ChangePercent = quote.PercentChange;
                if (!string.IsNullOrWhiteSpace(quote.Name)) stock.Name = quote.Name;

                await databaseService.SaveStockAsync(stock);
                updated++;
            }

            await LoadStocksAsync();

            StatusMessage = updated > 0
                ? $"עודכנו {updated} מניות · עדכון אוטומטי כל 15 דקות"
                : "לא התקבלו נתונים חדשים.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Refresh failed: {ex.Message}");
            StatusMessage = "שגיאה בעדכון המחירים.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // מחפש טיקרים לפי הטקסט וממלא את רשימת ההצעות
    public async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return;

        IsBusy = true;
        StatusMessage = "מחפש...";

        var results = await stockService.SearchAsync(SearchText);

        Suggestions.Clear();
        foreach (var result in results)
            Suggestions.Add(result);

        IsBusy = false;
        StatusMessage = Suggestions.Count == 0
            ? "לא נמצאו תוצאות. נסה סימול מדויק כמו NVDA."
            : $"נמצאו {Suggestions.Count} תוצאות. לחץ על מניה כדי להוסיף אותה.";
    }

    // מוסיף מניה חדשה לרשימה ולוקח עבורה מחיר עדכני
    private async Task AddStockAsync(StockSearchResult? suggestion)
    {
        if (suggestion == null) return;

        IsBusy = true;
        try
        {
            var existing = await databaseService.GetStocksAsync();
            if (existing.Any(s => string.Equals(s.Symbol, suggestion.Symbol, StringComparison.OrdinalIgnoreCase)))
            {
                StatusMessage = $"{suggestion.Symbol} כבר נמצאת ברשימה.";
                return;
            }

            var quote = await stockService.GetQuoteAsync(suggestion.Symbol);

            var stock = new Stock
            {
                Symbol = suggestion.Symbol,
                Name = quote?.Name ?? suggestion.Name,
                Price = quote?.Price ?? 0,
                ChangePercent = quote?.PercentChange ?? 0,
                Rating = "HOLD"
            };

            await databaseService.SaveStockAsync(stock);
            await LoadStocksAsync();

            Suggestions.Clear();
            SearchText = "";
            StatusMessage = $"{suggestion.Symbol} נוספה לרשימה.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Add stock failed: {ex.Message}");
            StatusMessage = "שגיאה בהוספת המניה.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // פותח את מסך פרטי המניה לפי הסימול
    private void OpenStock(string symbol)
    {
        var stock = Stocks.FirstOrDefault(r => r.Symbol == symbol);
        if (stock == null) return;

        var model = new Stock
        {
            Symbol = stock.Symbol,
            Name = stock.Name,
            Price = stock.Price,
            ChangePercent = stock.ChangePercent,
            Rating = stock.Rating
        };
        StockSelected?.Invoke(model);
    }

    // עוצר את הרענון כשעוזבים את המסך
    public void StopRefresh() => StopRefreshTimer();
}
