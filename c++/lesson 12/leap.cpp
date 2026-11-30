#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int year;
    std::cout << "Введите год: ";
    std::cin >> year;

    // Формула високосного года: (делится на 4 И НЕ делится на 100) ИЛИ (делится на 400)
    bool leap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);

    std::cout << "Проверка: " << leap << std::endl;
    std::cout << year << " — " << (leap ? "високосный" : "не високосный") << std::endl;

    return 0;
}