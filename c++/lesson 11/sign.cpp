#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int num;
    std::cout << "Введите целое число: ";
    std::cin >> num;

    if (num > 0) {
        std::cout << "Число " << num << " — положительное" << std::endl;
    } else if (num < 0) {
        std::cout << "Число " << num << " — отрицательное" << std::endl;
    } else {
        std::cout << "Число " << num << " — ноль" << std::endl;
    }

    return 0;
}