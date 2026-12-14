using System;

class Program
{
    // --- Часть 1. Пять квадратурных формул Ньютона—Котеса ---

    // У убывающей функции значение на левом конце каждого отрезка больше, чем на всём остальном отрезке,
    // поэтому левые прямоугольники всегда перебирают, а правые (где высота берётся по правому, минимальному концу) — всегда недобирают.
    static double LeftRect(Func<double, double> f, double a, double b, int n) // левые прямоугольники
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + i * h);
        return h * s;
    }

    static double RightRect(Func<double, double> f, double a, double b, int n) // правые прямоугольники
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 1) * h);
        return h * s;
    }

    static double MidRect(Func<double, double> f, double a, double b, int n) // средние прямоугольники
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h); // середина i-й части
        return h * s;
    }

    static double Trapeze(Func<double, double> f, double a, double b, int n) // трапеции
    {
        double h = (b - a) / n, s = f(a) + f(b); // концы один раз
        for (int i = 1; i < n; i++) s += 2 * f(a + i * h); // внутренние узлы дважды
        return h * s / 2;
    }

    // Парабола Симпсона справляется с кубом точно, потому что на симметричном отрезке
    // погрешность для нечётной третьей степени взаимно гасится, давая алгебраический порядок точности 3.
    static double Simpson(Func<double, double> f, double a, double b, int n) // параболы, n — чётное
    {
        double h = (b - a) / n, s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return h * s / 3;
    }

    static void Main()
    {
        // ============================================================
        // ЧАСТЬ 1. Контрольный прогон: 4 / (1 + x^2) на [0; 1], n = 10
        // ============================================================
        Console.WriteLine("=== Часть 1.1–1.2: f(x) = 4 / (1 + x^2) на [0; 1], n = 10 ===");
        Func<double, double> f = x => 4 / (1 + x * x); // ∫₀¹ f(x) dx = π
        double left = LeftRect(f, 0, 1, 10);
        double right = RightRect(f, 0, 1, 10);
        double mid = MidRect(f, 0, 1, 10);
        double trap = Trapeze(f, 0, 1, 10);
        double simp = Simpson(f, 0, 1, 10);

        Console.WriteLine($"левые    {left:F6}  ошибка {Math.Abs(left - Math.PI):F6}");
        Console.WriteLine($"правые   {right:F6}  ошибка {Math.Abs(right - Math.PI):F6}");
        Console.WriteLine($"средние  {mid:F6}  ошибка {Math.Abs(mid - Math.PI):F6}");
        Console.WriteLine($"трапеции {trap:F6}  ошибка {Math.Abs(trap - Math.PI):F6}");
        Console.WriteLine($"Симпсон  {simp:F9}  ошибка {Math.Abs(simp - Math.PI):E2}");

        // ============================================================
        // ЧАСТЬ 1.3. Проверка на полиноме x^3 на [0; 1], n = 2
        // ============================================================
        Console.WriteLine("\n=== Часть 1.3: f(x) = x^3 на [0; 1], n = 2 (точное = 0.25) ===");
        Func<double, double> cube = x => x * x * x;
        double midC = MidRect(cube, 0, 1, 2);
        double trapC = Trapeze(cube, 0, 1, 2);
        double simpC = Simpson(cube, 0, 1, 2);

        Console.WriteLine($"средние  {midC:F5}  ошибка {Math.Abs(midC - 0.25):F5}");
        Console.WriteLine($"трапеции {trapC:F4}   ошибка {Math.Abs(trapC - 0.25):F4}");
        Console.WriteLine($"Симпсон  {simpC:F9}  |S - 0.25| < 1e-12: {Math.Abs(simpC - 0.25) < 1e-12}");

        // ============================================================
        // ЧАСТЬ 2.1. Сходимость при удвоении n: exp(-x^2) на [0; 1]
        // ============================================================
        Console.WriteLine("\n=== Часть 2.1: сходимость для exp(-x^2) на [0; 1] ===");
        Func<double, double> gauss = x => Math.Exp(-x * x);
        const double exactGauss = 0.746824132812427; // точное значение интеграла
        double prevT = 0, prevS = 0;

        Console.WriteLine("  n |   Трапеции  | Ошибка Т | Пад.Т |   Симпсон   | Ошибка С | Пад.С");
        for (int n = 10; n <= 160; n *= 2)
        {
            double it = Trapeze(gauss, 0, 1, n);
            double is_ = Simpson(gauss, 0, 1, n);
            double et = Math.Abs(it - exactGauss);
            double es = Math.Abs(is_ - exactGauss);

            string dropT = n == 10 ? "-" : $"{prevT / et:F1}";
            string dropS = n == 10 ? "-" : $"{prevS / es:F1}";
            Console.WriteLine($"{n,3} | {it:F9} | {et:E2} | {dropT,5} | {is_:F9} | {es:E2} | {dropS,5}");

            prevT = et;
            prevS = es;
        }

        // ============================================================
        // ЧАСТЬ 2.2. Точность под заказ: eps = 1e-6
        // ============================================================
        Console.WriteLine("\n=== Часть 2.2: минимальное n для eps = 1e-6 ===");
        const double eps = 1e-6;

        int nt = 1;
        while (Math.Abs(Trapeze(gauss, 0, 1, nt) - exactGauss) >= eps)
            nt++;

        int ns = 2;
        while (Math.Abs(Simpson(gauss, 0, 1, ns) - exactGauss) >= eps)
            ns += 2;

        Console.WriteLine($"Трапеции: n = {nt}, I = {Trapeze(gauss, 0, 1, nt):F9} (вычислений f: {nt + 1})");
        Console.WriteLine($"Симпсон : n = {ns},  I = {Simpson(gauss, 0, 1, ns):F9} (вычислений f: {ns + 1})");
    }
}