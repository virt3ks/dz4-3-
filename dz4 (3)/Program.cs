using System;
using System.Threading;

class Program
{
    static volatile bool stopPrimes = false;
    static volatile bool stopFib = false;

    static volatile bool pausePrimes = false;
    static volatile bool pauseFib = false;

    static Thread primesThread;
    static Thread fibThread;

    static ManualResetEventSlim primesPauseEvent = new ManualResetEventSlim(true);
    static ManualResetEventSlim fibPauseEvent = new ManualResetEventSlim(true);

    static void Main()
    {
        primesThread = new Thread(() => GeneratePrimes(2, int.MaxValue));
        fibThread = new Thread(GenerateFibonacci);

        primesThread.IsBackground = true;
        fibThread.IsBackground = true;

        primesThread.Start();
        fibThread.Start();

        Console.WriteLine("Потоки запущені.");
        Console.WriteLine("Команди:");
        Console.WriteLine("stop primes | stop fib | pause primes | resume primes | pause fib | resume fib | exit");

        while (true)
        {
            string command = Console.ReadLine()?.ToLower();

            switch (command)
            {
                case "stop primes":
                    stopPrimes = true;
                    primesPauseEvent.Set(); 
                    Console.WriteLine("Потік простих чисел зупинено.");
                    break;

                case "stop fib":
                    stopFib = true;
                    fibPauseEvent.Set();
                    Console.WriteLine("Потік Фібоначчі зупинено.");
                    break;

                case "pause primes":
                    pausePrimes = true;
                    primesPauseEvent.Reset();
                    Console.WriteLine("Потік простих чисел призупинено.");
                    break;

                case "resume primes":
                    pausePrimes = false;
                    primesPauseEvent.Set();
                    Console.WriteLine("Потік простих чисел відновлено.");
                    break;

                case "pause fib":
                    pauseFib = true;
                    fibPauseEvent.Reset();
                    Console.WriteLine("Потік Фібоначчі призупинено.");
                    break;

                case "resume fib":
                    pauseFib = false;
                    fibPauseEvent.Set();
                    Console.WriteLine("Потік Фібоначчі відновлено.");
                    break;

                case "exit":
                    stopPrimes = true;
                    stopFib = true;
                    primesPauseEvent.Set();
                    fibPauseEvent.Set();
                    goto End;

                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }

    End:
        primesThread.Join();
        fibThread.Join();

        Console.WriteLine("Програма завершена.");
    }

    static void GeneratePrimes(int lower, int upper)
    {
        for (int num = lower; num <= upper && !stopPrimes; num++)
        {
            primesPauseEvent.Wait();

            if (stopPrimes)
                break;

            if (IsPrime(num))
            {
                Console.WriteLine($"Просте число: {num}");
                Thread.Sleep(200);
            }
        }
        Console.WriteLine("Потік простих чисел завершив роботу.");
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        int limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
            if (n % i == 0) return false;

        return true;
    }

    static void GenerateFibonacci()
    {
        long a = 0, b = 1;

        while (!stopFib)
        {
            fibPauseEvent.Wait();

            if (stopFib)
                break;

            Console.WriteLine($"Фібоначчі: {a}");
            long next = a + b;
            a = b;
            b = next;

            Thread.Sleep(300);
        }

        Console.WriteLine("Потік Фібоначчі завершив роботу.");
    }
}
