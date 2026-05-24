using Microsoft.EntityFrameworkCore;
using Trading_App.Data;
using Trading_App.Models;

namespace Trading_App.Services;

public class TradingService
{
    private readonly ApplicationDbContext _db;
    private readonly DemoMarketService _market;

    public TradingService(ApplicationDbContext db, DemoMarketService market)
    {
        _db = db;
        _market = market;
    }

    public async Task<TradeOrder> PlaceOrderAsync(string userId, int equityId, OrderSide side, int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        var equity = await _db.Equities.SingleOrDefaultAsync(e => e.Id == equityId);
        if (equity is null)
        {
            throw new InvalidOperationException("Selected equity was not found.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var holding = await _db.PortfolioHoldings
            .SingleOrDefaultAsync(h => h.UserId == userId && h.EquityId == equityId);

        if (side == OrderSide.Buy)
        {
            if (holding is null)
            {
                holding = new PortfolioHolding
                {
                    UserId = userId,
                    EquityId = equityId,
                    Quantity = quantity,
                AverageCost = _market.GetCurrentPrice(equity)
                };
                _db.PortfolioHoldings.Add(holding);
            }
            else
            {
                var currentCost = holding.AverageCost * holding.Quantity;
                var newCost = _market.GetCurrentPrice(equity) * quantity;
                holding.Quantity += quantity;
                holding.AverageCost = (currentCost + newCost) / holding.Quantity;
            }
        }
        else
        {
            if (holding is null || holding.Quantity < quantity)
            {
                throw new InvalidOperationException("Not enough shares are available to sell.");
            }

            holding.Quantity -= quantity;
            if (holding.Quantity == 0)
            {
                _db.PortfolioHoldings.Remove(holding);
            }
        }

        var order = new TradeOrder
        {
            UserId = userId,
            EquityId = equityId,
            Side = side,
            Quantity = quantity,
            Price = _market.GetCurrentPrice(equity),
            PlacedAtUtc = DateTime.UtcNow
        };

        _db.TradeOrders.Add(order);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return order;
    }
}
