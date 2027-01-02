// Исходный заказ (задания 4 и 5)
IItem[] order =
{
    new Bike(3),
    new ElectricBike(2),
    new Helmet()
};

Console.WriteLine("=== Исходный заказ ===");
PrintOrderWithRefund(order);

// Второй заказ для сдачи: ElectricBike(1) и Helmet
IItem[] secondOrder =
{
    new ElectricBike(1),
    new Helmet()
};

Console.WriteLine();
Console.WriteLine("=== Второй заказ ===");
PrintOrderWithRefund(secondOrder);

// Общая процедура печати чека и расчёта возврата
static void PrintOrderWithRefund(IItem[] order)
{
    int total = 0;
    foreach (IItem item in order)
    {
        int price = item.Price();
        Console.WriteLine($"{item.Title} — {price} руб.");
        total += price;
    }
    Console.WriteLine($"Итого — {total} руб.");

    int totalRefund = 0;
    foreach (IItem item in order)
    {
        if (item is IReturnable rent)
        {
            int refund = rent.Refund();
            Console.WriteLine($"Возврат за {item.Title} — {refund} руб.");
            totalRefund += refund;
        }
    }
    Console.WriteLine($"Всего к возврату — {totalRefund} руб.");
    Console.WriteLine($"Остаётся к оплате — {total - totalRefund} руб.");
}

// --- Интерфейсы и классы ---

interface IItem
{
    string Title { get; }
    int Price();
}

interface IReturnable : IItem
{
    int Refund();
}

class Helmet : IItem
{
    public string Title => "Шлем";

    public int Price() => 50;
}

class Bike : IReturnable
{
    private const int BaseRatePerHour = 120;
    protected readonly int hours;

    public Bike(int duration)
    {
        hours = duration;
    }

    public virtual string Title => "Велосипед";

    public virtual int Price() => hours * BaseRatePerHour;

    public int Refund()
    {
        if (hours <= 0)
            return 0;

        int fullPrice = Price();
        int firstHourPrice = fullPrice / hours;
        return fullPrice - firstHourPrice;
    }
}

class ElectricBike : Bike
{
    private const int ElectricSurchargePerHour = 40;

    public ElectricBike(int duration) : base(duration)
    {
    }

    public override string Title => "Электровелосипед";

    public override int Price() => base.Price() + hours * ElectricSurchargePerHour;
}