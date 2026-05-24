using Trading_App.Models;

namespace Trading_App.Services;

public class DemoMarketService
{
    public IReadOnlyList<StockChartPoint> GetPriceSeries(Equity equity)
    {
        var seed = equity.Symbol.Sum(c => c);
        var labels = new[] { "09:30", "10:15", "11:00", "11:45", "12:30", "13:15", "14:00", "14:45" };
        var series = new List<StockChartPoint>();

        for (var index = 0; index < labels.Length; index++)
        {
            var wave = (decimal)Math.Sin((seed + index * 37) / 18.0);
            var percent = (((seed + index * 17) % 401) + 100) / 100m;
            var direction = index % 2 == 0 ? 1 : -1;
            var percentMove = direction * percent + decimal.Round(wave * 0.35m, 2);
            var price = Math.Max(1, equity.LastPrice * (1 + percentMove / 100));
            series.Add(new StockChartPoint(labels[index], decimal.Round(price, 2)));
        }

        return series;
    }

    public decimal GetCurrentPrice(Equity equity)
    {
        return GetPriceSeries(equity).Last().Price;
    }

    public string BuildSvgPolyline(IReadOnlyList<StockChartPoint> series, int width = 520, int height = 180)
    {
        if (series.Count == 0)
        {
            return string.Empty;
        }

        var min = series.Min(p => p.Price);
        var max = series.Max(p => p.Price);
        var range = Math.Max(1, max - min);
        var points = new List<string>();

        for (var index = 0; index < series.Count; index++)
        {
            var x = series.Count == 1 ? width / 2m : index * (width / (decimal)(series.Count - 1));
            var y = height - ((series[index].Price - min) / range * (height - 20)) - 10;
            points.Add($"{decimal.Round(x, 1)},{decimal.Round(y, 1)}");
        }

        return string.Join(" ", points);
    }

    public string FormatMoney(decimal amount)
    {
        return $"Rs. {amount:N2}";
    }

    public string FormatPercent(decimal percent)
    {
        return $"{percent:N2}%";
    }
}
