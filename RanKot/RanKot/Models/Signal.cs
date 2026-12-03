using SQLite;

namespace RanKot.Models;

// Saved analysis signal for a stock
[Table("Signals")]
public class Signal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int StockId { get; set; }

    public string Rating { get; set; } = "";

    public double Score { get; set; }

    public double Confidence { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
