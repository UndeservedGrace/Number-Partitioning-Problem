using System;
using System.Collections.Generic;
using System.Diagnostics;
using NumberPartitioningProblem;

// Test data generated with seeded random integers and verified against an exact solver
// (data and code provided by Claude and modified by me).
class Program
{
    static void Main()
    {
        var datasets = new Dictionary<string, int[]>
        {
            ["Small (n=12)"]  = new[] { 97, 29, 43, 96, 91, 22, 51, 83, 31, 13, 62, 62 },
            ["Medium (n=22)"] = new[] { 2301, 9425, 1133, 4279, 2031, 8217, 7464, 7837, 6319, 3539, 1637,
                8093, 564, 6486, 7190, 134, 7397, 4463, 3848, 9785, 1774, 5300 },
            ["Large (n=28)"]  = new[] { 18611, 75606, 9271, 34432, 16455, 65937, 59915, 62898, 86405, 50756,
                28519, 13302, 64944, 4715, 52093, 57723, 80618, 1276, 92204, 59377,
                35908, 95573, 30984, 78483, 14399, 42606, 5009, 3925 }
        };

        var algorithms = new (string Name, IPartitionable Algo, bool IsExponential)[]
        {
            ("Optimal", new BruteForce(),                 true),
            ("LPT",     new LongestProcessingTimeFirst(), false),
            ("KK",      new KarmarkarKarp(),              false)
        };

        Console.WriteLine($"{"Dataset",-15}{"Algorithm",-10}{"Diff",10}{"Avg (µs)",16}{"Avg (ms)",14}{"Runs",10}");

        foreach (var (dsName, data) in datasets)
        {
            foreach (var (algName, algo, isExponential) in algorithms)
            {
                // Scale runs to the cost of the algorithm
                int iterations, warmup, warmupMs;
                if (!isExponential)       { iterations = 100_000; warmup = 1_000; warmupMs = 300; }
                else if (data.Length <= 12) { iterations = 1_000;  warmup = 100;   warmupMs = 0; }
                else if (data.Length <= 22) { iterations = 10;     warmup = 1;     warmupMs = 0; }
                else                        { iterations = 1;      warmup = 0;     warmupMs = 0; }

                // Result for display (clone in case an algorithm mutates its input)
                long diff = algo.Partition((int[])data.Clone());

                // LPT clones internally and KK only reads the array, so no clone in the timed loop.
                // If BruteForce mutates its input, use (int[])data.Clone() here instead.
                double avgMs = TimeMs(() => algo.Partition(data), iterations, warmup, warmupMs);

                Console.WriteLine($"{dsName,-15}{algName,-10}{diff,10}{avgMs * 1000,16:F2}{avgMs,14:F4}{iterations,10}");
            }
        }
    }

    static double TimeMs(Func<long> action, int iterations, int warmup, int warmupMs)
    {
        // Warm-up (untimed): a fixed number of calls, then keep going until warmupMs has elapsed
        // so the JIT's background tier-up finishes before we measure.
        var warm = Stopwatch.StartNew();
        for (int i = 0; i < warmup; i++) action();
        while (warm.ElapsedMilliseconds < warmupMs) action();

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++) action();
        sw.Stop();

        return sw.Elapsed.TotalMilliseconds / iterations;
    }
}