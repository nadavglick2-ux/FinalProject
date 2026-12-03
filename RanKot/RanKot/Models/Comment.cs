using SQLite;

namespace RanKot.Models;

// Tangible comment on a stock
[Table("Comments")]
public class Comment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed]
    public int StockId { get; set; }

    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
