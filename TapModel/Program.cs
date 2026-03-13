using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Нажмите ENTER чтобы остановить выполнение");

        List<string> ssilkaa = new()
            {
                "https://example.com",
                "https://www.microsoft.com"
            };

        CancellationTokenSource cancellationTokenSource = new();

        Progress<int> progress = new(x =>
        {
            Console.WriteLine($"Прогресс: {x}% | Поток: {Environment.CurrentManagedThreadId}");
        });

        List<Task<int>> potoki = new();

        foreach (var ssilka in ssilkaa)
        {
            potoki.Add(Zagryzka(ssilka, cancellationTokenSource.Token, progress));
        }

        Task cancelTask = Task.Run(() =>
        {
            Console.ReadLine();
            cancellationTokenSource.Cancel();
        });

        try
        {
            int[] results = await Task.WhenAll(potoki);

            int total = 0;
            foreach (var count in results)
                total += count;

            Console.WriteLine($"Общее количество символов: {total}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операция была отменена пользователем");
        }

        Console.WriteLine("Работа завершена");
    }

    static async Task<int> Zagryzka(string ssilka, CancellationToken cancellationToken,IProgress<int> progress)
    {
        Console.WriteLine($"Начало загрузки {ssilka} | Поток: {Environment.CurrentManagedThreadId}");

        using HttpClient client = new();

        cancellationToken.ThrowIfCancellationRequested();

        string data = await client.GetStringAsync(ssilka);

        int length = data.Length;

        for (int i = 1; i <= 10; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(300);

            progress.Report(i * 10);
        }

        Console.WriteLine($"Загрузка завершена {ssilka} | Символов: {length} | Поток: {Environment.CurrentManagedThreadId}");

        return length;
    }
}
