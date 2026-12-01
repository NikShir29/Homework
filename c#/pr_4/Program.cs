using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ==========================================
        // ЗАДАНИЕ 1. Рабочая система (18/25/35)
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 1: Рабочая система ===");
        double[,] A1 = { { 10, 1, 2 }, { 2, 10, 1 }, { 1, 2, 10 } };
        double[] b1 = { 18, 25, 35 };
        var res1 = Jacobi(A1, b1, 1e-6);
        Console.WriteLine($"Шагов: {res1.steps}\n");

        // ==========================================
        // ЗАДАНИЕ 2. Цена точности
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 2: Цена точности ===");
        foreach (double eps in new double[] { 1e-2, 1e-4, 1e-6 })
        {
            var res2 = Jacobi(A1, b1, eps);
            Console.WriteLine($"eps = {eps:E0} -> итераций: {res2.steps}");
        }
        Console.WriteLine();

        // ==========================================
        // ЗАДАНИЕ 3. Разлёт (переставленная система)
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 3: Разлёт (переставленная система) ===");
        double[,] A3 = { { 1, 3 }, { 5, 1 } };
        double[] b3 = { 14, 14 };
        var res3 = Jacobi(A3, b3, 1e-6, 10);
        Console.WriteLine($"Шагов: {res3.steps} (разлёт)\n");

        // ==========================================
        // ЗАДАНИЕ 4. Своя система 3x3
        // ==========================================
        Console.WriteLine("=== ЗАДАНИЕ 4: Своя система 3x3 ===");
        // Задуманное решение: (1, 2, 3)
        // Уравнения: 5x + y + z = 10;  x + 6y + 2z = 19;  2x + y + 7z = 25
        double[,] A4 = { { 5, 1, 1 }, { 1, 6, 2 }, { 2, 1, 7 } };
        double[] b4 = { 10, 19, 25 };
        var res4 = Jacobi(A4, b4, 1e-6);
        Console.WriteLine($"Шагов: {res4.steps}");
        Console.WriteLine($"Решение: x={res4.x[0]:F4}, y={res4.x[1]:F4}, z={res4.x[2]:F4}");
    }

    static double[] JacobiStep(double[,] A, double[] b, double[] x)
    {
        int n = b.Length;
        double[] next = new double[n];
        for (int i = 0; i < n; i++)
        {
            double s = 0;
            for (int j = 0; j < n; j++)
                if (j != i) s += A[i, j] * x[j]; // Читаем строго старые значения
            next[i] = (b[i] - s) / A[i, i];
        }
        return next;
    }

    static (double[] x, int steps) Jacobi(double[,] A, double[] b, double eps, int maxSteps = 100)
    {
        double[] x = new double[b.Length]; // старт (0; 0; 0)
        for (int k = 1; k <= maxSteps; k++)
        {
            double[] next = JacobiStep(A, b, x);
            double d = 0;
            for (int i = 0; i < x.Length; i++)
                d = Math.Max(d, Math.Abs(next[i] - x[i]));
            
            x = next;
            
            // Вывод для первой системы (для сверки с таблицей)
            if (A.GetLength(0) == 3 && Math.Abs(A[0,0] - 10) < 0.1)
                Console.WriteLine($"{k,2} {x[0],10:F5} {x[1],10:F5} {x[2],10:F5} d = {d:E1}");
            
            if (d < eps) return (x, k);
        }
        return (x, -1); // Сигнал разлёта
    }
}