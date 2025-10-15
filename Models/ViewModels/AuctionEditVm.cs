namespace ProjectApp.Models.ViewModels;
using System.ComponentModel.DataAnnotations;


public class AuctionEditVm
{
    public int Id { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }
}