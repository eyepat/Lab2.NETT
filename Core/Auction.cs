namespace ProjectApp.Core;

public class Auction
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string SellerUserId { get; set; } = "";
    public decimal StartPrice { get; set; }
    public DateTime EndsAt { get; set; }

    public List<Bid> Bids { get; set; } = new();
}