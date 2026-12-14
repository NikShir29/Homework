using System;

class Program
{
    static double[] Diagonal(double[] xs, double[] ys) // диагональ треугольника
    {
        int n = xs.Length;
        double[] d = (double[])ys.Clone();
        for (int k = 0; k < n - 1; k++)
            for (int i = n - 1; i > k; i--) // ступень за ступенью
                d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
        return d; // d[k] = f[x0,...,xk]
    }

    static double Newton(double[] xs, double[] d, double x) // сборка P(x)
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w; // слагаемое с d[k]
            w *= (x - xs[k]); // произведение растёт
        }
        return p;
    }

    // Почему AddPoint не пересчитывает старые разности и что это даёт при росте таблицы точка за точкой:
    // В многочлене Ньютона k-й коэффициент d[k] = f[x0,...,xk] зависит только от первых k+1 узлов (x0..xk)
    // и не зависит от точек, которые добавляются позже. Новое слагаемое d[n] * (x - x0)...(x - x_{n-1})
    // равно нулю во всех старых узлах, поэтому старые коэффициенты остаются верными без изменений.
    // Когда таблица растёт точка за точкой, не нужно заново строить весь треугольник разностей за O(n^2) —
    // достаточно вычислить одну новую разность за O(n) и дописать её в конец диагонали.
    static double[] AddPoint(double[] xs, double[] d, double xNew, double yNew) // пришла новая точка
    {
        double p = 0, w = 1; // старый P(xNew) и произведение
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (xNew - xs[k]); // по всем старым узлам
        }
        double[] nd = new double[d.Length + 1];
        Array.Copy(d, nd, d.Length);
        nd[d.Length] = (yNew - p) / w; // новая разность — добавка
        return nd;
    }

    static string FormatArray(double[] arr)
    {
        string[] parts = new string[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            parts[i] = arr[i].ToString("F4");
        return string.Join("; ", parts);
    }

    static double Runge(double x)
    {
        return 1.0 / (1.0 + x * x);
    }

    static void Main()
    {
        // --- Часть 1. Задание 1: Первый прогон ---
        Console.WriteLine("=== Часть 1. Первый прогон ===");
        double[] xs1 = { 1, 3, 5 };
        double[] ys1 = { 2, 6, 4 };
        double[] d1 = Diagonal(xs1, ys1);
        Console.WriteLine("Диагональ разностей: " + FormatArray(d1));
        Console.WriteLine($"P(2) = {Newton(xs1, d1, 2).ToString("F4")}; " +
                          $"P(4) = {Newton(xs1, d1, 4).ToString("F4")}; " +
                          $"P(6) = {Newton(xs1, d1, 6).ToString("F4")}");

        // --- Часть 1. Задание 2: Проверка узлов ---
        Console.Write("Разности в узлах: ");
        for (int i = 0; i < xs1.Length; i++)
        {
            double diff = Newton(xs1, d1, xs1[i]) - ys1[i];
            Console.Write(diff.ToString("F4") + (i + 1 < xs1.Length ? "; " : "\n"));
        }

        // --- Часть 1. Задание 3: Наращивание точкой (6; 3) ---
        Console.WriteLine("\n=== Часть 1. Наращивание точкой (6; 3) ===");
        double[] d1Add = AddPoint(xs1, d1, 6, 3);
        double[] xs1Add = { 1, 3, 5, 6 };
        Console.WriteLine("Новая диагональ: " + FormatArray(d1Add));
        Console.WriteLine($"P4 в старых узлах (1, 3, 5): " +
                          $"{Newton(xs1Add, d1Add, 1).ToString("F4")}; " +
                          $"{Newton(xs1Add, d1Add, 3).ToString("F4")}; " +
                          $"{Newton(xs1Add, d1Add, 5).ToString("F4")}");
        Console.WriteLine($"P4(2) = {Newton(xs1Add, d1Add, 2).ToString("F4")}; " +
                          $"P4(4) = {Newton(xs1Add, d1Add, 4).ToString("F4")}; " +
                          $"P4(6) = {Newton(xs1Add, d1Add, 6).ToString("F4")}");

        // --- Часть 1. Задание 4: Второй прогон ---
        Console.WriteLine("\n=== Часть 1. Второй прогон ===");
        double[] xs2 = { 1, 2, 4 };
        double[] ys2 = { 3.5, 4.6, 6.7 };
        double[] d2 = Diagonal(xs2, ys2);
        Console.WriteLine("Диагональ: " + FormatArray(d2));
        Console.WriteLine("P(3) = " + Newton(xs2, d2, 3).ToString("F4"));

        // --- Часть 2. Эксперимент 1: Четвёртая точка (6; 9.8) ---
        Console.WriteLine("\n=== Часть 2. Эксперимент 1: Четвёртая точка (6; 9.8) ===");
        double[] d2Add = AddPoint(xs2, d2, 6, 9.8);
        double[] xs2Add = { 1, 2, 4, 6 };
        Console.WriteLine("Новая диагональ: " + FormatArray(d2Add));
        double[] testPoints = { 1.5, 3, 3.5, 5 };
        foreach (double x in testPoints)
        {
            double p3 = Newton(xs2, d2, x);
            double p4 = Newton(xs2Add, d2Add, x);
            Console.WriteLine($"x = {x}: {p3.ToString("F4")} -> {p4.ToString("F4")}");
        }
        Console.WriteLine("P4(6) = " + Newton(xs2Add, d2Add, 6).ToString("F4"));

        // --- Часть 2. Эксперимент 2: Порядок узлов ---
        Console.WriteLine("\n=== Часть 2. Эксперимент 2: Порядок узлов ===");
        double[] xsPerm = { 4, 1, 2 };
        double[] ysPerm = { 6.7, 3.5, 4.6 };
        double[] dPerm = Diagonal(xsPerm, ysPerm);
        Console.WriteLine("Диагональ: " + FormatArray(dPerm));
        Console.Write("Разности в узлах: ");
        for (int i = 0; i < xsPerm.Length; i++)
        {
            double diff = Newton(xsPerm, dPerm, xsPerm[i]) - ysPerm[i];
            Console.Write(diff.ToString("F4") + (i + 1 < xsPerm.Length ? "; " : "\n"));
        }
        Console.WriteLine("P(3) = " + Newton(xsPerm, dPerm, 3).ToString("F4"));

        // --- Часть 2. Эксперимент 3: Охота (феномен Рунге) ---
        Console.WriteLine("\n=== Часть 2. Эксперимент 3: Охота (1 / (1 + x^2) на [-5; 5]) ===");
        double[] xsAnchor = { -5, 0, 5 };
        double[] ysAnchor = { Runge(-5), Runge(0), Runge(5) };
        double[] dAnchor = Diagonal(xsAnchor, ysAnchor);
        Console.WriteLine($"Якорь (3 узла, x = 2.5): P = {Newton(xsAnchor, dAnchor, 2.5).ToString("F4")}, " +
                          $"f = {Runge(2.5).ToString("F4")}");

        int[] ns = { 5, 7, 9, 11, 13, 15, 17, 19, 21 };
        foreach (int n in ns)
        {
            double[] xs = new double[n];
            double[] ys = new double[n];
            for (int i = 0; i < n; i++)
            {
                xs[i] = -5.0 + i * (10.0 / (n - 1));
                ys[i] = Runge(xs[i]);
            }
            double[] d = Diagonal(xs, ys);

            double maxErr = -1.0;
            double maxX = 0.0;
            for (int step = 0; step <= 200; step++)
            {
                double x = -5.0 + step * 0.05;
                double err = Math.Abs(Newton(xs, d, x) - Runge(x));
                if (err > maxErr)
                {
                    maxErr = err;
                    maxX = x;
                }
            }
            Console.WriteLine($"n = {n,2}: max |P(x) - f(x)| = {maxErr.ToString("F4")} в точке x = {maxX.ToString("F2")}");
        }
    }
}