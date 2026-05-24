using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Services;

namespace Trading_App.Pages.Admin;

public class UsersModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly DemoMarketService _market;

    public UsersModel(ApplicationDbContext db, UserManager<IdentityUser> userManager, DemoMarketService market)
    {
        _db = db;
        _userManager = userManager;
        _market = market;
    }

    public IList<UserRow> Users { get; set; } = [];
    public IList<OrderRow> RecentOrders { get; set; } = [];
    public IList<HoldingRow> Holdings { get; set; } = [];
    public int UserCount { get; set; }
    public int TradingUserCount { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalMarketValue { get; set; }

    public async Task OnGetAsync()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var userEmails = users.ToDictionary(u => u.Id, u => u.Email ?? u.UserName ?? u.Id);

        var orderGroups = await _db.TradeOrders
            .GroupBy(o => o.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                Count = g.Count(),
                LastTradeAtUtc = g.Max(o => o.PlacedAtUtc)
            })
            .ToDictionaryAsync(x => x.UserId);

        var holdingRows = await _db.PortfolioHoldings
            .Include(h => h.Equity)
            .ToListAsync();

        var holdingGroups = holdingRows
            .GroupBy(h => h.UserId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    Count = g.Count(),
                    Value = g.Sum(h => h.Quantity * (h.Equity is null ? 0 : _market.GetCurrentPrice(h.Equity)))
                });

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            orderGroups.TryGetValue(user.Id, out var orderSummary);
            holdingGroups.TryGetValue(user.Id, out var holdingSummary);

            Users.Add(new UserRow(
                user.Email ?? user.UserName ?? user.Id,
                string.Join(", ", roles.DefaultIfEmpty("User")),
                orderSummary?.Count ?? 0,
                holdingSummary?.Count ?? 0,
                holdingSummary?.Value ?? 0,
                orderSummary?.LastTradeAtUtc));
        }

        UserCount = users.Count;
        TradingUserCount = Users.Count(u => u.OrderCount > 0 || u.HoldingCount > 0);
        TotalOrders = Users.Sum(u => u.OrderCount);
        TotalMarketValue = Users.Sum(u => u.PortfolioValue);

        var recentOrders = await _db.TradeOrders
            .Include(o => o.Equity)
            .OrderByDescending(o => o.PlacedAtUtc)
            .Take(10)
            .ToListAsync();

        RecentOrders = recentOrders
            .Select(o => new OrderRow(
                userEmails.ContainsKey(o.UserId) ? userEmails[o.UserId] : o.UserId,
                o.Equity != null ? o.Equity.Symbol : "-",
                o.Side.ToString(),
                o.Quantity,
                o.Price,
                o.PlacedAtUtc))
            .ToList();

        Holdings = holdingRows
            .OrderBy(h => userEmails.ContainsKey(h.UserId) ? userEmails[h.UserId] : h.UserId)
            .ThenBy(h => h.Equity?.Symbol)
            .Select(h => new HoldingRow(
                userEmails.ContainsKey(h.UserId) ? userEmails[h.UserId] : h.UserId,
                h.Equity?.Symbol ?? "-",
                h.Quantity,
                h.Quantity * (h.Equity is null ? 0 : _market.GetCurrentPrice(h.Equity))))
            .ToList();
    }

    public string FormatMoney(decimal amount) => _market.FormatMoney(amount);

    public record UserRow(string Email, string Roles, int OrderCount, int HoldingCount, decimal PortfolioValue, DateTime? LastTradeAtUtc);
    public record OrderRow(string Email, string Symbol, string Side, int Quantity, decimal Price, DateTime PlacedAtUtc);
    public record HoldingRow(string Email, string Symbol, int Quantity, decimal MarketValue);
}
