using System;

class Program
{
    // Жадный алгоритм размена: на каждом шаге берёт самую крупную монету, которая не превышает остаток.
    // Работает быстро, но не смотрит вперёд — поэтому может дать больше монет, чем оптимум.
    static int GreedyCoins(int[] coins, int sum)
    {
        int[] sorted = (int[])coins.Clone();
        Array.Sort(sorted);
        Array.Reverse(sorted);

        int count = 0;
        foreach (int coin in sorted)
        {
            while (sum >= coin)
            {
                sum -= coin;
                count++;
            }
        }
        return sum == 0 ? count : -1;
    }

    // Точное решение рекурсивным перебором по остатку:
    // из остатка вычитается каждая подходящая монета, выбирается ветка с минимальным числом монет.
    static int ExactCoins(int[] coins, int sum)
    {
        if (sum == 0) return 0;
        int best = int.MaxValue;
        foreach (int coin in coins)
        {
            if (coin <= sum)
            {
                int sub = ExactCoins(coins, sum - coin);
                if (sub != int.MaxValue && sub + 1 < best)
                    best = sub + 1;
            }
        }
        return best;
    }

    static void Check(string label, int[] coins, int sum)
    {
        int g = GreedyCoins(coins, sum);
        int e = ExactCoins(coins, sum);
        string verdict = g > e ? $"ПРОМАХ (+{g - e} лишн. монеты)" : "совпал с оптимумом";
        Console.WriteLine($"{label}: монеты [{string.Join(", ", coins)}], сумма {sum} -> жадный: {g}, точный: {e} ({verdict})");
    }

    static void Main()
    {
        // Пример из теории
        Check("Теория", new[] { 1, 3, 4 }, 6);

        // Собственный набор монет, где жадный тоже промахивается (7+1+1+1 = 4 против 5+5 = 2)
        Check("Свой набор", new[] { 1, 5, 7 }, 10);
    }
}