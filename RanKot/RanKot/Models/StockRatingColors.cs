namespace RanKot.Models;

// צבעי הדירוג בממשק: כל דרגת דירוג מקבלת צבע משלה,
// מרצף של ירוק כהה (הדירוג הגבוה) דרך צהוב וכתום ועד אדום כהה (הנמוך).
// הצבעים נבחרו כך שהאות והרקע תמיד קריאים גם יחד.
public static class StockRatingColors
{
    // צבע הטקסט של האות לפי הדירוג
    public static Color GetTextColor(string? rating) => (rating ?? "").Trim().ToUpperInvariant() switch
    {
        "STRONG_BUY" or "A" => Color.FromArgb("#0B6E2F"),
        "BUY" or "B" => Color.FromArgb("#2E7D32"),
        "HOLD" or "C" => Color.FromArgb("#9A7B00"),
        "SELL" or "D" => Color.FromArgb("#C05600"),
        "STRONG_SELL" or "F" => Color.FromArgb("#B3261E"),
        _ => Color.FromArgb("#6B6B6B")
    };

    // צבע הרקע של תג הדירוג - גוון בהיר של אותו צבע
    public static Color GetBackgroundColor(string? rating) => (rating ?? "").Trim().ToUpperInvariant() switch
    {
        "STRONG_BUY" or "A" => Color.FromArgb("#D7F5E0"),
        "BUY" or "B" => Color.FromArgb("#E4F6E7"),
        "HOLD" or "C" => Color.FromArgb("#FFF6D6"),
        "SELL" or "D" => Color.FromArgb("#FFEBD6"),
        "STRONG_SELL" or "F" => Color.FromArgb("#FBE0DE"),
        _ => Color.FromArgb("#ECECEC")
    };

    // האות שמסמלת את הדירוג (A-F) - מוצגת לצד שם הדירוג
    public static string GetLetter(string? rating) => (rating ?? "").Trim().ToUpperInvariant() switch
    {
        "STRONG_BUY" or "A" => "A",
        "BUY" or "B" => "B",
        "HOLD" or "C" => "C",
        "SELL" or "D" => "D",
        "STRONG_SELL" or "F" => "F",
        _ => "?"
    };

    // הסבר קצר בעברית על משמעות הדירוג
    public static string GetDescription(string? rating) => (rating ?? "").Trim().ToUpperInvariant() switch
    {
        "STRONG_BUY" or "A" => "קנייה חזקה",
        "BUY" or "B" => "קנייה",
        "HOLD" or "C" => "החזקה",
        "SELL" or "D" => "מכירה",
        "STRONG_SELL" or "F" => "מכירה חזקה",
        _ => "לא ידוע"
    };

    // צבע המחיר: ירוק כשהמניה עלתה, אדום כשירדה, אפור כשאין שינוי
    public static Color GetPriceColor(double changePercent)
    {
        if (changePercent > 0) return Color.FromArgb("#1B8A3A");
        if (changePercent < 0) return Color.FromArgb("#C62828");
        return Color.FromArgb("#6B6B6B");
    }
}
