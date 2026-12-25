#include <iostream>

int main()
{
    int n;
    std::cout << "Введите число: ";
    std::cin >> n;

    int sum = 0;
    int count = 0; // счётчик цифр в числе

    while (n > 0)
    {
        sum += n % 10; // прибавляем последнюю цифру числа
        n /= 10;       // отбрасываем последнюю цифру
        count++;       // увеличиваем счётчик обработанных цифр
    }

    std::cout << "Сумма цифр: " << sum << std::endl;
    std::cout << "Цифр: " << count << std::endl;
    return 0;
}