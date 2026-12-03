using SQLite;

namespace RanKot.Models;

// אות ניתוח שמור למניה
[Table("Signals")]
public class Signal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // מזהה המניה
    [Indexed]
    public int StockId { get; set; }

    // דירוג
    public string Rating { get; set; } = "";

    // ציון משוקלל
    public double Score { get; set; }

    // רמת ביטחון
    public double Confidence { get; set; }

    // תאריך יצירה
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
