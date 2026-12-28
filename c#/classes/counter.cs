// Задание 2. Счётчик
Counter counter = new Counter();
counter.Increase(5);
counter.Increase(3);
Console.WriteLine(counter.Value); // 8

counter.Reset();
Console.WriteLine(counter.Value); // 0

// Оба вызова Increase(5) и Increase(3) накопились в одном и том же объекте counter,
// потому что оба обращались к одному полю Value этого экземпляра (0 -> 5 -> 8).
// После вызова Reset() поле Value того же объекта было перезаписано значением 0,
// поэтому повторный вывод напечатал 0.

class Counter
{
    public int Value;

    public void Increase(int step)
    {
        Value = Value + step;
    }

    public void Reset()
    {
        Value = 0;
    }
}