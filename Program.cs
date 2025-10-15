using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using ProjectApp.Data;
using ProjectApp.Core;
using ProjectApp.Core.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------- DB ----------
builder.Services.AddDbContext<ApplicationIdentityDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("IdentityDb")));
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("AppDb")));

// ---------- DI ----------
builder.Services.AddScoped<IProjectPersistence, EfProjectPersistence>();
builder.Services.AddScoped<IProjectService, ProjectService>();

// ---------- Identity ----------
builder.Services.AddDefaultIdentity<IdentityUser>(opt =>
{
    opt.Password.RequiredLength = 6;
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireUppercase = false;
    opt.Password.RequireNonAlphanumeric = false;
    opt.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationIdentityDbContext>()
.AddDefaultUI();

// ---------- MVC + Authorize by default ----------
builder.Services.AddControllersWithViews(opt =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    opt.Filters.Add(new AuthorizeFilter(policy));
});

// ---------- Razor Pages (Identity UI) ----------
builder.Services.AddRazorPages(opt =>
{
    opt.Conventions.AllowAnonymousToAreaFolder("Identity", "/Account");
});

// ---------- Cookies ----------
builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Identity/Account/Login";
    opt.AccessDeniedPath = "/Identity/Account/AccessDenied";
    opt.SlidingExpiration = true;
});

var app = builder.Build();

// ---------- Pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Auctions/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ---------- Routes ----------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auctions}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
