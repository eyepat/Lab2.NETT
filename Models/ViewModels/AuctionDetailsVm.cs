using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ProjectApp.Core;

namespace ProjectApp.Models.ViewModels;

public class AuctionDetailsVm
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }

    [Display(Name = "Ends")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
    public DateTime EndsAtLocal { get; set; }

    [ScaffoldColumn(false)]
    public string SellerUserId { get; set; } = "";

    [Display(Name = "Start price")]
    public decimal StartPrice { get; set; }

    [Display(Name = "Current top bid")]
    public decimal? TopBid { get; set; }

    public decimal MinAllowedBid => Math.Max(StartPrice, TopBid ?? 0m);

    public List<BidVm> BidsDesc { get; set; } = new();
    public PlaceBidVm PlaceBid { get; set; } = new();

   
    public static AuctionDetailsVm FromAuction(
        Auction a,
        PlaceBidVm? posted = null,
        IDictionary<string, string?>? emails = null)
    {
        var top = a.Bids.Any() ? a.Bids.Max(b => b.Amount) : (decimal?)null;

        var bids = a.Bids
            .OrderByDescending(b => b.Amount)
            .Select(b =>
            {
                var vm = BidVm.FromBid(b);
                if (emails != null && emails.TryGetValue(b.BidderUserId, out var mail))
                    vm.BidderEmail = mail;
                return vm;
            })
            .ToList();

        return new AuctionDetailsVm
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            EndsAtLocal = a.EndsAt.ToLocalTime(),
            SellerUserId = a.SellerUserId,
            StartPrice = a.StartPrice,
            TopBid = top,
            BidsDesc = bids,
            PlaceBid = posted ?? new PlaceBidVm()
        };
    }
}
