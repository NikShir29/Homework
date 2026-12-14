using System;

class Program
{
    // --- Часть 1. Ломаная (линейный сплайн) ---

    // Находит индекс куска i такого, что xs[i] <= x <= xs[i + 1].
    // Если x левее первого узла — возвращает 0; если правее последнего — останавливается на n - 2
    // (крайний правый кусок молча продолжается наружу без предупреждения).
    static int PieceIndex(double[] xs, double x) // номер куска: xs[i] <= x <= xs[i+1]
    {
        int i = 0;
        while (i < xs.Length - 2 && x > xs[i + 1]) // стоп на предпоследнем узле
            i++;
        return i;
    }

    // Вычисляет значение ломаной в точке x по левому концу найденного куска и его наклону k.
    static double LinearSpline(double[] xs, double[] ys, double x) // значение ломаной
    {
        int i = PieceIndex(xs, x);
        double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]); // наклон своего куска
        return ys[i] + k * (x - xs[i]); // старт из левого конца куска
    }

    // --- Вспомогательные функции Ньютона (из ПР8) и Гаусса (из ПР6) ---

    static double[] Diagonal(double[] xs, double[] ys)
    {
        int n = xs.Length;
        double[] d = (double[])ys.Clone();
        for (int k = 0; k < n - 1; k++)
            for (int i = n - 1; i > k; i--)
                d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
        return d;
    }

    static double Newton(double[] xs, double[] d, double x)
    {
        double p = 0, w = 1;
        for (int k = 0; k < d.Length; k++)
        {
            p += d[k] * w;
            w *= (x - xs[k]);
        }
        return p;
    }

    // Решение СЛАУ методом Гаусса (матрица a размером m*m развёрнута в одномерный массив).
    static double[] Gauss(double[] a, double[] r)
    {
        int m = r.Length;
        double[,] mat = new double[m, m + 1];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < m; j++)
                mat[i, j] = a[i * m + j];
            mat[i, m] = r[i];
        }

        for (int col = 0; col < m; col++)
        {
            int piv = col;
            for (int row = col + 1; row < m; row++)
                if (Math.Abs(mat[row, col]) > Math.Abs(mat[piv, col]))
                    piv = row;

            for (int j = col; j <= m; j++)
            {
                double tmp = mat[col, j];
                mat[col, j] = mat[piv, j];
                mat[piv, j] = tmp;
            }

            for (int row = col + 1; row < m; row++)
            {
                double factor = mat[row, col] / mat[col, col];
                for (int j = col; j <= m; j++)
                    mat[row, j] -= factor * mat[col, j];
            }
        }

        double[] res = new double[m];
        for (int i = m - 1; i >= 0; i--)
        {
            double sum = mat[i, m];
            for (int j = i + 1; j < m; j++)
                sum -= mat[i, j] * res[j];
            res[i] = sum / mat[i, i];
        }
        return res;
    }

    // --- Часть 2. Кубический сплайн (естественный: M[0] = M[n] = 0) ---

    // Сборка трёхдиагональной системы на вторые производные M во внутренних узлах.
    static double[] SolveM(double[] xs, double[] ys)
    {
        int n = xs.Length - 1; // число кусков
        double[] h = new double[n];
        for (int i = 0; i < n; i++)
            h[i] = xs[i + 1] - xs[i];

        int m = n - 1; // внутренних узлов = неизвестных
        double[] a = new double[m * m];
        double[] r = new double[m];
        for (int i = 0; i < m; i++) // уравнение для узла i+1
        {
            if (i > 0) a[i * m + i - 1] = h[i];
            a[i * m + i] = 2 * (h[i] + h[i + 1]);
            if (i < m - 1) a[i * m + i + 1] = h[i + 1];
            r[i] = 6 * ((ys[i + 2] - ys[i + 1]) / h[i + 1] - (ys[i + 1] - ys[i]) / h[i]);
        }

        double[] mi = Gauss(a, r);
        double[] M = new double[n + 1];
        M[0] = 0;
        M[n] = 0; // естественный сплайн: нулевая кривизна на краях
        for (int i = 0; i < m; i++)
            M[i + 1] = mi[i];
        return M;
    }

    static void CubicCoeffs(double[] xs, double[] ys, double[] M,
                            out double[] b, out double[] c, out double[] d)
    {
        int n = xs.Length - 1;
        b = new double[n];
        c = new double[n];
        d = new double[n];
        for (int i = 0; i < n; i++)
        {
            double h = xs[i + 1] - xs[i];
            b[i] = (ys[i + 1] - ys[i]) / h - h * (2 * M[i] + M[i + 1]) / 6;
            c[i] = M[i] / 2;
            d[i] = (M[i + 1] - M[i]) / (6 * h);
        }
    }

    static double CubicValue(double[] xs, double[] ys, double[] M, double x)
    {
        CubicCoeffs(xs, ys, M, out double[] b, out double[] c, out double[] d);
        int j = PieceIndex(xs, x); // выбор куска — как у ломаной
        double t = x - xs[j];
        return ys[j] + b[j] * t + c[j] * t * t + d[j] * t * t * t;
    }

    static void Main()
    {
        // ============================================================
        // ЧАСТЬ 1. Ломаная на сквозном примере
        // ============================================================
        Console.WriteLine("=== Часть 1. Ломаная на сквозном примере ===");
        double[] xs = { 1, 3, 5 };
        double[] ys = { 2, 6, 4 };
        double[] dNewt = Diagonal(xs, ys);

        for (int i = 0; i < xs.Length - 1; i++)
        {
            double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
            Console.WriteLine($"Кусок [{xs[i]}; {xs[i + 1]}]: наклон = {k:F4}, s = {ys[i]:F4} + ({k:F4})*(x - {xs[i]})");
        }
        Console.WriteLine($"В узлах (1, 3, 5): {LinearSpline(xs, ys, 1):F4}; {LinearSpline(xs, ys, 3):F4}; {LinearSpline(xs, ys, 5):F4}");
        Console.WriteLine($"За краем LinearSpline(7) = {LinearSpline(xs, ys, 7):F4} (крайний кусок продолжен молча)");

        Console.WriteLine("\nСетка 1.0..7.0 (шаг 0.5): x | s(x) | P(x)");
        for (int step = 0; step <= 12; step++)
        {
            double x = 1.0 + step * 0.5;
            Console.WriteLine($"{x,4:F1} | {LinearSpline(xs, ys, x),8:F4} | {Newton(xs, dNewt, x),8:F4}");
        }

        Console.WriteLine("\nЗа краем таблицы (5.5, 6, 7): s(x) против P(x), разность");
        foreach (double x in new double[] { 5.5, 6.0, 7.0 })
        {
            double s = LinearSpline(xs, ys, x);
            double p = Newton(xs, dNewt, x);
            Console.WriteLine($"x = {x,3:F1}: {s:F4} против {p:F4}, разность = {Math.Abs(s - p):F4}");
        }

        // ============================================================
        // ЧАСТЬ 2. Кубический сплайн
        // ============================================================
        Console.WriteLine("\n=== Часть 2. Кубический сплайн ===");
        double[] M = SolveM(xs, ys);
        CubicCoeffs(xs, ys, M, out double[] b, out double[] c, out double[] d);
        Console.WriteLine($"M = [{M[0]:F4}; {M[1]:F4}; {M[2]:F4}]");
        for (int i = 0; i < b.Length; i++)
            Console.WriteLine($"S{i}: y0={ys[i]:F4}, b={b[i]:F4}, c={c[i]:F4}, d={d[i]:F4}");
        Console.WriteLine($"CubicValue в узлах (1, 3, 5): {CubicValue(xs, ys, M, 1):F4}; {CubicValue(xs, ys, M, 3):F4}; {CubicValue(xs, ys, M, 5):F4}");

        // Склейка в узле 3 (t = 2 для куска 0, t = 0 для куска 1)
        double tLeft = xs[1] - xs[0];
        double valL = ys[0] + b[0] * tLeft + c[0] * tLeft * tLeft + d[0] * tLeft * tLeft * tLeft;
        double slopeL = b[0] + 2 * c[0] * tLeft + 3 * d[0] * tLeft * tLeft;
        double curvL = 2 * c[0] + 6 * d[0] * tLeft;

        double valR = ys[1];
        double slopeR = b[1];
        double curvR = 2 * c[1];

        Console.WriteLine($"Склейка в узле 3 (кубический): значение {valL:F4} и {valR:F4}; наклон {slopeL:F4} и {slopeR:F4}; кривизна {curvL:F4} и {curvR:F4}");
        double linSlopeL = (ys[1] - ys[0]) / (xs[1] - xs[0]);
        double linSlopeR = (ys[2] - ys[1]) / (xs[2] - xs[1]);
        Console.WriteLine($"Наклон ломаной в узле 3: слева {linSlopeL:F4}, справа {linSlopeR:F4}");

        Console.WriteLine("\nСетка 1.0..7.0: x | Ломаная | Кубический | Ньютон | (Ньютон - Ломаная)");
        for (int step = 0; step <= 12; step++)
        {
            double x = 1.0 + step * 0.5;
            double sl = LinearSpline(xs, ys, x);
            double sc = CubicValue(xs, ys, M, x);
            double pn = Newton(xs, dNewt, x);
            Console.WriteLine($"{x,4:F1} | {sl,8:F4} | {sc,10:F4} | {pn,8:F4} | {pn - sl,8:F4}");
        }

        // ============================================================
        // ЧАСТЬ 3. Охота с рекордом: sin(x) за краем [0; 1]
        // ============================================================
        Console.WriteLine("\n=== Часть 3. Охота с рекордом: sin(x) ===");
        double[] xs3 = { 0.0, 0.5, 1.0 };
        double[] ys3 = new double[xs3.Length];
        for (int i = 0; i < xs3.Length; i++) ys3[i] = Math.Sin(xs3[i]);

        double[] d3 = Diagonal(xs3, ys3);
        double[] M3 = SolveM(xs3, ys3);

        Console.WriteLine($"sin(0, 0.5, 1.0): {ys3[0]:F6}; {ys3[1]:F6}; {ys3[2]:F6}");
        Console.WriteLine($"Наклоны ломаной: {(ys3[1] - ys3[0]) / 0.5:F6}; {(ys3[2] - ys3[1]) / 0.5:F6}");
        Console.WriteLine($"Разности Ньютона: {d3[0]:F6}; {d3[1]:F6}; {d3[2]:F6}");
        Console.WriteLine($"Кубический сплайн M1 = {M3[1]:F6}");

        Console.WriteLine("\nЗамер за краем 1.0..5.0: x | sin(x) | |лом-sin| | |куб-sin| | |Ньют-sin|");
        double maxL = -1, xMaxL = 0;
        double maxC = -1, xMaxC = 0;
        double maxN = -1, xMaxN = 0;
        for (int step = 0; step <= 8; step++)
        {
            double x = 1.0 + step * 0.5;
            double st = Math.Sin(x);
            double el = Math.Abs(LinearSpline(xs3, ys3, x) - st);
            double ec = Math.Abs(CubicValue(xs3, ys3, M3, x) - st);
            double en = Math.Abs(Newton(xs3, d3, x) - st);
            if (el > maxL) { maxL = el; xMaxL = x; }
            if (ec > maxC) { maxC = ec; xMaxC = x; }
            if (en > maxN) { maxN = en; xMaxN = x; }
            Console.WriteLine($"{x,3:F1} | {st,7:F4} | {el,9:F4} | {ec,9:F4} | {en,10:F4}");
        }
        Console.WriteLine($"Максимумы ошибок: ломаная {maxL:F4} (x={xMaxL:F1}), кубич. {maxC:F4} (x={xMaxC:F1}), Ньютон {maxN:F4} (x={xMaxN:F1})");

        // Шаг 4: добавление четвёртого узла 1.5
        // Сплайну новая точка (1.5; sin(1.5)) добавила один новый кусок на [1.0; 1.5],
        // а все соседние левые куски ([0; 0.5] и [0.5; 1.0]) остались полностью нетронутыми.
        Console.WriteLine("\n=== Часть 3 (шаг 4): добавлен четвёртый узел 1.5 ===");
        double[] xs4 = { 0.0, 0.5, 1.0, 1.5 };
        double[] ys4 = new double[xs4.Length];
        for (int i = 0; i < xs4.Length; i++) ys4[i] = Math.Sin(xs4[i]);
        double[] d4 = Diagonal(xs4, ys4);

        Console.WriteLine($"Новый кусок ломаной [1.0; 1.5]: наклон = {(ys4[3] - ys4[2]) / 0.5:F6}");
        Console.WriteLine("Сетка 1.0..1.5 (шаг 0.1): x | ломаная (было -> стало) | Ньютон (было -> стало)");
        for (int step = 0; step <= 5; step++)
        {
            double x = 1.0 + step * 0.1;
            double st = Math.Sin(x);
            double elOld = Math.Abs(LinearSpline(xs3, ys3, x) - st);
            double elNew = Math.Abs(LinearSpline(xs4, ys4, x) - st);
            double enOld = Math.Abs(Newton(xs3, d3, x) - st);
            double enNew = Math.Abs(Newton(xs4, d4, x) - st);
            Console.WriteLine($"{x,3:F1} | {elOld:F4} -> {elNew:F4} | {enOld:F4} -> {enNew:F4}");
        }
    }
}