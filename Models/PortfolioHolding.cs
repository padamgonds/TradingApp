using System.ComponentModel.DataAnnotations;

namespace Trading_App.Models;

public class PortfolioHolding
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int EquityId { get; set; }
    public Equity? Equity { get; set; }

    [Range(0, 1_000_000)]
    public int Quantity { get; set; }

    [Range(0, 1_000_000)]
    public decimal AverageCost { get; set; }
}
