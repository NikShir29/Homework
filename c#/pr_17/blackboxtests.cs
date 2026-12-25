using System;

class Program
{
    static int totalCount = 0;
    static int failCount = 0;

    static void Check(string name, int got, int expected)
    {
        totalCount++;
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
        {
            failCount++;
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось " + expected + ", получено " + got);
        }
    }

    static void CheckStr(string name, string got, string expected)
    {
        totalCount++;
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
        {
            failCount++;
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось \"" + expected + "\", получено \"" + got + "\"");
        }
    }

    // --- Реализации «как есть» (из практик по белому и чёрному ящику) ---

    static int CalcDelivery(int weightKg, bool express)
    {
        int price = 200;
        if (weightKg > 5) price = price + 100;
        if (weightKg > 20) price = price + 250;
        if (express) price = price * 2;
        return price;
    }

    static string CheckPassword(string password)
    {
        if (password.Length < 8) return "Короткий пароль";
        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
            if (char.IsDigit(password[i])) hasDigit = true;
        if (!hasDigit) return "Нет цифры";
        if (char.IsUpper(password[0])) return "ОК";
        return "Нет заглавной буквы";
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score > 85) return "5";
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }

    static int EstimateDays(int distanceKm, bool express)
    {
        int days;
        if (distanceKm < 100) days = 1;
        else if (distanceKm <= 500) days = 2;
        else if (distanceKm < 2000) days = 4;
        else days = 7;
        if (express) days = days / 2;
        return days;
    }

    static void Main()
    {
        // --- 1. CalcDelivery (классы + границы + негатив по регрессионной спеке:
        //        база 250, >5 +100, >20 +250 и скидка 5% (=570), срочная *2, вес <= 0 -> -1) ---
        Console.WriteLine("=== CalcDelivery ===");
        string[] dNames =
        {
            "C1: вес -3, обычная", "C2: вес 0, обычная",
            "C3: вес 1, обычная",  "C4: вес 3, обычная",  "C5: вес 3, срочная",
            "C6: вес 5, обычная",  "C7: вес 6, обычная",  "C8: вес 7, обычная",  "C9: вес 7, срочная",
            "C10: вес 19, обычная","C11: вес 20, обычная","C12: вес 21, обычная",
            "C13: вес 25, обычная","C14: вес 25, срочная"
        };
        int[]  dWeights = { -3,    0,     1,     3,     3,     5,     6,     7,     7,    19,    20,    21,    25,    25 };
        bool[] dExpress = { false, false, false, false, true,  false, false, false, true, false, false, false, false, true };
        int[]  dExpect  = { -1,    -1,    250,   250,   500,   250,   350,   350,   700,  350,   350,   570,   570,   1140 };

        for (int i = 0; i < dNames.Length; i++)
            Check(dNames[i], CalcDelivery(dWeights[i], dExpress[i]), dExpect[i]);

        // --- 2. CheckPassword (классы + границы 7/8 + позиция заглавной + null) ---
        Console.WriteLine("\n=== CheckPassword ===");
        string[] pNames =
        {
            "P1: null (аварийный вход)",
            "P2: пустая строка",
            "P3: длина 7 ('Ab1cdef')",
            "P4: длина 8, без цифры ('Abcdefgh')",
            "P5: длина 8, без заглавной ('abcdef1g')",
            "P6: заглавная 1-я ('Abcdef1g')",
            "P7: заглавная в середине ('abcDef1g')",
            "P8: заглавная последняя ('abcdef1G')"
        };
        string[] pInputs = { null, "", "Ab1cdef", "Abcdefgh", "abcdef1g", "Abcdef1g", "abcDef1g", "abcdef1G" };
        string[] pExpect = { "Короткий пароль", "Короткий пароль", "Короткий пароль", "Нет цифры", "Нет заглавной буквы", "ОК", "ОК", "ОК" };

        for (int i = 0; i < pNames.Length; i++)
        {
            try
            {
                CheckStr(pNames[i], CheckPassword(pInputs[i]), pExpect[i]);
            }
            catch (NullReferenceException)
            {
                totalCount++;
                failCount++;
                Console.WriteLine(pNames[i] + ": АВАРИЙНОЕ ЗАВЕРШЕНИЕ (NullReferenceException)");
            }
        }

        // --- 3. Grade (все 6 классов + границы 0, 50, 70, 85, 100) ---
        Console.WriteLine("\n=== Grade ===");
        string[] gNames =
        {
            "G1: -1", "G2: 0", "G3: 25", "G4: 49", "G5: 50",
            "G6: 60", "G7: 69", "G8: 70", "G9: 77", "G10: 84",
            "G11: 85", "G12: 86", "G13: 92", "G14: 100", "G15: 101"
        };
        int[]    gScores = { -1,       0,   25,  49,  50,  60,  69,  70,  77,  84,  85,  86,  92,  100, 101 };
        string[] gExpect = { "Ошибка", "2", "2", "2", "3", "3", "3", "4", "4", "4", "5", "5", "5", "5", "Ошибка" };

        for (int i = 0; i < gNames.Length; i++)
            CheckStr(gNames[i], Grade(gScores[i]), gExpect[i]);

        // --- 4. EstimateDays (10 классов + границы -1/0, 100/101, 500/501, 2000/2001 + срочность) ---
        Console.WriteLine("\n=== EstimateDays ===");
        string[] eNames =
        {
            "E1: -10, обычная", "E2: -1, обычная", "E3: -1, срочная",
            "E4: 0, обычная",   "E5: 50, обычная", "E6: 50, срочная",
            "E7: 100, обычная", "E8: 100, срочная","E9: 101, обычная", "E10: 101, срочная",
            "E11: 300, обычная","E12: 500, обычная","E13: 501, обычная","E14: 501, срочная",
            "E15: 1000, обычная","E16: 2000, обычная","E17: 2000, срочная",
            "E18: 2001, обычная","E19: 2001, срочная","E20: 2500, срочная"
        };
        int[]  eDist    = { -10,   -1,    -1,   0,     50,    50,   100,   100,  101,   101,  300,   500,   501,   501,  1000,  2000,  2000, 2001,  2001, 2500 };
        bool[] eExpress = { false, false, true, false, false, true, false, true, false, true, false, false, false, true, false, false, true, false, true, true };
        int[]  eExpect  = { -1,    -1,    -1,   1,     1,     1,    1,     1,    2,     1,    2,     2,     4,     2,    4,     4,     2,    7,     4,    4 };

        for (int i = 0; i < eNames.Length; i++)
            Check(eNames[i], EstimateDays(eDist[i], eExpress[i]), eExpect[i]);

        Console.WriteLine($"\nИТОГО проверок: {totalCount}, расхождений: {failCount}");
    }
}