namespace ProjectApp.Models.ViewModels;
using System;

public class AuctionListItemVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime EndsAtLocal { get; set; }   // för visning i lokal tid
    public decimal? CurrentTopBid { get; set; } // valfritt att visa
}