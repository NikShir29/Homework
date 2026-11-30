#include <iostream>
#include <windows.h>

int main() {
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int d, m, y;
    std::cout << "Введите день, месяц и год: ";
    std::cin >> d >> m >> y;

    bool valid = true;
    std::string error_msg = "";

    // Проверки без return, просто меняем флаг
    if (m < 1 || m > 12) {
        valid = false;
        error_msg = "Ошибка: месяц от 1 до 12";
    } else if (d < 1) {
        valid = false;
        error_msg = "Ошибка: день от 1 и больше";
    } else {
        int max_days = 31;
        if (m == 4 || m == 6 || m == 9 || m == 11) {
            max_days = 30;
        } else if (m == 2) {
            bool leap = (y % 4 == 0 && y % 100 != 0) || (y % 400 == 0);
            max_days = leap ? 29 : 28;
        }

        if (d > max_days) {
            valid = false;
            error_msg = "Ошибка: в месяце " + std::to_string(m) + " не больше " + std::to_string(max_days) + " дней";
        }
    }

    // Единый вывод в конце
    if (valid) {
        std::cout << "Дата " << d << "." << m << "." << y << " корректна" << std::endl;
    } else {
        std::cout << error_msg << std::endl;
    }

    /*
     * Сравнение версий:
     * Версия с флагом (valid) выглядит тяжелее и требует вложенных условий (else). 
     * Версия с ранними отказами (return) читается сверху вниз, как список требований: 
     * если что-то не так — сразу вышли. Поэтому, когда причин для отказа много и у каждой 
     * свой текст, ранние отказы удобнее и чище.
     */
    return 0;
}