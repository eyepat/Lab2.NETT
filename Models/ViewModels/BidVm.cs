using System;
using ProjectApp.Core;

namespace ProjectApp.Models.ViewModels;

public class BidVm
{
    public decimal Amount { get; set; }
    public DateTime PlacedAtLocal { get; set; }
    public string BidderUserId { get; set; } = "";
    public string? BidderEmail { get; set; }   // ⬅️ NYTT

    public static BidVm FromBid(Bid b) => new BidVm
    {
        Amount = b.Amount,
        PlacedAtLocal = b.PlacedAt.ToLocalTime(),
        BidderUserId = b.BidderUserId
    };
}