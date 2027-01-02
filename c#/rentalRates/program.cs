// 1. Две версии одной поездки
Trip original = new Trip(25, 4);
// Присваивание struct создаёт независимую копию значений (значимый тип),
// поэтому изменение draft.Minutes не затрагивает original (25 4 и 40 4).
// При замене struct на class обе переменные ссылались бы на один объект в куче,
// и оба вывода показали бы 40 4.
Trip draft = original;
draft.Minutes = 40;

Console.WriteLine("=== 1. Копирование Trip (struct) ===");
Console.WriteLine($"{original.Minutes} {original.Km}"); // 25 4
Console.WriteLine($"{draft.Minutes} {draft.Km}");       // 40 4

// 2. Передача по значению
Trip extended = Extend(original, 15);
Console.WriteLine();
Console.WriteLine("=== 2. Передача по значению ===");
Console.WriteLine($"Исходная: {original.Minutes} {original.Km}");   // 25 4
Console.WriteLine($"Продлённая: {extended.Minutes} {extended.Km}"); // 40 4

// 3. Два тарифа через делегат Fare
Fare fare = ByTime;
Console.WriteLine();
Console.WriteLine("=== 3. Два тарифа ===");
Console.WriteLine($"По времени (25 мин, 4 км): {fare(original)}");
fare = ByDistance;
Console.WriteLine($"По пути (25 мин, 4 км): {fare(original)}");

Trip[] trips =
{
    new Trip(25, 4),
    new Trip(10, 8),
    new Trip(20, 3),
    new Trip(30, 0)
};

Console.WriteLine();
Console.WriteLine($"{"Минуты",6} {"Километры",10} {"По времени",11} {"По пути",8}");
foreach (Trip t in trips)
{
    int timePrice = ByTime(t);
    int distPrice = ByDistance(t);
    string note = timePrice == distPrice ? "  Одинаково" : "";
    Console.WriteLine($"{t.Minutes,6} {t.Km,10} {timePrice,11} {distPrice,8}{note}");
}

// 4. Выбор предложения
Console.WriteLine();
Console.WriteLine("=== 4. Выбор предложения ===");
int sumTimeDist = 0;
int sumTimeDistReversed = 0;
int sumTimeFixed = 0;

foreach (Trip t in trips)
{
    int best1 = Best(t, ByTime, ByDistance);
    int best2 = Best(t, ByDistance, ByTime);
    int best3 = Best(t, ByTime, Fixed);

    sumTimeDist += best1;
    sumTimeDistReversed += best2;
    sumTimeFixed += best3;
    Console.WriteLine($"({t.Minutes,2}, {t.Km}): ByTime/ByDistance = {best1,2}, ByTime/Fixed = {best3,2}");
}

Console.WriteLine($"Сумма (ByTime, ByDistance): {sumTimeDist}");         // 260
Console.WriteLine($"Сумма (ByDistance, ByTime): {sumTimeDistReversed}"); // 260
Console.WriteLine($"Сумма (ByTime, Fixed):      {sumTimeFixed}");        // 265

// 5. Два получателя уведомлений
Console.WriteLine();
Console.WriteLine("=== 5. Уведомления ===");
int finalPrice = Best(original, ByTime, ByDistance);

Action<string>? notify = null;
notify += Manager;
notify += Log;
notify?.Invoke($"К оплате {finalPrice}");

notify -= Log;
notify?.Invoke("Оплачено");

// --- Методы и делегат ---

static Trip Extend(Trip t, int minutes)
{
    t.Minutes += minutes;
    return t;
}

static int ByTime(Trip t) => t.Minutes * 4;

static int ByDistance(Trip t) => 50 + t.Km * 10;

static int Fixed(Trip t) => 75;

static int Best(Trip t, Fare first, Fare second)
{
    int a = first(t);
    int b = second(t);
    return a < b ? a : b;
}

static void Manager(string message) => Console.WriteLine($"Менеджер | {message}");

static void Log(string message) => Console.WriteLine($"Журнал | {message}");

// Делегат Fare задаёт действие: расчёт целочисленной стоимости поездки по данным Trip.
delegate int Fare(Trip t);