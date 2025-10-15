using System;
using System.Linq;
using ProjectApp.Core;

namespace ProjectApp.Models.ViewModels;

public class WonAuctionVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime EndsAtLocal { get; set; }
    public decimal WinningAmount { get; set; }

    public static WonAuctionVm FromAuction(Auction a)
    {
        var top = a.Bids.Any() ? a.Bids.Max(b => b.Amount) : 0m;
        return new WonAuctionVm
        {
            Id = a.Id,
            Name = a.Name,
            EndsAtLocal = a.EndsAt.ToLocalTime(),
            WinningAmount = top
        };
    }
}