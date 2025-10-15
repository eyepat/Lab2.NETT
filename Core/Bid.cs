namespace ProjectApp.Core;

public class Bid
{
    public int Id { get; set; }
    public string BidderUserId { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;

    public int AuctionId { get; set; }
    public Auction? Auction { get; set; }
}