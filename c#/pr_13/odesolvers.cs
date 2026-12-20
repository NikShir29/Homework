using System;

class Program
{
    // Простой метод Эйлера (1-й порядок точности).
    // На каждом шаге наклон f(x, y) берётся строго в ЛЕВОЙ точке (x, y), а не в новой (x + h),
    // потому что значение y в правой точке ещё неизвестно.
    static double Euler(Func<double, double, double> f, double x0, double y0, double h, double xEnd, bool trace = false)
    {
        double x = x0; // текущая координата старта задачи Коши
        double y = y0; // текущее приближённое значение решения
        // Допуск 1e-12 нужен, чтобы накопленная погрешность сложения double не отбросила последний шаг.
        while (x < xEnd - 1e-12)
        {
            y = y + h * f(x, y); // шаг Эйлера по наклону в левой точке
            x = x + h;           // сдвиг x строго после вычисления нового y
            if (trace)
                Console.WriteLine($"{x,5:F2} | {y,10:F6}");
        }
        return y;
    }

    // Уточнённая схема Эйлера—Хойна (2-й порядок точности, предиктор-корректор).
    // Сначала делается грубый прогноз yp на правом конце (x + h), затем шаг пересчитывается
    // по среднему арифметическому двух наклонов: в левой точке (x, y) и в прогнозируемой правой (x + h, yp).
    static double EulerHeun(Func<double, double, double> f, double x0, double y0, double h, double xEnd, bool trace = false)
    {
        double x = x0;
        double y = y0;
        int step = 0;
        while (x < xEnd - 1e-12)
        {
            step++;
            double k1 = f(x, y);                        // наклон слева от СТАРОГО y (не от yp!)
            double yp = y + h * k1;                     // предиктор: грубый шаг Эйлера
            double k2 = f(x + h, yp);                   // наклон справа по черновой оценке yp
            y = y + (h / 2.0) * (k1 + k2);              // корректор: формула трапеций для наклонов
            x = x + h;                                  // сдвиг x строго после корректора
            if (trace)
                Console.WriteLine($"шаг {step}: x={x:F2} | прогноз yp={yp:F6} | новый y={y:F6}");
        }
        return y;
    }

    static void Main()
    {
        // ============================================================
        // ЗАДАНИЕ 1. Контрольный прогон Эйлера: y' = y, y(0) = 1, h = 0.25
        // ============================================================
        Func<double, double, double> fExp = (x, y) => y; // правая часть: наклон равен y
        double exactE = Math.Exp(1.0);                   // точное решение y(1) = e^1

        Console.WriteLine("=== Задание 1. Эйлер на y' = y, y(0) = 1, h = 0.25 ===");
        Console.WriteLine("    x |          y");
        double y1Control = Euler(fExp, 0.0, 1.0, 0.25, 1.0, trace: true);
        double err1Control = Math.Abs(y1Control - exactE);
        Console.WriteLine($"Итог: y(1)={y1Control:F6}, точное={exactE:F6}, ошибка={err1Control:F6} ({err1Control / exactE * 100:F1}%)");

        // ============================================================
        // ЗАДАНИЕ 2 и 3. Сетка шагов для обеих схем (y' = y, y(0) = 1)
        // ============================================================
        Console.WriteLine("\n=== Задание 3. Шаги EulerHeun при h = 0.25 ===");
        EulerHeun(fExp, 0.0, 1.0, 0.25, 1.0, trace: true);

        Console.WriteLine("\n=== Задание 2–3. Сводная таблица ошибок (y' = y, x ∈ [0; 1]) ===");
        Console.WriteLine("      h | Эйлер y(1) |  Ош. Эйл | Пад.Э |  Хойн y(1) | Ош. Хойн | Пад.Х | Во ск. точнее");
        double[] hs = { 0.5, 0.25, 0.125, 0.0625, 0.03125, 0.01 };
        double prevErrE = 0, prevErrH = 0;

        foreach (double h in hs)
        {
            double ye = Euler(fExp, 0.0, 1.0, h, 1.0);
            double yh = EulerHeun(fExp, 0.0, 1.0, h, 1.0);
            double errE = Math.Abs(ye - exactE); // ошибка всегда относительно ТОЧНОГО решения
            double errH = Math.Abs(yh - exactE);

            string dropE = (h == 0.5 || h == 0.01) ? "-" : $"{prevErrE / errE:F2}";
            string dropH = (h == 0.5 || h == 0.01) ? "-" : $"{prevErrH / errH:F2}";
            Console.WriteLine($"{h,7:G5} | {ye,10:F6} | {errE,8:F6} | {dropE,5} | {yh,10:F6} | {errH,8:F6} | {dropH,5} | {errE / errH,13:F1}");

            prevErrE = errE;
            prevErrH = errH;
        }

        double errE01 = Math.Abs(Euler(fExp, 0.0, 1.0, 0.1, 1.0) - exactE);
        double errE001 = Math.Abs(Euler(fExp, 0.0, 1.0, 0.01, 1.0) - exactE);
        Console.WriteLine($"Замер 10x уплотнения (Эйлер): h=0.1 -> {errE01:F6}, h=0.01 -> {errE001:F6}, снижение в {errE01 / errE001:F2} раза");

        // ============================================================
        // ЗАДАНИЕ 4. Живая модель: остывающий кофе
        // T' = -0.1 * (T - 20), T(0) = 95, точное T(t) = 20 + 75 * exp(-0.1 * t)
        // ============================================================
        Console.WriteLine("\n=== Задание 4. Остывающий кофе (t ∈ [0; 10], h = 0.5) ===");
        Func<double, double, double> fCoffee = (t, T) => -0.1 * (T - 20.0); // скорость остывания ~ разности температур
        Func<double, double> exactCoffee = t => 20.0 + 75.0 * Math.Exp(-0.1 * t);

        double tCur = 0.0, te = 95.0, th = 95.0;
        const double hc = 0.5;
        Console.WriteLine("t, мин |     Точное |      Эйлер |  Уточнённая");
        while (tCur < 10.0 - 1e-12)
        {
            te = te + hc * fCoffee(tCur, te);
            double k1 = fCoffee(tCur, th);
            double yp = th + hc * k1;
            th = th + (hc / 2.0) * (k1 + fCoffee(tCur + hc, yp));
            tCur = tCur + hc;

            if (Math.Abs(tCur % 2.0) < 1e-9 || Math.Abs(2.0 - (tCur % 2.0)) < 1e-9)
                Console.WriteLine($"{tCur,6:F0} | {exactCoffee(tCur),10:F6} | {te,10:F6} | {th,11:F6}");
        }

        double errCoffeeE = Math.Abs(te - exactCoffee(10.0));
        double errCoffeeH = Math.Abs(th - exactCoffee(10.0));
        Console.WriteLine($"Итог t=10: ошибка Эйлера = {errCoffeeE:F6}, ошибка уточнённой = {errCoffeeH:F6} (точнее в {errCoffeeE / errCoffeeH:F1} раз)");

        Console.WriteLine("\n=== Задание 4. Эйлер на кофе по шагам h = 1.0, 0.5, 0.1 ===");
        Console.WriteLine("Шаг h |  T(10) Эйлер |   Ошибка");
        foreach (double h in new[] { 1.0, 0.5, 0.1 })
        {
            double val = Euler(fCoffee, 0.0, 95.0, h, 10.0);
            Console.WriteLine($"{h,5:F1} | {val,12:F6} | {Math.Abs(val - exactCoffee(10.0)),8:F6}");
        }
    }
}