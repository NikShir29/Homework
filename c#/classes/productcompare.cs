// Задание 5. Сравнение товаров
Product tea = new Product();
tea.Name = "Чай";
tea.Price = 180;
tea.Stock = 25;

Product coffee = new Product();
coffee.Name = "Кофе";
coffee.Price = 450;

// Один параметр other, потому что второй (текущий) товар — это сам объект,
// на котором вызван метод (tea при tea.IsCheaper(coffee)).
// Метод видит поле Price товара other, потому что Price — поле класса Product (и оно public).
Console.WriteLine(tea.IsCheaper(coffee).ToString().ToLower());    // true — чай дешевле кофе
Console.WriteLine(coffee.IsCheaper(tea).ToString().ToLower());    // false — кофе не дешевле чая

class Product
{
    public string Name = "";
    public int Price;
    public int Stock;

    public bool IsCheaper(Product other)
    {
        return Price < other.Price;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {Price} руб, на складе {Stock} шт");
    }
}