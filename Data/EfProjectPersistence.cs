// EfProjectPersistence.cs
using Microsoft.EntityFrameworkCore;
using ProjectApp.Core;
using ProjectApp.Core.Interfaces;

namespace ProjectApp.Data;

public class EfProjectPersistence : IProjectPersistence
{
    private readonly AppDbContext _db;
    public EfProjectPersistence(AppDbContext db) => _db = db;

    public async Task<int> AddAuctionAsync(Auction a)
    {
        _db.Auctions.Add(a);
        await _db.SaveChangesAsync();
        return a.Id;
    }

    public Task<List<Auction>> GetActiveAuctionsAsync()
        => _db.Auctions
            .Where(a => a.EndsAt > DateTime.UtcNow)
            .OrderBy(a => a.EndsAt)               // OK: DateTime funkar i SQLite
            .ToListAsync();

    public async Task<Auction?> FindAuctionAsync(int id, bool includeBids)
    {
        IQueryable<Auction> q = _db.Auctions;
        if (includeBids)
            q = q.Include(a => a.Bids);            // INGEN OrderBy på b.Amount här

        return await q.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task UpdateAuctionAsync(Auction a)
    {
        _db.Auctions.Update(a);
        await _db.SaveChangesAsync();
    }

    public async Task AddBidAsync(Bid b)
    {
        _db.Bids.Add(b);
        await _db.SaveChangesAsync();
    }
}