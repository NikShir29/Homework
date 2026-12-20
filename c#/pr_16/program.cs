using System;

class Program
{
    const double End = 10.0;
    const double StartTemp = 20.0;
    const double Threshold = 50.0;

    // Правая часть уравнения: T'(t) = (A(t) - T(t)) / 5
    static double Rate(Func<double, double> air, double t, double temp)
        => (air(t) - temp) / 5.0;

    // Один шаг метода Эйлера (1-й порядок): скорость берётся только в начале шага t.
    static double EulerStep(Func<double, double> air, double t, double temp, double h)
        => temp + h * Rate(air, t, temp);

    // Один шаг метода Рунге—Кутты 4-го порядка (RK4).
    // Внутри шага скорость вычисляется 4 раза: k1 в начале, k2 и k3 в середине, k4 в конце.
    static double Rk4Step(Func<double, double> air, double t, double temp, double h)
    {
        double k1 = Rate(air, t, temp);
        double k2 = Rate(air, t + h / 2.0, temp + h * k1 / 2.0);
        double k3 = Rate(air, t + h / 2.0, temp + h * k2 / 2.0);
        double k4 = Rate(air, t + h, temp + h * k3);
        return temp + h * (k1 + 2.0 * k2 + 2.0 * k3 + k4) / 6.0;
    }

    static string FormatHit(double? hitTime)
        => hitTime.HasValue ? $"{hitTime.Value:F1} мин" : "порог не достигнут";

    static void RunComparison(string title, Func<double, double> air, Func<double, double> exactFn, int n, bool printTable)
    {
        double h = End / n;
        double tempE = StartTemp;
        double tempR = StartTemp;
        double? hitE = null;
        double? hitR = null;

        Console.WriteLine($"\n--- {title} | n = {n}, h = {h:F1} мин ---");
        if (printTable)
        {
            Console.WriteLine("Время (мин) | Воздух (°C) |  Эйлер (°C) |     RK4 (°C)");
            Console.WriteLine($"{0.0,11:F1} | {air(0.0),11:F1} | {tempE,11:F4} | {tempR,12:F4}");
        }

        for (int i = 0; i < n; i++)
        {
            double t = i * h;
            tempE = EulerStep(air, t, tempE, h);
            tempR = Rk4Step(air, t, tempR, h);

            double tNext = (i + 1) * h;
            if (!hitE.HasValue && tempE >= Threshold) hitE = tNext;
            if (!hitR.HasValue && tempR >= Threshold) hitR = tNext;

            if (printTable)
                Console.WriteLine($"{tNext,11:F1} | {air(tNext),11:F1} | {tempE,11:F4} | {tempR,12:F4}");
        }

        double exact = exactFn(End);
        double errE = Math.Abs(tempE - exact);
        double errR = Math.Abs(tempR - exact);
        double airEnd = air(End);

        Console.WriteLine($"Точное при t=10 мин: {exact:F8} °C (воздух: {airEnd:F1} °C)");
        Console.WriteLine($"Эйлер : T(10)={tempE:F8} °C | ошибка={errE:F8} °C | отставание от воздуха={airEnd - tempE:F4} °C | >=50°C: {FormatHit(hitE)}");
        Console.WriteLine($"RK4   : T(10)={tempR:F8} °C | ошибка={errR:F8} °C | отставание от воздуха={airEnd - tempR:F4} °C | >=50°C: {FormatHit(hitR)}");
    }

    static void Main()
    {
        // Модель 1: постоянная температура камеры A(t) = 60 °C
        Func<double, double> airConst = t => 60.0;
        Func<double, double> exactConst = t => 60.0 - 40.0 * Math.Exp(-t / 5.0);

        Console.WriteLine("=== МОДЕЛЬ 1: Постоянная температура камеры (60 °C) ===");
        RunComparison("Постоянная камера", airConst, exactConst, n: 5, printTable: true);
        RunComparison("Постоянная камера", airConst, exactConst, n: 10, printTable: false);
        RunComparison("Постоянная камера", airConst, exactConst, n: 20, printTable: false);

        // Модель 2: плавный нагрев камеры A(t) = 20 + 2t °C
        Func<double, double> airRamp = t => 20.0 + 2.0 * t;
        Func<double, double> exactRamp = t => 10.0 + 2.0 * t + 10.0 * Math.Exp(-t / 5.0);

        Console.WriteLine("\n=== МОДЕЛЬ 2: Плавный нагрев камеры (20 + 2t °C) ===");
        RunComparison("Плавный нагрев", airRamp, exactRamp, n: 5, printTable: true);
        RunComparison("Плавный нагрев", airRamp, exactRamp, n: 10, printTable: false);
    }
}