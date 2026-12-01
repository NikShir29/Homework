using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ==========================================
        // ЗАДАНИЕ 1. Прогон рабочей системы
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 1: Рабочая система (Зейдель) ===");
        double[,] A1 = { { 10, 1, 2 }, { 2, 10, 1 }, { 1, 2, 10 } };
        double[] b1 = { 18, 25, 35 };
        var res1 = Seidel(A1, b1, 1e-6);
        Console.WriteLine($"Шагов: {res1.steps}\n");

        // ==========================================
        // ЗАДАНИЕ 2. Сравнение методов на 3 системах
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 2: Сравнение методов ===");
        
        double[,] A2 = { { 3, 1, 1 }, { 1, 3, 1 }, { 1, 1, 3 } };
        double[] b2 = { 8, 10, 12 };

        double[,] A3 = { { 3, 1 }, { 1, 4 } };
        double[] b3 = { 5, 9 };

        Console.WriteLine("Система 1 (эталонная):");
        Console.WriteLine($"  Якоби: {Jacobi(A1, b1, 1e-6).steps} шагов");
        Console.WriteLine($"  Зейдель: {Seidel(A1, b1, 1e-6).steps} шагов");

        Console.WriteLine("Система 2 (диагональ 3):");
        Console.WriteLine($"  Якоби: {Jacobi(A2, b2, 1e-6).steps} шагов");
        Console.WriteLine($"  Зейдель: {Seidel(A2, b2, 1e-6).steps} шагов");

        Console.WriteLine("Система 3 (2x2, диагональ 3 и 4):");
        Console.WriteLine($"  Якоби: {Jacobi(A3, b3, 1e-6).steps} шагов");
        Console.WriteLine($"  Зейдель: {Seidel(A3, b3, 1e-6).steps} шагов\n");

        // ==========================================
        // ЗАДАНИЕ 3. Ловушка (переставленная система)
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 3: Ловушка (разлёт) ===");
        double[,] A4 = { { 2, 10, 1 }, { 10, 1, 2 }, { 1, 2, 10 } };
        double[] b4 = { 25, 18, 35 };
        var res3 = Seidel(A4, b4, 1e-6, 10); // Лимит 10
        Console.WriteLine($"Шагов: {res3.steps} (разлёт)\n");

        // ==========================================
        // ЗАДАНИЕ 4. Цена точности
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 4: Цена точности (Зейдель) ===");
        foreach (double eps in new double[] { 1e-2, 1e-4, 1e-6 })
        {
            var r = Seidel(A1, b1, eps, 100, false);
            Console.WriteLine($"eps = {eps:E0} -> итераций: {r.steps}");
        }
    }

    static (double[] x, int steps) Jacobi(double[,] A, double[] b, double eps, int maxSteps = 100)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double[] next = new double[n];
            double d = 0;
            for (int i = 0; i < n; i++)
            {
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j];
                next[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(next[i] - x[i]));
            }
            x = next;
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }

    static (double[] x, int steps) Seidel(double[,] A, double[] b, double eps, int maxSteps = 100, bool print = true)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double d = 0;
            for (int i = 0; i < n; i++)
            {
                double old = x[i];
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j]; // Читаем свежие значения
                x[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(x[i] - old));
            }
            if (print) Console.WriteLine($"{k,2} {x[0],10:F5} {x[1],10:F5} {x[2],10:F5} d = {d:E1}");
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }
}