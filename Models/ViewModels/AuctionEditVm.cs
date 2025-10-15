// Models/ViewModels/AuctionEditVm.cs
using System.ComponentModel.DataAnnotations;
using ProjectApp.Core;

namespace ProjectApp.Models.ViewModels;

public class AuctionEditVm
{
    public int Id { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    // ➜ Prefill från domän
    public static AuctionEditVm FromAuction(Auction a) =>
        new AuctionEditVm { Id = a.Id, Description = a.Description };

    // ➜ Uppdatera domän (endast Description i vårt fall)
    public void ApplyTo(Auction a) => a.Description = Description?.Trim();
}