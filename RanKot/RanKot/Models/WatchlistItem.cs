using SQLite;

namespace RanKot.Models;

// Stock on a user's watchlist
[Table("Watchlist")]
public class WatchlistItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed]
    public int StockId { get; set; }
}
