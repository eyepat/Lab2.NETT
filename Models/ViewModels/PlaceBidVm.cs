namespace ProjectApp.Models.ViewModels;
using System.ComponentModel.DataAnnotations;
public class PlaceBidVm
{
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
}