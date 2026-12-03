using SQLite;

namespace RanKot.Models;

// תגובה של משתמש על מניה
[Table("Comments")]
public class Comment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // מזהה המשתמש
    [Indexed]
    public int UserId { get; set; }

    // מזהה המניה
    [Indexed]
    public int StockId { get; set; }

    // תוכן התגובה
    public string Text { get; set; } = "";

    // תאריך יצירה
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
