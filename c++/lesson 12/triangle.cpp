#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int a, b, c;
    std::cout << "Введите три стороны: ";
    std::cin >> a >> b >> c;

    // Все стороны больше нуля И каждая сумма двух сторон больше третьей
    bool exists = (a > 0 && b > 0 && c > 0) && 
                  (a + b > c) && 
                  (a + c > b) && 
                  (b + c > a);

    std::cout << "Стороны " << a << " " << b << " " << c << ": треугольник " 
              << (exists ? "существует" : "не существует") << std::endl;

    return 0;
}