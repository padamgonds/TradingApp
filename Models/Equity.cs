using System.ComponentModel.DataAnnotations;

namespace Trading_App.Models;

public class Equity
{
    public int Id { get; set; }

    [Required]
    [StringLength(12)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal LastPrice { get; set; }
}
