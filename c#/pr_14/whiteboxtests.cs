using System;

class Program
{
    static void Check(string name, int got, int expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось " + expected + ", получено " + got);
    }

    static void CheckStr(string name, string got, string expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось \"" + expected + "\", получено \"" + got + "\"");
    }

    // --- Исходный код трёх функций «как есть» (из задания) ---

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

    static void Main()
    {
        // --- Кейсы для CalcDelivery ---
        Console.WriteLine("=== CalcDelivery ===");
        string[] dNames =
        {
            "D1: вес -3, обычная",
            "D2: вес 0, обычная",
            "D3: вес 1, обычная",
            "D4: вес 5, обычная",
            "D5: вес 6, обычная",
            "D6: вес 6, срочная",
            "D7: вес 20, обычная",
            "D8: вес 21, обычная",
            "D9: вес 21, срочная"
        };
        int[]  dWeights = { -3,    0,     1,     5,     6,     6,    20,    21,    21 };
        bool[] dExpress = { false, false, false, false, false, true, false, false, true };
        int[]  dExpect  = { -1,    -1,    200,   200,   300,   600,  300,   550,   1100 };

        for (int i = 0; i < dNames.Length; i++)
            Check(dNames[i], CalcDelivery(dWeights[i], dExpress[i]), dExpect[i]);

        // --- Кейсы для CheckPassword ---
        Console.WriteLine("\n=== CheckPassword ===");
        string[] pNames =
        {
            "P1: null (аварийный вход)",
            "P2: пустая строка",
            "P3: длина 7 ('Ab1cdef')",
            "P4: длина 8, без цифры ('Abcdefgh')",
            "P5: длина 8, без заглавной ('abcdef1g')",
            "P6: заглавная в начале ('Abcdef1g')",
            "P7: заглавная в середине ('abcDef1g')",
            "P8: заглавная в конце ('abcdef1G')"
        };
        string[] pInputs =
        {
            null,
            "",
            "Ab1cdef",
            "Abcdefgh",
            "abcdef1g",
            "Abcdef1g",
            "abcDef1g",
            "abcdef1G"
        };
        string[] pExpect =
        {
            "Короткий пароль",
            "Короткий пароль",
            "Короткий пароль",
            "Нет цифры",
            "Нет заглавной буквы",
            "ОК",
            "ОК",
            "ОК"
        };

        for (int i = 0; i < pNames.Length; i++)
        {
            try
            {
                CheckStr(pNames[i], CheckPassword(pInputs[i]), pExpect[i]);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine(pNames[i] + ": АВАРИЙНОЕ ЗАВЕРШЕНИЕ (NullReferenceException при обращении к password.Length)");
            }
        }

        // --- Кейсы для Grade ---
        Console.WriteLine("\n=== Grade ===");
        string[] gNames =
        {
            "G1: score -1",
            "G2: score 0",
            "G3: score 49",
            "G4: score 50",
            "G5: score 69",
            "G6: score 70",
            "G7: score 84",
            "G8: score 85",
            "G9: score 86",
            "G10: score 100",
            "G11: score 101"
        };
        int[]    gScores = { -1,       0,   49,  50,  69,  70,  84,  85,  86,  100, 101 };
        string[] gExpect = { "Ошибка", "2", "2", "3", "3", "4", "4", "5", "5", "5", "Ошибка" };

        for (int i = 0; i < gNames.Length; i++)
            CheckStr(gNames[i], Grade(gScores[i]), gExpect[i]);
    }
}