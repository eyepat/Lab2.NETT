using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectApp.Core.Interfaces;

namespace ProjectApp.Core;

public class ProjectService : IProjectService
{
    private readonly IProjectPersistence _p;
    public ProjectService(IProjectPersistence p) => _p = p;

    // CREATE AUCTION
    public async Task<int> CreateAuctionAsync(string userId, string name, string? description, decimal startPrice, DateTime endsAt)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
        if (endsAt <= DateTime.UtcNow) throw new ArgumentException("EndsAt must be in the future");

        var a = new Auction
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            StartPrice = startPrice < 0 ? 0 : startPrice,
            EndsAt = endsAt,
            SellerUserId = userId
        };
        return await _p.AddAuctionAsync(a);
    }

    public Task<List<Auction>> ListActiveAuctionsAsync() =>
        _p.GetActiveAuctionsAsync();

    public Task<Auction?> GetAuctionWithBidsAsync(int id) =>
        _p.FindAuctionAsync(id, includeBids: true);

    // EDIT (endast beskrivning, endast ägare)
    public async Task EditDescriptionAsync(string userId, int auctionId, string? newDescription)
    {
        var a = await _p.FindAuctionAsync(auctionId, includeBids: false)
                ?? throw new KeyNotFoundException("Auction not found");

        if (a.SellerUserId != userId)
            throw new UnauthorizedAccessException("Only owner can edit description");

        a.Description = newDescription?.Trim();
        await _p.UpdateAuctionAsync(a);
    }

    // PLACE BID (ej egen auktion, måste vara aktiv, belopp > max)
    public async Task PlaceBidAsync(string userId, int auctionId, decimal amount)
    {
        var a = await _p.FindAuctionAsync(auctionId, includeBids: true)
                ?? throw new KeyNotFoundException("Auction not found");

        if (a.SellerUserId == userId)
            throw new InvalidOperationException("Cannot bid on your own auction");

        if (a.EndsAt <= DateTime.UtcNow)
            throw new InvalidOperationException("Auction has ended");

        var top = a.Bids.Any() ? a.Bids.Max(b => b.Amount) : a.StartPrice;
        if (amount <= top)
            throw new ArgumentException("Bid must be higher than current top or start price");

        await _p.AddBidAsync(new Bid
        {
            AuctionId = auctionId,
            BidderUserId = userId,
            Amount = amount,
            PlacedAt = DateTime.UtcNow
        });
        
    }
    public Task<List<Auction>> ListActiveAuctionsIBidOnAsync(string userId) =>
        _p.GetActiveAuctionsUserBidOnAsync(userId);
    public Task<List<Auction>> ListWonAuctionsAsync(string userId) =>
        _p.GetEndedAuctionsUserWonAsync(userId);
}
