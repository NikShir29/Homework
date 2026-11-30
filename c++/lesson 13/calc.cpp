#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int a, b;
    char op;
    std::cout << "Введите пример (например, 7 * 6): ";
    std::cin >> a >> op >> b;

    switch (op) {
        case '+':
            std::cout << a << " + " << b << " = " << (a + b) << std::endl;
            break;
        case '-':
            std::cout << a << " - " << b << " = " << (a - b) << std::endl;
            break;
        case '*':
            std::cout << a << " * " << b << " = " << (a * b) << std::endl;
            break;
        case '/':
            // Проверка нуля внутри case, чтобы она не срабатывала для операций +, -, *
            if (b == 0) {
                std::cout << "Ошибка: деление на ноль" << std::endl;
            } else {
                std::cout << a << " / " << b << " = " << (a / b) 
                          << " (остаток " << (a % b) << ")" << std::endl;
            }
            break;
        case '%':
            std::cout << a << " % " << b << " = " << (a % b) << std::endl;
            break;
        default:
            std::cout << "Операция " << op << " не поддерживается" << std::endl;
    }

    /* 
     * Объяснение: Проверку делителя на ноль нельзя выносить за пределы switch.
     * Если написать if (b == 0) до switch, то программа выдаст "Ошибка: деление на ноль" 
     * даже при попытке сложения (например, 5 + 0), что логически неверно. 
     * Проверка должна срабатывать только при выборе операции '/'.
     */
    return 0;
}