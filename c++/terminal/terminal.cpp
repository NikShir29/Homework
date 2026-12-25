#include <iostream>

int main()
{
    std::cout << "=== Терминал кинозала ===" << std::endl;

    // --- модуль «пин»: вход кассира, до 3 попыток ---
    const int PIN = 2026;
    bool entered = false;

    for (int attempt = 1; attempt <= 3; attempt = attempt + 1)
    {
        std::cout << "ПИН-код (попытка " << attempt << " из 3): ";
        int pin;
        std::cin >> pin;

        if (pin == PIN)
        {
            entered = true;
            break; // успешный вход — досрочно выходим из цикла попыток
        }
        std::cout << "Неверно." << std::endl;
    }

    if (!entered)
    {
        std::cout << "Попытки кончились. Касса заблокирована." << std::endl;
        return 0;
    }
    std::cout << "Доступ открыт. Начинаем смену." << std::endl;

    // Переменные total и sold объявлены ДО цикла меню,
    // чтобы накапливать итоги за весь сеанс, а не только за последнюю команду.
    int total = 0;    // выручка сеанса, руб
    int sold = 0;     // продано мест
    bool work = true; // флаг выхода: пока true — меню продолжает работу

    // --- модуль «меню»: команды кассира до команды «0 - выход» ---
    do
    {
        std::cout << std::endl;
        std::cout << "1 - продажа билета" << std::endl;
        std::cout << "2 - план зала" << std::endl;
        std::cout << "3 - итоги сеанса" << std::endl;
        std::cout << "0 - выход" << std::endl;
        std::cout << "Команда: ";
        int cmd;
        std::cin >> cmd;

        switch (cmd)
        {
        case 1:
        {
            // Фигурные скобки у case создают локальную область видимости:
            // внутри объявляются переменные kind и price, без скобок компилятор C++
            // запрещает переход по другим веткам switch в обход их инициализации.
            // --- модуль «прайс»: тип билета и цена ---
            int kind;
            do
            {
                std::cout << "Типы билета: 1 - утренний (200 руб.), ";
                std::cout << "2 - дневной (350 руб.), 3 - вечерний (450 руб.): ";
                std::cin >> kind;
            } while (kind < 1 || kind > 3);

            int price = 0;
            if (kind == 1) price = 200;
            if (kind == 2) price = 350;
            if (kind == 3) price = 450;

            total = total + price;
            sold = sold + 1;
            std::cout << "Место продано: " << price << " руб." << std::endl;
            break;
        }
        case 2:
        {
            // Фигурные скобки у case 2 ограничивают область видимости счётчиков row и seat.
            // --- модуль «сетка»: план зала 5 рядов x 8 мест ---
            for (int row = 1; row <= 5; row = row + 1)
            {
                std::cout << "Ряд " << row << ": ";
                for (int seat = 1; seat <= 8; seat = seat + 1)
                {
                    std::cout << "O ";
                }
                std::cout << std::endl; // перевод строки после внутреннего цикла
            }
            break;
        }
        case 3:
            // --- итоги сеанса ---
            std::cout << "Продано мест: " << sold << ", выручка: "
                      << total << " руб." << std::endl;
            break;
        case 0:
            // Сбрасываем флаг выхода, чтобы цикл do-while завершился после switch.
            work = false;
            break;
        default:
            std::cout << "Нет такой команды" << std::endl;
            break;
        }
    } while (work);

    std::cout << "Смена закрыта. До встречи!" << std::endl;
    return 0;
}