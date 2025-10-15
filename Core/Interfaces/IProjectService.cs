using ProjectApp.Core;

namespace ProjectApp.Core.Interfaces;

public interface IProjectService
{
    Task<int> CreateAuctionAsync(string userId, string name, string? description, decimal startPrice, DateTime endsAt);
    Task<List<Auction>> ListActiveAuctionsAsync();
    Task<Auction?> GetAuctionWithBidsAsync(int id);
    Task EditDescriptionAsync(string userId, int auctionId, string? newDescription);
    Task PlaceBidAsync(string userId, int auctionId, decimal amount);
    Task<List<Auction>> ListActiveAuctionsIBidOnAsync(string userId);
    Task<List<Auction>> ListWonAuctionsAsync(string userId);
}