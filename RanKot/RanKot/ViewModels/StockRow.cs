using RanKot.Models;

namespace RanKot.ViewModels;

// שורת מניה בתצוגה - עוטפת את מודל המניה ומוסיפה את הצבעים
// כך ה-XAML נשאר פשוט ולא צריך ממירים מיוחדים
public class StockRow
{
    public StockRow(Stock stock)
    {
        Symbol = stock.Symbol;
        Name = stock.Name;
        Price = stock.Price;
        ChangePercent = stock.ChangePercent;
        Rating = stock.Rating;

        PriceColor = StockRatingColors.GetPriceColor(stock.ChangePercent);
        RatingColor = StockRatingColors.GetTextColor(stock.Rating);
        RatingBackgroundColor = StockRatingColors.GetBackgroundColor(stock.Rating);
        RatingLetter = StockRatingColors.GetLetter(stock.Rating);
        RatingDescription = StockRatingColors.GetDescription(stock.Rating);

        // סימן החץ מראה מיד אם המניה עלתה או ירדה
        string arrow = stock.ChangePercent > 0 ? "▲" : stock.ChangePercent < 0 ? "▼" : "•";
        string sign = stock.ChangePercent > 0 ? "+" : "";
        ChangeText = $"{arrow} {sign}{stock.ChangePercent:N2}%";
        PriceText = stock.Price.ToString("N2");
    }

    public string Symbol { get; }
    public string Name { get; }
    public double Price { get; }
    public double ChangePercent { get; }
    public string Rating { get; }

    // המחיר בפורמט קריא
    public string PriceText { get; }

    // השינוי עם חץ ואחוז
    public string ChangeText { get; }

    // ירוק כשעלה, אדום כשירד - חל על המחיר והשינוי
    public Color PriceColor { get; }

    // צבע האות לפי דרגת הדירוג
    public Color RatingColor { get; }

    // רקע תג הדירוג - גוון בהיר של אותו צבע
    public Color RatingBackgroundColor { get; }

    // האות A-F
    public string RatingLetter { get; }

    // משמעות הדירוג בעברית
    public string RatingDescription { get; }
}
