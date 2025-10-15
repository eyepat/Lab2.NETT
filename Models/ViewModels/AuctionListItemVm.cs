namespace ProjectApp.Models.ViewModels;

using System;
using System.Linq;
using ProjectApp.Core;

public class AuctionListItemVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime EndsAtLocal { get; set; }
    public decimal? CurrentTopBid { get; set; }
    public string SellerUserId { get; set; } = "";

    // Lärar-stil: statisk fabriksmappning
    public static AuctionListItemVm FromAuction(Auction a) => new()
    {
        Id = a.Id,
        Name = a.Name,
        EndsAtLocal = a.EndsAt.ToLocalTime(),
        CurrentTopBid = (a.Bids != null && a.Bids.Any()) ? a.Bids.Max(b => b.Amount) : (decimal?)null,
        SellerUserId = a.SellerUserId
    };
}