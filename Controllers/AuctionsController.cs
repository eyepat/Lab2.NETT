using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectApp.Core.Interfaces;
using ProjectApp.Models.ViewModels;

namespace ProjectApp.Controllers;

[Authorize]
public class AuctionsController : Controller
{
    private readonly IProjectService _svc;
    private readonly UserManager<IdentityUser> _userManager;

    public AuctionsController(IProjectService svc, UserManager<IdentityUser> userManager)
    {
        _svc = svc;
        _userManager = userManager;
    }

    // LIST
    public async Task<IActionResult> Index()
    {
        var auctions = await _svc.ListActiveAuctionsAsync();
        var vms = auctions.Select(AuctionListItemVm.FromAuction).ToList();
        return View(vms);
    }

    // Mina bud
    public async Task<IActionResult> MyBids()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var auctions = await _svc.ListActiveAuctionsIBidOnAsync(userId);
        var vms = auctions.Select(AuctionListItemVm.FromAuction).ToList();
        return View(vms);
    }

    // DETAILS
    public async Task<IActionResult> Details(int id)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a == null) return NotFound();

        var emails = await BuildEmailMapAsync(a.Bids.Select(b => b.BidderUserId));
        return View(AuctionDetailsVm.FromAuction(a, emails: emails));
    }

    public IActionResult Create() => View(new AuctionCreateVm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuctionCreateVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var a = vm.ToAuction(userId);
        await _svc.CreateAuctionAsync(a.SellerUserId, a.Name, a.Description ?? "", a.StartPrice, a.EndsAt);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a == null) return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (a.SellerUserId != userId) return Forbid();
        return View(AuctionEditVm.FromAuction(a));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AuctionEditVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var a = await _svc.GetAuctionWithBidsAsync(vm.Id);
        if (a == null) return NotFound();
        if (a.SellerUserId != userId) return Forbid();
        vm.ApplyTo(a);
        await _svc.EditDescriptionAsync(userId, vm.Id, vm.Description);
        return RedirectToAction(nameof(Details), new { id = vm.Id });
    }
    
    [AllowAnonymous]
    public IActionResult Error() => View("Error");


    // PLACE BID – visar fel i Details + fyller e-post för budlistan
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceBid(int id, [Bind(Prefix = "PlaceBid")] PlaceBidVm vm)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a is null) return NotFound();

        if (!ModelState.IsValid)
        {
            var emailsInvalid = await BuildEmailMapAsync(a.Bids.Select(b => b.BidderUserId));
            return View("Details", AuctionDetailsVm.FromAuction(a, vm, emailsInvalid));
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        try
        {
            await _svc.PlaceBidAsync(userId, id, vm.Amount);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("PlaceBid.Amount", ex.Message);
            var emails = await BuildEmailMapAsync(a.Bids.Select(b => b.BidderUserId));
            return View("Details", AuctionDetailsVm.FromAuction(a, vm, emails));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var emails = await BuildEmailMapAsync(a.Bids.Select(b => b.BidderUserId));
            return View("Details", AuctionDetailsVm.FromAuction(a, vm, emails));
        }
    }

    // ⬇️ Hjälpare: hämta email för en mängd userIds via Identity
    private async Task<Dictionary<string, string?>> BuildEmailMapAsync(IEnumerable<string> userIds)
    {
        var map = new Dictionary<string, string?>();
        foreach (var id in userIds.Distinct())
        {
            var user = await _userManager.FindByIdAsync(id);
            map[id] = user?.Email;
        }
        return map;
    }
    
    // MY WIN AUCTIONS
    public async Task<IActionResult> Won()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var auctions = await _svc.ListWonAuctionsAsync(userId);
        var vms = auctions.Select(WonAuctionVm.FromAuction).ToList();
        return View(vms);
    }
}
