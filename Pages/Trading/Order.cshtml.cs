using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Models;
using Trading_App.Services;

namespace Trading_App.Pages.Trading;

public class OrderModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly TradingService _tradingService;
    private readonly DemoMarketService _market;

    public OrderModel(ApplicationDbContext db, TradingService tradingService, DemoMarketService market)
    {
        _db = db;
        _tradingService = tradingService;
        _market = market;
    }

    [BindProperty]
    public OrderInput Input { get; set; } = new();

    public SelectList EquityOptions { get; set; } = new(Array.Empty<object>());
    public string? StatusMessage { get; set; }
    public Equity? SelectedEquity { get; set; }
    public IReadOnlyList<StockChartPoint> ChartSeries { get; set; } = [];
    public string ChartPolyline { get; set; } = string.Empty;
    public decimal ChartMin { get; set; }
    public decimal ChartMax { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal PriceChange { get; set; }
    public decimal PriceChangePercent { get; set; }

    public async Task OnGetAsync(int? equityId)
    {
        Input.EquityId = equityId ?? 0;
        await LoadEquitiesAsync();
        await LoadSelectedChartAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadEquitiesAsync();
        await LoadSelectedChartAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        try
        {
            var order = await _tradingService.PlaceOrderAsync(userId, Input.EquityId, Input.Side, Input.Quantity);
            StatusMessage = $"{order.Side} order filled for {order.Quantity} shares at {_market.FormatMoney(order.Price)}.";
            ModelState.Clear();
            await LoadEquitiesAsync();
            await LoadSelectedChartAsync();
            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }

    private async Task LoadEquitiesAsync()
    {
        var equities = await _db.Equities
            .OrderBy(e => e.Symbol)
            .Select(e => new
            {
                e.Id,
                Display = e.Symbol + " - " + e.Name
            })
            .ToListAsync();

        EquityOptions = new SelectList(equities, "Id", "Display", Input.EquityId == 0 ? equities.FirstOrDefault()?.Id : Input.EquityId);
        if (Input.EquityId == 0 && equities.Count > 0)
        {
            Input.EquityId = equities[0].Id;
        }
    }

    private async Task LoadSelectedChartAsync()
    {
        SelectedEquity = await _db.Equities.SingleOrDefaultAsync(e => e.Id == Input.EquityId);
        if (SelectedEquity is null)
        {
            return;
        }

        ChartSeries = _market.GetPriceSeries(SelectedEquity);
        ChartPolyline = _market.BuildSvgPolyline(ChartSeries);
        ChartMin = ChartSeries.Min(p => p.Price);
        ChartMax = ChartSeries.Max(p => p.Price);
        CurrentPrice = ChartSeries.Last().Price;
        PriceChange = ChartSeries.Last().Price - ChartSeries.First().Price;
        PriceChangePercent = ChartSeries.First().Price == 0 ? 0 : PriceChange / ChartSeries.First().Price * 100;
    }

    public string FormatMoney(decimal amount) => _market.FormatMoney(amount);
    public string FormatPercent(decimal percent) => _market.FormatPercent(percent);

    public class OrderInput
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select an equity.")]
        public int EquityId { get; set; }

        public OrderSide Side { get; set; } = OrderSide.Buy;

        [Range(1, 1_000_000)]
        public int Quantity { get; set; } = 1;
    }
}
