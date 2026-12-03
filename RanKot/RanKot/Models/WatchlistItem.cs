using SQLite;

namespace RanKot.Models;

// מניה ברשימת המעקב של משתמש
[Table("Watchlist")]
public class WatchlistItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // מזהה המשתמש
    [Indexed]
    public int UserId { get; set; }

    // מזהה המניה
    [Indexed]
    public int StockId { get; set; }
}
