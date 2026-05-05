using SQLite;
using FRIENDS.Models;

namespace FRIENDS.Services;

public class FriendRepository
{
    private readonly SQLiteAsyncConnection _db;

    public FriendRepository(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _ = _db.CreateTableAsync<Friend>();
    }

    public Task<List<Friend>> GetAllAsync() =>
        _db.Table<Friend>().OrderBy(f => f.Name).ToListAsync();

    public Task<int> SaveAsync(Friend friend) =>
        friend.Id == 0 ? _db.InsertAsync(friend) : _db.UpdateAsync(friend);

    public Task<int> DeleteAsync(Friend friend) =>
        _db.DeleteAsync(friend);
}
