namespace ProjectApp.Models.ViewModels;
using System;
using System.Collections.Generic;

public class AuctionDetailsVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateTime EndsAtLocal { get; set; }
    public string SellerUserId { get; set; } = "";
    public decimal StartPrice { get; set; }
    public decimal? TopBid { get; set; } 
    public decimal MinAllowedBid => Math.Max(StartPrice, TopBid ?? 0m);
    public List<BidVm> BidsDesc { get; set; } = new();
    public PlaceBidVm PlaceBid { get; set; } = new();
}