using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Services;

namespace Trading_App.Pages.Trading;

public class PortfolioModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly DemoMarketService _market;

    public PortfolioModel(ApplicationDbContext db, DemoMarketService market)
    {
        _db = db;
        _market = market;
    }

    public IList<HoldingRow> Holdings { get; set; } = [];
    public decimal TotalValue { get; set; }
    public decimal TotalProfitLoss { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        var holdings = await _db.PortfolioHoldings
            .Include(h => h.Equity)
            .Where(h => h.UserId == userId)
            .OrderBy(h => h.Equity!.Symbol)
            .ToListAsync();

        Holdings = holdings
            .Where(h => h.Equity is not null)
            .Select(h =>
            {
                var equity = h.Equity!;
                var series = _market.GetPriceSeries(equity);
                var currentPrice = series.Last().Price;
                var marketValue = h.Quantity * currentPrice;
                var profitLoss = marketValue - (h.Quantity * h.AverageCost);

                return new HoldingRow(
                    equity.Symbol,
                    equity.Name,
                    h.Quantity,
                    h.AverageCost,
                    currentPrice,
                    marketValue,
                    profitLoss,
                    _market.BuildSvgPolyline(series, 180, 52),
                    series.Min(p => p.Price),
                    series.Max(p => p.Price));
            })
            .ToList();

        TotalValue = Holdings.Sum(h => h.MarketValue);
        TotalProfitLoss = Holdings.Sum(h => h.ProfitLoss);
    }

    public string FormatMoney(decimal amount) => _market.FormatMoney(amount);

    public record HoldingRow(
        string Symbol,
        string Name,
        int Quantity,
        decimal AverageCost,
        decimal CurrentPrice,
        decimal MarketValue,
        decimal ProfitLoss,
        string Sparkline,
        decimal DayLow,
        decimal DayHigh);
}
