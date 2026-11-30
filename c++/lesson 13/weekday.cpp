#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int day;
    std::cout << "Введите номер дня недели (1-7): ";
    std::cin >> day;

    switch (day) {
        case 1: std::cout << "Понедельник" << std::endl; break;
        case 2: std::cout << "Вторник" << std::endl; break;
        case 3: std::cout << "Среда" << std::endl; break;
        case 4: std::cout << "Четверг" << std::endl; break;
        case 5: std::cout << "Пятница" << std::endl; break;
        case 6: std::cout << "Суббота" << std::endl; break;
        case 7: std::cout << "Воскресенье" << std::endl; break;
        default: std::cout << "Нет такого дня" << std::endl;
    }

    return 0;
}