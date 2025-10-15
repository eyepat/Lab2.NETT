using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectApp.Core;
using ProjectApp.Core.Interfaces;
using ProjectApp.Models.ViewModels;

namespace ProjectApp.Controllers;

[Authorize]
public class AuctionsController : Controller
{
    private readonly IProjectService _svc;
    public AuctionsController(IProjectService svc) => _svc = svc;

    // LIST
    public async Task<IActionResult> Index()
    {
        var auctions = await _svc.ListActiveAuctionsAsync();
        return View(auctions);
    }

    // DETAILS (returnerar VM)
    public async Task<IActionResult> Details(int id)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a == null) return NotFound();

        var vm = new AuctionDetailsVm
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            EndsAtLocal = a.EndsAt.ToLocalTime(),
            SellerUserId = a.SellerUserId,
            BidsDesc = a.Bids
                .OrderByDescending(b => b.Amount)
                .Select(b => new BidVm
                {
                    Amount = b.Amount,
                    PlacedAtLocal = b.PlacedAt.ToLocalTime(),
                    BidderUserId = b.BidderUserId
                }).ToList()
        };
        return View(vm);
    }

    // CREATE – GET
    public IActionResult Create() => View();

    // CREATE – POST
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuctionCreateVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _svc.CreateAuctionAsync(userId, vm.Name, vm.Description,
                                      vm.StartPrice, vm.EndsAtLocal.ToUniversalTime());
        return RedirectToAction(nameof(Index));
    }

    // EDIT – GET (endast ägare)
    public async Task<IActionResult> Edit(int id)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (a.SellerUserId != userId) return Forbid();

        return View(new AuctionEditVm { Id = a.Id, Description = a.Description });
    }

    // EDIT – POST (endast beskrivning)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AuctionEditVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _svc.EditDescriptionAsync(userId, vm.Id, vm.Description);
        return RedirectToAction(nameof(Details), new { id = vm.Id });
    }

    // PLACE BID – POST
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceBid(int id, [Bind(Prefix = "PlaceBid")] PlaceBidVm vm)
    {
        var a = await _svc.GetAuctionWithBidsAsync(id);
        if (a is null) return NotFound();

        if (!ModelState.IsValid)
            return View("Details", BuildDetailsVm(a, vm));

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        try
        {
            await _svc.PlaceBidAsync(userId, id, vm.Amount);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("PlaceBid.Amount", ex.Message);
            return View("Details", BuildDetailsVm(a, vm));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Details", BuildDetailsVm(a, vm));
        }
    }


// Hjälpare för att bygga VM till Details
    private static AuctionDetailsVm BuildDetailsVm(Auction a, PlaceBidVm? posted = null)
    {
        // högsta bud (null om inga bud)
        decimal? top = a.Bids.Any() ? a.Bids.Max(b => b.Amount) : (decimal?)null;
        return new AuctionDetailsVm
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            EndsAtLocal = a.EndsAt.ToLocalTime(),
            SellerUserId = a.SellerUserId,
            StartPrice = a.StartPrice,
            TopBid = top,
            BidsDesc = a.Bids
                .OrderByDescending(b => b.Amount)
                .Select(b => new BidVm
                {
                    Amount = b.Amount,
                    PlacedAtLocal = b.PlacedAt.ToLocalTime(),
                    BidderUserId = b.BidderUserId
                }).ToList(),
            PlaceBid = posted ?? new PlaceBidVm()
        };
    }



    
}
