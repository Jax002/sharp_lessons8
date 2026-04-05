using System;
using System.Threading;
using System.Threading.Tasks;

public class ExchangeService
{
    private static readonly Random _random = new Random();

    public async Task<(string Exchange, decimal Price)> GetBinancePriceAsync(CancellationToken ct)
    {
        int delay = _random.Next(500, 4001);
        await Task.Delay(delay, ct);
        decimal price = Math.Round((decimal)(_random.NextDouble() * 5000 + 60000), 2);
        return ("Binance", price);
    }

    public async Task<(string Exchange, decimal Price)> GetCoinbasePriceAsync(CancellationToken ct)
    {
        int delay = _random.Next(500, 4001);
        await Task.Delay(delay, ct);
        decimal price = Math.Round((decimal)(_random.NextDouble() * 5000 + 60000), 2);
        return ("Coinbase", price);
    }

    public async Task<(string Exchange, decimal Price)> GetKrakenPriceAsync(CancellationToken ct)
    {
        int delay = _random.Next(500, 4001);
        await Task.Delay(delay, ct);
        decimal price = Math.Round((decimal)(_random.NextDouble() * 5000 + 60000), 2);
        return ("Kraken", price);
    }
}