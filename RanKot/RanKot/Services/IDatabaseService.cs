using RanKot.Models;

namespace RanKot.Services;

public interface IDatabaseService
{
    Task InitializeAsync();
    Task<User?> GetUserAsync(string username);
    Task<bool> DoesUserExistAsync(string username);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string username, string password);

    Task<List<Stock>> GetStocksAsync();
    Task<int> SaveStockAsync(Stock stock);
    Task<int> DeleteStockAsync(int stockId);
    Task<List<Comment>> GetCommentsByStockAsync(int stockId);
    Task<int> SaveCommentAsync(Comment comment);
}
