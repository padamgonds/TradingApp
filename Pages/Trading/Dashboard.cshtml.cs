using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Models;
using Trading_App.Services;

namespace Trading_App.Pages.Trading;

public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly DemoMarketService _market;

    public DashboardModel(ApplicationDbContext db, DemoMarketService market)
    {
        _db = db;
        _market = market;
    }

    public IList<EquityRow> Equities { get; set; } = [];
    public IList<TradeOrder> RecentOrders { get; set; } = [];
    public decimal PortfolioValue { get; set; }
    public int HoldingCount { get; set; }
    public int OrderCount { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var equities = await _db.Equities.OrderBy(e => e.Symbol).ToListAsync();
        Equities = equities
            .Select(e =>
            {
                var currentPrice = _market.GetCurrentPrice(e);
                var priceChange = currentPrice - e.LastPrice;
                var priceChangePercent = e.LastPrice == 0 ? 0 : priceChange / e.LastPrice * 100;
                return new EquityRow(e.Id, e.Symbol, e.Name, currentPrice, priceChange, priceChangePercent);
            })
            .ToList();

        RecentOrders = await _db.TradeOrders
            .Include(o => o.Equity)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.PlacedAtUtc)
            .Take(5)
            .ToListAsync();

        var holdings = await _db.PortfolioHoldings
            .Include(h => h.Equity)
            .Where(h => h.UserId == userId)
            .ToListAsync();

        PortfolioValue = holdings.Sum(h => h.Quantity * (h.Equity is null ? 0 : _market.GetCurrentPrice(h.Equity)));
        HoldingCount = holdings.Count;
        OrderCount = await _db.TradeOrders.CountAsync(o => o.UserId == userId);
    }

    public string FormatMoney(decimal amount) => _market.FormatMoney(amount);

    public string FormatPercent(decimal percent) => _market.FormatPercent(percent);

    public record EquityRow(int Id, string Symbol, string Name, decimal CurrentPrice, decimal PriceChange, decimal PriceChangePercent);
}
