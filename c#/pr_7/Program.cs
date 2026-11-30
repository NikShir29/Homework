using System;

class Program
{
    static void Main()
    {
        // Устанавливаем кодировку для корректного вывода кириллицы
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ==========================================
        // ЧАСТЬ 1
        // ==========================================
        double[] xs1 = { 1, 2, 4 };
        double[] ys1 = { 3.5, 4.6, 6.7 };

        Console.WriteLine("=== ЧАСТЬ 1, ЗАДАНИЕ 1 ===");
        double[] basis = Basis(xs1, 3);
        for (int i = 0; i < basis.Length; i++)
            Console.WriteLine($"l_{i}(3) = {basis[i]:F6}");
        Console.WriteLine($"Сумма базисов = {basis[0] + basis[1] + basis[2]:F6}");
        Console.WriteLine($"P(3) = {Lagrange(xs1, ys1, 3):F6}");

        Console.WriteLine("\n=== ЧАСТЬ 1, ЗАДАНИЕ 2 ===");
        for (int i = 0; i < xs1.Length; i++)
            Console.WriteLine($"P({xs1[i]}) - y_{i} = {Lagrange(xs1, ys1, xs1[i]) - ys1[i]:E2}");

        Console.WriteLine("\n=== ЧАСТЬ 1, ЗАДАНИЕ 3 ===");
        double[] xs2 = { 2, 3, 5 };
        double[] ys2 = { 4, 9, 25 };
        foreach (double x in new double[] { 2.5, 3.8, 4.4 })
        {
            double p = Lagrange(xs2, ys2, x);
            Console.WriteLine($"P({x}) = {p:F6}, x^2 = {x * x:F6}, разница = {Math.Abs(p - x * x):E2}");
        }

        // ==========================================
        // ЧАСТЬ 2
        // ==========================================
        Console.WriteLine("\n=== ЧАСТЬ 2, ЗАДАНИЕ 1 ===");
        double[] xs3 = { 1, 2, 4, 6 };
        double[] ys3 = { 3.5, 4.6, 6.7, 9.8 };
        foreach (double x in new double[] { 1.5, 2.5, 3, 3.5, 5 })
        {
            double p3 = Lagrange(xs1, ys1, x);
            double p4 = Lagrange(xs3, ys3, x);
            Console.WriteLine($"x={x}: 3 узла = {p3:F4}, 4 узла = {p4:F4}");
        }

        Console.WriteLine("\n=== ЧАСТЬ 2, ЗАДАНИЕ 2 и 3 ===");
        double[] xsSin3 = { 0, 0.5, 1.0 };
        double[] ysSin3 = { Math.Sin(0), Math.Sin(0.5), Math.Sin(1.0) };
        double[] xsSin4 = { 0, 0.5, 1.0, 1.5 };
        double[] ysSin4 = { Math.Sin(0), Math.Sin(0.5), Math.Sin(1.0), Math.Sin(1.5) };

        double maxErr3 = 0;
        double maxErr4 = 0;

        Console.WriteLine("x | |P-sin| (3 узла) | |P-sin| (4 узла)");
        for (double x = 0; x <= 1.001; x += 0.1)
        {
            double p3 = Lagrange(xsSin3, ysSin3, x);
            double p4 = Lagrange(xsSin4, ysSin4, x);
            double err3 = Math.Abs(p3 - Math.Sin(x));
            double err4 = Math.Abs(p4 - Math.Sin(x));
            
            if (err3 > maxErr3) maxErr3 = err3;
            if (err4 > maxErr4) maxErr4 = err4;
            
            Console.WriteLine($"{x:F1} | {err3:F5} | {err4:F5}");
        }
        
        Console.WriteLine($"Максимальная ошибка на [0,1]: 3 узла = {maxErr3:F5}, 4 узла = {maxErr4:F5}");

        double xExtrap = 1.4;
        double p3Extrap = Lagrange(xsSin3, ysSin3, xExtrap);
        double p4Extrap = Lagrange(xsSin4, ysSin4, xExtrap);
        Console.WriteLine($"\nx=1.4 (за таблицей): 3 узла err = {Math.Abs(p3Extrap - Math.Sin(xExtrap)):F4}, 4 узла err = {Math.Abs(p4Extrap - Math.Sin(xExtrap)):F4}");
    }

    // Считает значения базисных многочленов Li в точке x
    static double[] Basis(double[] xs, double x)
    {
        double[] li = new double[xs.Length];
        for (int i = 0; i < xs.Length; i++)
        {
            li[i] = 1;
            for (int j = 0; j < xs.Length; j++)
                if (j != i) // Свой узел пропускается
                    li[i] *= (x - xs[j]) / (xs[i] - xs[j]);
        }
        return li;
    }

    // Собирает P(x) из базисных многочленов
    static double Lagrange(double[] xs, double[] ys, double x)
    {
        double[] li = Basis(xs, x);
        double p = 0;
        for (int i = 0; i < xs.Length; i++)
            p += ys[i] * li[i];
        return p;
    }
    
    /*
     * Комментарий к эксперименту:
     * Добавление четвертой точки изменило оценки между узлами (они сдвинулись). 
     * В точке x=5, которая раньше была за пределами таблицы (экстраполяция), 
     * значение изменилось с 7.7 на 8.04. Теперь точка 5 находится внутри 
     * нового диапазона [1, 6], поэтому точность интерполяции повысилась, 
     * и ошибка экстраполяции исчезла.
     */
}