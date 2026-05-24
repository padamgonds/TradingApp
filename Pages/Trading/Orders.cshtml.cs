using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Models;
using Trading_App.Services;

namespace Trading_App.Pages.Trading;

public class OrdersModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly DemoMarketService _market;

    public OrdersModel(ApplicationDbContext db, DemoMarketService market)
    {
        _db = db;
        _market = market;
    }

    public IList<TradeOrder> Orders { get; set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        Orders = await _db.TradeOrders
            .Include(o => o.Equity)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.PlacedAtUtc)
            .ToListAsync();
    }

    public string FormatMoney(decimal amount) => _market.FormatMoney(amount);
}
