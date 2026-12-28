#include <iostream>

int main()
{
    const int N = 7;
    int stock[N] = {120, 90, 95, 60, 40, 75, 110};
    bool work = true;

    std::cout << "=== Диспетчер склада ===" << std::endl;

    do
    {
        std::cout << std::endl;
        std::cout << "1 - журнал 2 - новый день 3 - развернуть 4 - неделя со дня k 0 - выход" << std::endl;
        std::cout << "Команда: ";
        int cmd;
        std::cin >> cmd;

        switch (cmd)
        {
        case 1:
        {
            for (int i = 0; i < N; i++)
            {
                std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;
            }
            break;
        }
        case 2:
        {
            // У команды 2 нет temp, потому что это сдвиг ОКНА: самый старый день (stock[0])
            // намеренно уходит и больше не нужен, а освободившееся место stock[N - 1]
            // сразу заполняется новым вводом с клавиатуры.
            for (int i = 0; i <= N - 2; i++)
            {
                stock[i] = stock[i + 1];
            }
            std::cout << "Остаток нового дня: ";
            std::cin >> stock[N - 1];
            break;
        }
        case 3:
        {
            // У команды 3 без temp не обойтись: мы меняем две существующие ячейки местами,
            // и если записать stock[right] прямо в stock[left], старое значение stock[left] потеряется.
            int left = 0;
            int right = N - 1;
            while (left < right)
            {
                int temp = stock[left];
                stock[left] = stock[right];
                stock[right] = temp;
                left++;
                right--;
            }
            break;
        }
        case 4:
        {
            int day;
            std::cout << "С какого дня показать неделю (1-7): ";
            std::cin >> day;

            // Проверка дня стоит ДО цикла сдвигов: если убрать её и ввести неверный день (например, 8),
            // программа всё равно прокрутит журнал на k = 7 лишних шагов (а для 9 — испортит порядок),
            // нарушив требование оставлять журнал нетронутым при ошибке ввода.
            if (day < 1 || day > N)
            {
                std::cout << "Нет такого дня" << std::endl;
                break;
            }

            int k = day - 1;
            for (int step = 0; step < k; step++)
            {
                int temp = stock[0];
                for (int i = 0; i <= N - 2; i++)
                {
                    stock[i] = stock[i + 1];
                }
                stock[N - 1] = temp;
            }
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

    std::cout << "Смена закрыта" << std::endl;
    return 0;
}