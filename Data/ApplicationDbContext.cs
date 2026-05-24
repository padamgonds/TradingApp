using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Trading_App.Models;

namespace Trading_App.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Equity> Equities => Set<Equity>();
    public DbSet<PortfolioHolding> PortfolioHoldings => Set<PortfolioHolding>();
    public DbSet<TradeOrder> TradeOrders => Set<TradeOrder>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Equity>()
            .HasIndex(e => e.Symbol)
            .IsUnique();

        builder.Entity<PortfolioHolding>()
            .HasIndex(h => new { h.UserId, h.EquityId })
            .IsUnique();

    }
}
