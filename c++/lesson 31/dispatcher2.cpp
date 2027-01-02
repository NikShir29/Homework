#include <iostream>

// Прогноз выдачи: stock и count передаются по значению, исходный запас не меняется.
int preview(int stock, int count)
{
    if (count <= 0 || count > stock)
    {
        return -1;
    }
    return stock - count;
}

// Реальная выдача: изменяется только первый параметр stock (int& — по ссылке).
// При отказе (rest < 0) срабатывает ранний возврат false до записи в stock,
// поэтому прежний запас сохраняется без изменений.
bool issue(int& stock, int count)
{
    int rest = preview(stock, count);
    if (rest < 0)
    {
        return false;
    }
    stock = rest;
    return true;
}

int main()
{
    int stock;
    if (!(std::cin >> stock))
    {
        return 0;
    }

    int initial = stock;
    int issued = 0;

    for (int i = 0; i < 5; i++)
    {
        int count;
        std::cin >> count;

        if (issue(stock, count))
        {
            issued += count;
            std::cout << count << " OK " << stock << std::endl;
        }
        else
        {
            std::cout << count << " NO " << stock << std::endl;
        }
    }

    // Проверка сохранности товара: выдано + осталось = начальный остаток.
    std::cout << issued << " + " << stock << " = " << initial << std::endl;

    return 0;
}