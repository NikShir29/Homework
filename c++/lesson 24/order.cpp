#include <iostream>

int main()
{
    const int NORM = 10; // норма остатка, ящ
    int n;
    int rest[10];
    std::cout << "Сколько записей внести (1-10): ";
    std::cin >> n;

    // проход 1: заполнение
    for (int i = 0; i < n; i++)
    {
        std::cout << "Остаток записи " << i + 1 << ": ";
        std::cin >> rest[i];
    }

    // проход 2: печать и итог
    int sum = 0;
    for (int i = 0; i < n; i++)
    {
        std::cout << "Запись " << i + 1 << ": " << rest[i] << " ящ" << std::endl;
        sum = sum + rest[i];
    }
    std::cout << "ИТОГО: " << sum << " ящ" << std::endl;

    // проход 3: поиск минимума
    // Начальный кандидат на минимум — rest[0], а не 0 и не 1000:
    // реальный элемент массива всегда лежит в диапазоне данных.
    // Если взять кандидатом 0, то на втором тесте (10, 10, 4) ни одно число не меньше 0,
    // и программа ошибочно напечатает «МИНИМУМ: 0 ящ» и «ДОЗАКАЗ: 10 ящ» вместо 4 и 6.
    int minVal = rest[0];
    int minIdx = 0;
    for (int i = 1; i < n; i++)
    {
        if (rest[i] < minVal)
        {
            minVal = rest[i];
            minIdx = i;
        }
    }

    int reorder = NORM - minVal;
    if (reorder < 0) reorder = 0;
    std::cout << "МИНИМУМ: " << minVal << " ящ (запись " << minIdx + 1 << ")" << std::endl;
    std::cout << "ДОЗАКАЗ: " << reorder << " ящ" << std::endl;
    return 0;
}