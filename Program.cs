using System;
using System.Threading.Tasks;

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Start");

        var service = new ExchangeService();

        var whenAllRunner = new WhenAllRunner(service);
        await whenAllRunner.RunAsync();

        Console.WriteLine();

        var whenAnyRunner = new WhenAnyRunner(service);
        await whenAnyRunner.RunAsync();

        Console.WriteLine("Готово. Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
