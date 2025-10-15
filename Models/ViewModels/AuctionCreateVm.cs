using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Models.ViewModels;

public class AuctionCreateVm
{
    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal StartPrice { get; set; }

    [Display(Name = "Ends (local time)")]
    public DateTime EndsAtLocal { get; set; } = DateTime.Now.AddDays(3);
}