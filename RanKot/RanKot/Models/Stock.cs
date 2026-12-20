using SQLite;

namespace RanKot.Models;

// מניה במערכת
[Table("Stocks")]
public class Stock
{
    // מזהה ייחודי - מספר עוקב
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // סימול המניה - חייב להיות ייחודי (למשל NVDA)
    [Unique]
    public string Symbol { get; set; } = "";
    // שם החברה
    public string Name { get; set; } = "";
    // מחיר אחרון
    public double Price { get; set; }
    // אחוז השינוי ביום האחרון
    public double ChangePercent { get; set; }
    // דירוג המניה (STRONG_SELL עד STRONG_BUY)
    public string Rating { get; set; } = "";
}