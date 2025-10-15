namespace ProjectApp.Models.ViewModels;

using System;
public class BidVm
{
    public decimal Amount { get; set; }
    public DateTime PlacedAtLocal { get; set; }
    public string BidderUserId { get; set; } = "";
}