using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

public class WhenAllRunner
{
    private readonly ExchangeService _service;

    public WhenAllRunner(ExchangeService service)
    {
        _service = service;
    }

    public async Task RunAsync()
    {
        var cts = new CancellationTokenSource();

        Task keyListenerTask = Task.Run(() =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.S)
                    {
                        cts.Cancel();
                        break;
                    }
                }
                Thread.Sleep(50);
            }
        });

        Console.WriteLine("Task.WhenAll Запит до всіх трьох бірж");
        Console.WriteLine("Пошук триває... Натисніть 'S' для скасування");

        var sw = Stopwatch.StartNew();

        try
        {
            var tasks = new List<Task<(string Exchange, decimal Price)>>
            {
                _service.GetBinancePriceAsync(cts.Token),
                _service.GetCoinbasePriceAsync(cts.Token),
                _service.GetKrakenPriceAsync(cts.Token)
            };

            var results = await Task.WhenAll(tasks);
            sw.Stop();

            foreach (var r in results)
                Console.WriteLine($"  {r.Exchange,-10}: ${r.Price:N2}");

            decimal avg = 0;
            foreach (var r in results) avg += r.Price;
            avg /= results.Length;

            Console.WriteLine($"\n  Середня ціна : ${avg:N2}");
            Console.WriteLine($"  Час виконання: {sw.ElapsedMilliseconds} мс");
        }
        catch (OperationCanceledException)
        {
            sw.Stop();
            Console.WriteLine("\nОперацію скасовано користувачем");
        }
        finally
        {
            if (!cts.IsCancellationRequested)
                cts.Cancel();

            await keyListenerTask;

            cts.Dispose();
        }
    }
}