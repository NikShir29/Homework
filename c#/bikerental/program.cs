// Задание 1. Обычный велосипед
Rental bike = new Rental();
Console.WriteLine(bike.Cost(3));   // 360
Console.WriteLine(bike.Cost(0));   // 0
Console.WriteLine(bike.Cost(-2));  // 0
Console.WriteLine(bike.Cost(1));   // 120

// Задание 2. Прокат со шлемом
Console.WriteLine(bike.Cost(3, true));   // 410
Console.WriteLine(bike.Cost(3, false));  // 360
Console.WriteLine(bike.Cost(0, true));   // 0
Console.WriteLine(bike.Cost(2, true));   // 290

// Задание 3. Электрический велосипед
Rental eBike = new ElectricRental();
Console.WriteLine(eBike.Cost(3));         // 480
Console.WriteLine(eBike.Cost(3, true));   // 530
Console.WriteLine(eBike.Cost(-1));        // 0
Console.WriteLine(eBike.Cost(-1, true));  // 0

// Сравнение тарифов в цикле
Console.WriteLine();
Rental[] rentals = { bike, eBike };
int[] durations = { -1, 0, 1, 3 };

Console.WriteLine($"{"Часы",5} {"Обычный",10} {"Со шлемом",11} {"Электро",10} {"Со шлемом",11}");
foreach (int hours in durations)
{
    Console.WriteLine(
        $"{hours,5} {rentals[0].Cost(hours),10} {rentals[0].Cost(hours, true),11} {rentals[1].Cost(hours),10} {rentals[1].Cost(hours, true),11}");
}

// Задание 4. Сумма двух заказов
Console.WriteLine();
Receipt first = new Receipt(bike.Cost(3, true));
Receipt second = new Receipt(eBike.Cost(1));
Receipt total = first + second;

Console.WriteLine($"Первый чек  {first.Amount,5}");
Console.WriteLine($"Второй чек  {second.Amount,5}");
Console.WriteLine($"Общая сумма {total.Amount,5}");

// --- Классы ---

public class Rental
{
    private const int BaseRatePerHour = 120;
    private const int HelmetFee = 50;

    public virtual int Cost(int hours)
    {
        if (hours <= 0)
            return 0;

        return hours * BaseRatePerHour;
    }

    public int Cost(int hours, bool helmet)
    {
        if (hours <= 0)
            return 0;

        return Cost(hours) + (helmet ? HelmetFee : 0);
    }
}

public class ElectricRental : Rental
{
    private const int ElectricSurchargePerHour = 40;

    public override int Cost(int hours)
    {
        if (hours <= 0)
            return 0;

        return base.Cost(hours) + hours * ElectricSurchargePerHour;
    }
}

public class Receipt
{
    public int Amount { get; }

    public Receipt(int amount)
    {
        Amount = amount;
    }

    public static Receipt operator +(Receipt a, Receipt b)
    {
        return new Receipt(a.Amount + b.Amount);
    }
}