#include <iostream>

int main()
{
    const int DAYS = 7;                                 // дней в неделе наблюдения
    int stock[DAYS] = {120, 90, 95, 60, 40, 75, 110};   // общий массив остатков по дням
    bool work = true;                                   // флаг продолжения смены

    std::cout << "=== Диспетчер склада ===" << std::endl;

    do
    {
        std::cout << std::endl;
        std::cout << "1 - журнал остатков" << std::endl;
        std::cout << "2 - заполнение недели" << std::endl;
        std::cout << "3 - пик недели" << std::endl;
        std::cout << "4 - статистика" << std::endl;
        std::cout << "5 - сдвиг недели" << std::endl;
        std::cout << "0 - выход" << std::endl;
        std::cout << "Команда: ";
        int cmd;
        std::cin >> cmd;

        switch (cmd)
        {
        case 1:
        {
            // --- модуль journal: печать журнала остатков ---
            std::cout << "=== Журнал остатков ===" << std::endl;
            for (int i = 0; i < DAYS; i = i + 1)
            {
                std::cout << "День " << i + 1 << ": " << stock[i] << std::endl;
            }
            break;
        }
        case 2:
        {
            // --- модуль fill: новая неделя с клавиатуры ---
            std::cout << "Введите 7 остатков:" << std::endl;
            for (int i = 0; i < DAYS; i = i + 1)
            {
                std::cout << "День " << i + 1 << ": ";
                std::cin >> stock[i];
            }
            break;
        }
        case 3:
        {
            // --- модуль peak: максимальный остаток и его день ---
            int best = stock[0]; // текущий рекорд — первый день
            int bestDay = 1;     // его номер для человека
            for (int i = 1; i < DAYS; i = i + 1)
            {
                if (stock[i] > best)
                {
                    best = stock[i];
                    bestDay = i + 1;
                }
            }
            std::cout << "Пик: " << best << " (день " << bestDay << ")" << std::endl;
            break;
        }
        case 4:
        {
            // --- модуль stats: сумма, среднее, дни ниже нормы ---
            // Накопители объявлены внутри ветки, чтобы каждый вызов считал строго с нуля.
            const int NORM = 80; // норма остатка, ящиков
            int sum = 0;         // накопитель суммы
            int low = 0;         // дней ниже нормы
            for (int i = 0; i < DAYS; i = i + 1)
            {
                sum = sum + stock[i];
                if (stock[i] < NORM)
                {
                    low = low + 1;
                }
            }
            double avg = sum * 1.0 / DAYS;
            std::cout << "Сумма: " << sum << std::endl;
            std::cout << "Среднее: " << avg << std::endl;
            std::cout << "Дней ниже нормы: " << low << std::endl;
            break;
        }
        case 5:
        {
            // --- модуль shift: сдвиг недели на один день ---
            // Цикл идёт до DAYS - 1, чтобы не читать за границей массива.
            int first = stock[0]; // первый день уходит в конец
            for (int i = 0; i < DAYS - 1; i = i + 1)
            {
                stock[i] = stock[i + 1]; // каждый день съезжает влево
            }
            stock[DAYS - 1] = first;
            std::cout << "Неделя сдвинута на один день." << std::endl;
            break;
        }
        case 0:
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