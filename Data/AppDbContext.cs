using Microsoft.EntityFrameworkCore;
using ProjectApp.Core;

namespace ProjectApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        
        b.Entity<Auction>().HasIndex(x => x.EndsAt);
        
        b.Entity<Bid>()
            .Property(x => x.Amount)
            .HasConversion<double>()
            .HasColumnType("REAL");

        b.Entity<Bid>()
            .HasOne(x => x.Auction)
            .WithMany(a => a.Bids)
            .HasForeignKey(x => x.AuctionId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}