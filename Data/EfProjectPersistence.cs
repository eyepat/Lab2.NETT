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
            .Include(a => a.Bids) 
            .OrderBy(a => a.EndsAt)              
            .ToListAsync();

    public async Task<Auction?> FindAuctionAsync(int id, bool includeBids)
    {
        IQueryable<Auction> q = _db.Auctions;
        if (includeBids)
            q = q.Include(a => a.Bids);           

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
    public Task<List<Auction>> GetActiveAuctionsUserBidOnAsync(string userId)
        => _db.Auctions
            .Include(a => a.Bids) // så vi kan visa CurrentTopBid i list-VM
            .Where(a => a.EndsAt > DateTime.UtcNow
                        && a.Bids.Any(b => b.BidderUserId == userId))
            .OrderBy(a => a.EndsAt)
            .ToListAsync();
    public async Task<List<Auction>> GetEndedAuctionsUserWonAsync(string userId)
    {
        var now = DateTime.UtcNow;
        var query =
            _db.Auctions
                .Where(a => a.EndsAt <= now && a.Bids.Any())
                .Where(a =>
                    a.Bids
                        .OrderByDescending(b => b.Amount)
                        .Select(b => b.BidderUserId)
                        .First() == userId)
                .Include(a => a.Bids)    
                .OrderByDescending(a => a.EndsAt);

        return await query.ToListAsync();
    }

}
