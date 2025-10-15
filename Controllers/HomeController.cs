using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProjectApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index() => View();

    // fångar ev. gamla länkar /Home/Create och skickar rätt
    public IActionResult Create() => RedirectToAction("Create", "Auctions");
    // valfritt: samma för /Home/Details, /Home/Edit
    public IActionResult Details(int id) => RedirectToAction("Details", "Auctions", new { id });
    public IActionResult Edit(int id) => RedirectToAction("Edit", "Auctions", new { id });
}