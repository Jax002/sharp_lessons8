using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class WhenAnyRunner
{
    private readonly ExchangeService _service;

    public WhenAnyRunner(ExchangeService service)
    {
        _service = service;
    }

    public async Task RunAsync()
    {
        var cts = new CancellationTokenSource();

        Console.WriteLine("\n Task.WhenAny — Швидка угода");
        Console.WriteLine("Очікуємо першу відповідь від бірж...\n");

        var priceTasks = new List<Task<(string Exchange, decimal Price)>>
        {
            _service.GetBinancePriceAsync(cts.Token),
            _service.GetCoinbasePriceAsync(cts.Token),
            _service.GetKrakenPriceAsync(cts.Token)
        };

        Task timeoutTask = Task.Delay(2500, cts.Token);

        Task winner = await Task.WhenAny(
            Task.WhenAny(priceTasks),
            timeoutTask
        );

        if (winner == timeoutTask)
        {
            Console.WriteLine("Мережевий таймаут: біржі не відповідають");
            cts.Cancel();
            cts.Dispose();
            return;
        }

        var firstCompleted = await (Task<Task<(string Exchange, decimal Price)>>)winner;
        var result = await firstCompleted;

        Console.WriteLine("");
        Console.WriteLine($"  Переможець    : {result.Exchange}");
        Console.WriteLine($"  Ціна BTC      : ${result.Price:N2}");
        Console.WriteLine("");

        cts.Cancel();
        cts.Dispose();
    }
}