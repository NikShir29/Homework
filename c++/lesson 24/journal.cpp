// Журнал остатков склада «Луч» — РЕЛИЗ 2 (починенный journal_broken.cpp)
#include <iostream>

int main()
{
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
    // Исправлено (саботаж): было i < n - 1 — терялась последняя запись rest[n - 1]
    // (для n = 5 пропадала «Запись 5: 11 ящ», а итог был 42 вместо 53). Стало i < n.
    for (int i = 0; i < n; i++)
    {
        std::cout << "Запись " << i + 1 << ": " << rest[i] << " ящ" << std::endl;
        sum = sum + rest[i];
    }
    std::cout << "ИТОГО: " << sum << " ящ" << std::endl;
    return 0;
}