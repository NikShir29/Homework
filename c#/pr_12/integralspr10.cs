using System;

class Program
{
    // Когда f(a) == f(b), поправка трапеций (f(b) - f(a)) * h / 2 обращается в ноль,
    // поэтому левые прямоугольники дают ту же сумму, что и трапеции, и догоняют их по точности (порядок h^2 вместо h).
    static double LeftRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + i * h); // левые концы кусков
        return s * h;
    }

    static double MidRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h); // середины кусков
        return s * h;
    }

    static double Trapezoid(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = (f(a) + f(b)) / 2; // концы пополам
        for (int i = 1; i < n; i++) s += f(a + i * h); // внутренние узлы
        return s * h;
    }

    static double Simpson(Func<double, double> f, double a, double b, int n)
    {
        if (n % 2 != 0) throw new ArgumentException("n must be even"); // веса 1-4-...-4-1
        double h = (b - a) / n;
        double s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return s * h / 3;
    }

    static double Gauss2(Func<double, double> f, double a, double b, int m) // m кусков x 2 узла
    {
        const double t = 0.577350269189626; // узел из таблицы пары 18
        double h = (b - a) / m;
        double s = 0;
        for (int k = 0; k < m; k++)
        {
            double c = a + (k + 0.5) * h, half = h / 2; // середина и полширины куска
            s += f(c - half * t) + f(c + half * t); // концы кусков не трогаем
        }
        return s * h / 2;
    }

    static int MinNForTol(Func<Func<double, double>, double, double, int, double> method,
                          Func<double, double> f, double a, double b, double exact, double tol)
    {
        int n = 2;
        while (Math.Abs(method(f, a, b, n) - exact) >= tol)
            n *= 2;
        int lo = n / 2;
        while (lo < n && Math.Abs(method(f, a, b, lo) - exact) >= tol)
            lo++;
        return lo;
    }

    static void Main()
    {
        // --- Задание 1. Сверка на ∫₀¹ x^2 dx = 1/3 при n = 10 ---
        Console.WriteLine("=== Задание 1: ∫₀¹ x^2 dx = 1/3 (n = 10) ===");
        Func<double, double> sq = x => x * x;
        double ex1 = 1.0 / 3.0;
        double l1 = LeftRect(sq, 0, 1, 10);
        double m1 = MidRect(sq, 0, 1, 10);
        double t1 = Trapezoid(sq, 0, 1, 10);
        Console.WriteLine($"левые   : {l1:F6}  ошибка {Math.Abs(l1 - ex1):E2}");
        Console.WriteLine($"средние : {m1:F6}  ошибка {Math.Abs(m1 - ex1):E2}");
        Console.WriteLine($"трапеции: {t1:F6}  ошибка {Math.Abs(t1 - ex1):E2}  (отношение к средним: {Math.Abs(t1 - ex1) / Math.Abs(m1 - ex1):F2})");

        // --- Задание 2 & 3. ∫₀^π sin(x) dx = 2 и левые на x^2 ---
        Console.WriteLine("\n=== Задание 2–3: sin(x) [0; π] ===");
        int[] ns = { 10, 20, 40, 80 };
        foreach (int n in ns)
        {
            double vm = MidRect(Math.Sin, 0, Math.PI, n);
            double vt = Trapezoid(Math.Sin, 0, Math.PI, n);
            double vl = LeftRect(Math.Sin, 0, Math.PI, n);
            Console.WriteLine($"n={n,2}: средние={vm:F8} ({Math.Abs(vm - 2):E2}) | трапеции={vt:F8} ({Math.Abs(vt - 2):E2}) | левые={vl:F12}");
        }
        Console.WriteLine("Левые на x^2 [0; 1] (n = 10, 20, 40, 80):");
        foreach (int n in ns)
            Console.WriteLine($"  n={n,2}: ошибка = {Math.Abs(LeftRect(sq, 0, 1, n) - ex1):E2}");

        // --- Задание 4. Цена точности < 1e-6 на sin(x) ---
        Console.WriteLine("\n=== Задание 4: минимальное n для ошибки < 1e-6 на sin(x) ===");
        int nMid = MinNForTol(MidRect, Math.Sin, 0, Math.PI, 2.0, 1e-6);
        int nTrp = MinNForTol(Trapezoid, Math.Sin, 0, Math.PI, 2.0, 1e-6);
        Console.WriteLine($"Средние : n = {nMid} ({nMid} выз.), значение = {MidRect(Math.Sin, 0, Math.PI, nMid):F8}");
        Console.WriteLine($"Трапеции: n = {nTrp} ({nTrp + 1} выз.), значение = {Trapezoid(Math.Sin, 0, Math.PI, nTrp):F8}");
        Console.WriteLine($"Трапеции дороже средних в {(double)(nTrp + 1) / nMid:F3} раза");

        // --- Задание 5 & 6 & 7. Кубы, Симпсон, Гаусс-2, сквозная таблица и дуэль ---
        Console.WriteLine("\n=== Задание 5: Simpson на ∫₀¹ x^3 dx (n = 2) ===");
        double sCube = Simpson(x => x * x * x, 0, 1, 2);
        Console.WriteLine($"S = {sCube:F16}, ошибка = {Math.Abs(sCube - 0.25):E2}");

        Console.WriteLine("\n=== Задание 5–7: Сквозная таблица ошибок на sin(x) [0; π] ===");
        Console.WriteLine("Метод        | n=10     | n=20     | n=40     | n=80");
        Console.Write("средние      | ");
        foreach (int n in ns) Console.Write($"{Math.Abs(MidRect(Math.Sin, 0, Math.PI, n) - 2):E2} | ");
        Console.Write("\nтрапеции     | ");
        foreach (int n in ns) Console.Write($"{Math.Abs(Trapezoid(Math.Sin, 0, Math.PI, n) - 2):E2} | ");
        Console.Write("\nпараболы     | ");
        foreach (int n in ns) Console.Write($"{Math.Abs(Simpson(Math.Sin, 0, Math.PI, n) - 2):E2} | ");
        Console.Write("\nГаусс-2      | ");
        foreach (int m in ns) Console.Write($"{Math.Abs(Gauss2(Math.Sin, 0, Math.PI, m) - 2):E2} | ");
        Console.WriteLine();

        Console.WriteLine("\n=== Задание 7: Дуэль на sin(x) при цене 20–21 вызов ===");
        Console.WriteLine($"средние  (20 выз.): {MidRect(Math.Sin, 0, Math.PI, 20):F8}, ошибка {Math.Abs(MidRect(Math.Sin, 0, Math.PI, 20) - 2):E2}");
        Console.WriteLine($"трапеции (21 выз.): {Trapezoid(Math.Sin, 0, Math.PI, 20):F8}, ошибка {Math.Abs(Trapezoid(Math.Sin, 0, Math.PI, 20) - 2):E2}");
        Console.WriteLine($"параболы (21 выз.): {Simpson(Math.Sin, 0, Math.PI, 20):F8}, ошибка {Math.Abs(Simpson(Math.Sin, 0, Math.PI, 20) - 2):E2}");
        Console.WriteLine($"Гаусс-2  (20 выз.): {Gauss2(Math.Sin, 0, Math.PI, 10):F8}, ошибка {Math.Abs(Gauss2(Math.Sin, 0, Math.PI, 10) - 2):E2}");

        // --- Задание 8. Личный заезд (варианты 1–5 при цене ~20 вызовов) ---
        Console.WriteLine("\n=== Задание 8: Личный заезд (варианты 1–5, цена 20–21 вызов) ===");
        var variants = new (int id, string name, Func<double, double> f, double a, double b, double exact)[]
        {
            (1, "∫₀¹ x*e^x dx", x => x * Math.Exp(x), 0, 1, 1.0),
            (2, "∫₀¹ ln(1+x) dx", x => Math.Log(1 + x), 0, 1, 2 * Math.Log(2) - 1),
            (3, "∫₀² dx/(1+x)", x => 1 / (1 + x), 0, 2, Math.Log(3)),
            (4, "∫₁^e ln(x) dx", Math.Log, 1, Math.E, 1.0),
            (5, "∫₀¹ 4/(1+x^2) dx", x => 4 / (1 + x * x), 0, 1, Math.PI)
        };
        foreach (var v in variants)
        {
            double vm = MidRect(v.f, v.a, v.b, 20);
            double vt = Trapezoid(v.f, v.a, v.b, 20);
            double vs = Simpson(v.f, v.a, v.b, 20);
            double vg = Gauss2(v.f, v.a, v.b, 10);
            Console.WriteLine($"Вариант {v.id} ({v.name}): " +
                $"Mid={vm:F8}({Math.Abs(vm - v.exact):E2}), " +
                $"Trap={vt:F8}({Math.Abs(vt - v.exact):E2}), " +
                $"Simp={vs:F8}({Math.Abs(vs - v.exact):E2}), " +
                $"Gauss2={vg:F8}({Math.Abs(vg - v.exact):E2})");
        }

        // --- Задание 9. Контрольный заезд на изломе ∫₀¹ √x dx = 2/3 (m = 32) ---
        Console.WriteLine("\n=== Задание 9: Контрольный заезд на изломе ∫₀¹ √x dx = 2/3 (m = 32) ===");
        double exSqrt = 2.0 / 3.0;
        double sm = MidRect(Math.Sqrt, 0, 1, 32);
        double st = Trapezoid(Math.Sqrt, 0, 1, 32);
        double ss = Simpson(Math.Sqrt, 0, 1, 32);
        double sg = Gauss2(Math.Sqrt, 0, 1, 32);
        Console.WriteLine($"средние  (32 выз.): {sm:F8}, ошибка {Math.Abs(sm - exSqrt):E2}");
        Console.WriteLine($"трапеции (33 выз.): {st:F8}, ошибка {Math.Abs(st - exSqrt):E2}");
        Console.WriteLine($"параболы (33 выз.): {ss:F8}, ошибка {Math.Abs(ss - exSqrt):E2}");
        Console.WriteLine($"Гаусс-2  (64 выз.): {sg:F8}, ошибка {Math.Abs(sg - exSqrt):E2}");
    }
}