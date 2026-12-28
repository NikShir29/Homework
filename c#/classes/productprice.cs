// Задание 4. Цена с проверкой
Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

tea.SetPrice(-50);
tea.SetPrice(250000);
tea.SetPrice(220);
tea.Show();

// Проверка должна жить внутри метода SetPrice, а не в коде программы перед вызовом:
// в реальной программе мест изменения цены много, и если проверять её снаружи,
// правило придётся дублировать в каждом месте (и легко забыть в одном из них).
// Внутри класса проверка написана один раз и гарантирует, что недопустимая цена не запишется в объект.

class Product
{
    public string Name = "";
    public int Price;
    public int Stock;

    public void SetPrice(int newPrice)
    {
        if (newPrice <= 0 || newPrice > 100000)
        {
            Console.WriteLine("Цена должна быть от 1 до 100000 руб");
            return;
        }
        Price = newPrice;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}