using System;

class Counter
{
    public int Count;
    private readonly Func<double, double> _f;

    public Counter(Func<double, double> f)
    {
        _f = f;
    }

    public double Eval(double x)
    {
        Count++;
        return _f(x);
    }
}

class Program
{
    static double MidRect(Func<double, double> f, double a, double b, int n) // средние прямоугольники
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
        return s * h; // n вызовов функции
    }

    static double Trapezoid(Func<double, double> f, double a, double b, int n) // трапеции
    {
        double h = (b - a) / n, s = (f(a) + f(b)) / 2;
        for (int i = 1; i < n; i++) s += f(a + i * h);
        return s * h; // n + 1 вызовов
    }

    static double Simpson(Func<double, double> f, double a, double b, int m) // параболы, m — чётное
    {
        double h = (b - a) / m, s = f(a) + f(b);
        for (int i = 1; i < m; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return s * h / 3; // m + 1 вызовов
    }

    // Гаусс-2 точен на x^2 (и на любом многочлене до 3-й степени включительно) даже одним отрезком,
    // потому что два узла ±1/√3 выбраны оптимально (4 степени свободы: 2 узла и 2 веса).
    // Трапеции точны лишь до 1-й степени, поэтому на параболе x^2 имеют ошибку.
    static double Gauss2(double a, double b, Func<double, double> f) // Гаусс-2 на одном отрезке
    {
        double m = (a + b) / 2, t = (b - a) / 2;
        return t * (f(m - t * 0.577350269189626)
                  + f(m + t * 0.577350269189626));
    }

    static double Gauss2Comp(Func<double, double> f, double a, double b, int m) // составной Гаусс-2
    {
        double h = (b - a) / m, s = 0;
        for (int k = 0; k < m; k++) s += Gauss2(a + k * h, a + (k + 1) * h, f);
        return s; // 2 * m вызовов
    }

    static (double val, int calls) RunCounted(Func<Func<double, double>, double> method, Func<double, double> f)
    {
        var c = new Counter(f);
        double val = method(c.Eval);
        return (val, c.Count);
    }

    static void Main()
    {
        // ============================================================
        // ЧАСТЬ 1.1: Проверка на x^2 по [0; 1] = 1/3 при n = 10
        // ============================================================
        Console.WriteLine("=== Часть 1.1: ∫₀¹ x^2 dx = 1/3 (n = 10) ===");
        Func<double, double> sq = x => x * x;
        double exSq = 1.0 / 3.0;

        var rMid = RunCounted(f => MidRect(f, 0, 1, 10), sq);
        var rTrp = RunCounted(f => Trapezoid(f, 0, 1, 10), sq);
        var rSim = RunCounted(f => Simpson(f, 0, 1, 10), sq);
        var rG10 = RunCounted(f => Gauss2Comp(f, 0, 1, 10), sq);
        var rG1 = RunCounted(f => Gauss2(0, 1, f), sq);

        Console.WriteLine($"средние           {rMid.val:F8}  ошибка {Math.Abs(rMid.val - exSq):E2}  вызовов {rMid.calls}");
        Console.WriteLine($"трапеции          {rTrp.val:F8}  ошибка {Math.Abs(rTrp.val - exSq):E2}  вызовов {rTrp.calls}");
        Console.WriteLine($"параболы          {rSim.val:F8}  ошибка {Math.Abs(rSim.val - exSq):E2}  вызовов {rSim.calls}");
        Console.WriteLine($"Гаусс-2 сост.     {rG10.val:F8}  ошибка {Math.Abs(rG10.val - exSq):E2}  вызовов {rG10.calls}");
        Console.WriteLine($"Гаусс-2 (1 отр.)  {rG1.val:F8}  ошибка {Math.Abs(rG1.val - exSq):E2}  вызовов {rG1.calls}");

        // ============================================================
        // ЧАСТЬ 1.2: Перенос на [0; 2] для e^x (точный ответ e^2 - 1)
        // ============================================================
        Console.WriteLine("\n=== Часть 1.2: ∫₀² e^x dx = e^2 - 1 ===");
        double exExp = Math.Exp(2) - 1.0;
        var gExp = RunCounted(f => Gauss2(0, 2, f), Math.Exp);
        var tExp = RunCounted(f => Trapezoid(f, 0, 2, 2), Math.Exp);
        var sExp = RunCounted(f => Simpson(f, 0, 2, 2), Math.Exp);

        double errGExp = Math.Abs(gExp.val - exExp);
        double errTExp = Math.Abs(tExp.val - exExp);
        // Ошибка Гаусса-2 одним отрезком (2 вызова) примерно в 25 раз меньше ошибки трапеций на 2 отрезках (3 вызова).
        Console.WriteLine($"Гаусс-2 (1 отр.): {gExp.val:F8}  ошибка {errGExp:E2}  вызовов {gExp.calls}");
        Console.WriteLine($"Трапеции (2 отр): {tExp.val:F8}  ошибка {errTExp:E2}  вызовов {tExp.calls}  (ошибка больше в {errTExp / errGExp:F1} раз)");
        Console.WriteLine($"Параболы (2 отр): {sExp.val:F8}  ошибка {Math.Abs(sExp.val - exExp):E2}  вызовов {sExp.calls}");

        // ============================================================
        // ЧАСТЬ 1.3: Составной Гаусс-2 на ∫₀^π sin(x) dx = 2
        // ============================================================
        Console.WriteLine("\n=== Часть 1.3: Gauss2Comp на ∫₀^π sin(x) dx = 2 ===");
        double prevErr = 0;
        foreach (int m in new[] { 1, 2, 4, 8, 16 })
        {
            var res = RunCounted(f => Gauss2Comp(f, 0, Math.PI, m), Math.Sin);
            double err = Math.Abs(res.val - 2.0);
            string drop = m == 1 ? "-" : $"{prevErr / err:F1}";
            Console.WriteLine($"m = {m,2}: ответ = {res.val:F8}, ошибка = {err:E2}, падение = {drop,4}, вызовов = {res.calls}");
            prevErr = err;
        }

        // ============================================================
        // ЧАСТЬ 2.1: Дуэль при цене ~20 вызовов на sin(x) по [0; π]
        // ============================================================
        Console.WriteLine("\n=== Часть 2.1: Дуэль при цене 20–21 вызов ===");
        var dMid = RunCounted(f => MidRect(f, 0, Math.PI, 20), Math.Sin);
        var dTrp = RunCounted(f => Trapezoid(f, 0, Math.PI, 20), Math.Sin);
        var dSim = RunCounted(f => Simpson(f, 0, Math.PI, 20), Math.Sin);
        var dGau = RunCounted(f => Gauss2Comp(f, 0, Math.PI, 10), Math.Sin);

        Console.WriteLine($"Средние (20 отр.) : {dMid.val:F8}  ошибка {Math.Abs(dMid.val - 2.0):E2}  вызовов {dMid.calls}");
        Console.WriteLine($"Трапеции (20 отр.): {dTrp.val:F8}  ошибка {Math.Abs(dTrp.val - 2.0):E2}  вызовов {dTrp.calls}");
        Console.WriteLine($"Параболы (20 отр.): {dSim.val:F8}  ошибка {Math.Abs(dSim.val - 2.0):E2}  вызовов {dSim.calls}");
        Console.WriteLine($"Гаусс-2 (10 отр.) : {dGau.val:F8}  ошибка {Math.Abs(dGau.val - 2.0):E2}  вызовов {dGau.calls}");

        // ============================================================
        // ЧАСТЬ 2.2: Испытание «угловатой» функцией ∫₀¹ √x dx = 2/3 (32 куска)
        // ============================================================
        Console.WriteLine("\n=== Часть 2.2: ∫₀¹ √x dx = 2/3 (32 куска) ===");
        double exSqrt = 2.0 / 3.0;
        var sMid = RunCounted(f => MidRect(f, 0, 1, 32), Math.Sqrt);
        var sTrp = RunCounted(f => Trapezoid(f, 0, 1, 32), Math.Sqrt);
        var sSim = RunCounted(f => Simpson(f, 0, 1, 32), Math.Sqrt);
        var sGau = RunCounted(f => Gauss2Comp(f, 0, 1, 32), Math.Sqrt);

        Console.WriteLine($"Средние : {sMid.val:F8}  ошибка {Math.Abs(sMid.val - exSqrt):E2}  вызовов {sMid.calls}");
        Console.WriteLine($"Трапеции: {sTrp.val:F8}  ошибка {Math.Abs(sTrp.val - exSqrt):E2}  вызовов {sTrp.calls}");
        Console.WriteLine($"Параболы: {sSim.val:F8}  ошибка {Math.Abs(sSim.val - exSqrt):E2}  вызовов {sSim.calls}");
        Console.WriteLine($"Гаусс-2 : {sGau.val:F8}  ошибка {Math.Abs(sGau.val - exSqrt):E2}  вызовов {sGau.calls}");

        // ============================================================
        // ЧАСТЬ 2.3: Оценка ошибки без точного ответа |S(64) - S(32)|
        // ============================================================
        // Когда точного ответа нет, печатают разность |S(2m) - S(m)| между двумя сетками:
        // она даёт практическую оценку порядка погрешности.
        Console.WriteLine("\n=== Часть 2.3: Оценка ошибки |S(64) - S(32)| ===");
        double gSqrt32 = Gauss2Comp(Math.Sqrt, 0, 1, 32);
        double gSqrt64 = Gauss2Comp(Math.Sqrt, 0, 1, 64);
        Console.WriteLine($"√x : S(32)={gSqrt32:F8}, S(64)={gSqrt64:F8}, |S64-S32|={Math.Abs(gSqrt64 - gSqrt32):E2} (ист. ошибка S32: {Math.Abs(gSqrt32 - exSqrt):E2})");

        double gSin32 = Gauss2Comp(Math.Sin, 0, Math.PI, 32);
        double gSin64 = Gauss2Comp(Math.Sin, 0, Math.PI, 64);
        Console.WriteLine($"sin: S(32)={gSin32:F8}, S(64)={gSin64:F8}, |S64-S32|={Math.Abs(gSin64 - gSin32):E2} (ист. ошибка S32: {Math.Abs(gSin32 - 2.0):E2})");
    }
}