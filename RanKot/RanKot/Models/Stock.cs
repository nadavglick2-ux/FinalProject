using SQLite;

namespace RanKot.Models;

// מניה במערכת
[Table("Stocks")]
public class Stock
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string Symbol { get; set; } = "";
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public double ChangePercent { get; set; }
    public string Rating { get; set; } = "";
}