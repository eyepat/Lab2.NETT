using ProjectApp.Core;

namespace ProjectApp.Core.Interfaces;

public interface IProjectPersistence
{
    Task<int> AddAuctionAsync(Auction a);
    Task UpdateAuctionAsync(Auction a);
    Task<Auction?> FindAuctionAsync(int id, bool includeBids = false);
    Task<List<Auction>> GetActiveAuctionsAsync();
    Task AddBidAsync(Bid b);
}