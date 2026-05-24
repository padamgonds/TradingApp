using System.ComponentModel.DataAnnotations;

namespace Trading_App.Models;

public class TradeOrder
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int EquityId { get; set; }
    public Equity? Equity { get; set; }

    public OrderSide Side { get; set; }

    [Range(1, 1_000_000)]
    public int Quantity { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    public DateTime PlacedAtUtc { get; set; } = DateTime.UtcNow;
}
