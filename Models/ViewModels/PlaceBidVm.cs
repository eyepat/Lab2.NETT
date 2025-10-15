// Models/ViewModels/PlaceBidVm.cs
using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Models.ViewModels;

public class PlaceBidVm
{
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
}