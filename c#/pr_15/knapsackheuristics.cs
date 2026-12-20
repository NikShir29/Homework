using System;
using System.Diagnostics;

class Program
{
    static int n;
    static int capacity;
    static int[] weights;
    static int[] prices;

    // Точное решение полным рекурсивным перебором:
    // для каждого предмета рассматриваются две ветки — «пропустить» и «взять» (если помещается).
    // В худшем случае дерево решений имеет 2^n ветвей, поэтому +4 предмета дают теоретический рост в 2^4 = 16 раз.
    static int BestBrute(int i, int free)
    {
        if (i == n) return 0;
        int skip = BestBrute(i + 1, free);
        int take = 0;
        if (weights[i] <= free)
            take = prices[i] + BestBrute(i + 1, free - weights[i]);
        return take > skip ? take : skip;
    }

    // Жадный алгоритм с выбором одного из трёх критериев:
    // mode = 0: цена за килограмм (убывание) — выбирает самые эффективные по занимаемому месту предметы.
    // mode = 1: максимальная цена (убывание) — часто забивает рюкзак громоздкими дорогими предметами.
    // mode = 2: минимальный вес (возрастание) — набирает много лёгких, но нередко дешёвых предметов, теряя в общей ценности.
    static int Greedy(int mode)
    {
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;

        for (int a = 0; a < n - 1; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                bool swap = false;
                if (mode == 0)
                {
                    double keyB = (double)prices[order[b]] / weights[order[b]];
                    double keyA = (double)prices[order[a]] / weights[order[a]];
                    swap = keyB > keyA;
                }
                else if (mode == 1)
                {
                    swap = prices[order[b]] > prices[order[a]];
                }
                else // mode == 2: минимальный вес (по возрастанию)
                {
                    swap = weights[order[b]] < weights[order[a]];
                }

                if (swap)
                {
                    int t = order[a];
                    order[a] = order[b];
                    order[b] = t;
                }
            }
        }

        int total = 0;
        int free = capacity;
        for (int i = 0; i < n && free > 0; i++)
        {
            if (weights[order[i]] <= free)
            {
                total += prices[order[i]];
                free -= weights[order[i]];
            }
        }
        return total;
    }

    static double RunSeries(int nVal, int capVal, int[] seeds)
    {
        n = nVal;
        capacity = capVal;
        weights = new int[n];
        prices = new int[n];

        Console.WriteLine($"\n=== Серия: n = {n}, capacity = {capacity} ===");
        Console.WriteLine("зерно; перебор; жадный кг; %; жадный цена; %; мин. вес; %; время перебора, мс; время жадного, мкс");

        double sumR = 0, sumP = 0, sumW = 0, sumBruteMs = 0;
        double minR = 1000, maxR = -1;
        double minP = 1000, maxP = -1;
        double minW = 1000, maxW = -1;

        foreach (int seed in seeds)
        {
            Random rnd = new Random(seed);
            for (int i = 0; i < n; i++)
            {
                weights[i] = rnd.Next(5, 30);
                prices[i] = rnd.Next(50, 500);
            }

            var sw = Stopwatch.StartNew();
            int best = BestBrute(0, capacity);
            sw.Stop();
            double bruteMs = sw.Elapsed.TotalMilliseconds;

            var swG = Stopwatch.StartNew();
            int byRatio = Greedy(0);
            swG.Stop();
            double greedyUs = swG.Elapsed.TotalMilliseconds * 1000.0;

            int byPrice = Greedy(1);
            int byWeight = Greedy(2);

            double pR = 100.0 * byRatio / best;
            double pP = 100.0 * byPrice / best;
            double pW = 100.0 * byWeight / best;

            sumR += pR; sumP += pP; sumW += pW; sumBruteMs += bruteMs;
            if (pR < minR) minR = pR; if (pR > maxR) maxR = pR;
            if (pP < minP) minP = pP; if (pP > maxP) maxP = pP;
            if (pW < minW) minW = pW; if (pW > maxW) maxW = pW;

            Console.WriteLine($"{seed}; {best}; {byRatio}; {Math.Round(pR, 1)}%; {byPrice}; {Math.Round(pP, 1)}%; {byWeight}; {Math.Round(pW, 1)}%; {bruteMs:F3}; {greedyUs:F2}");
        }

        int k = seeds.Length;
        Console.WriteLine($"Итог (среднее [мин–макс]): " +
            $"цена/кг = {sumR / k:F1}% [{minR:F1}–{maxR:F1}%], " +
            $"макс. цена = {sumP / k:F1}% [{minP:F1}–{maxP:F1}%], " +
            $"мин. вес = {sumW / k:F1}% [{minW:F1}–{maxW:F1}%], " +
            $"среднее время перебора = {sumBruteMs / k:F3} мс");

        return sumBruteMs / k;
    }

    static void Main()
    {
        int[] seeds = { 11, 22, 33, 44, 55 };

        // Задания 1, 2, 3, 4, 5, 8
        double t18 = RunSeries(18, 100, seeds);
        double t22 = RunSeries(22, 100, seeds);
        double t26 = RunSeries(26, 100, seeds);

        Console.WriteLine($"\nРост времени перебора (+4 предмета): 18->22 в {t22 / t18:F2}x, 22->26 в {t26 / t22:F2}x (теоретический потолок без отсечения по весу: 2^4 = 16x)");

        // Задание 6: тесный рюкзак (capacity = 60, n = 22)
        RunSeries(22, 60, seeds);
    }
}