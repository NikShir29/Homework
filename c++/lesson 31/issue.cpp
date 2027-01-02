#include <iomanip>
#include <iostream>

// Прогноз выдачи: оба параметра передаются по значению.
// Функция не меняет исходный остаток и возвращает будущий остаток либо -1 при отказе.
int preview(int stock, int count)
{
    if (count <= 0 || count > stock)
    {
        return -1;
    }
    return stock - count;
}

// Реальная выдача: изменяется только первый параметр stock (передача по ссылке int&).
// При отказе (rest < 0) функция завершается до присваивания в stock, поэтому прежний
// запас гарантированно сохраняется. Проверять if (rest) нельзя: 0 — это успешная выдача
// последней коробки, а -1 при приведении к bool даёт true.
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
    int stock = 18;
    int requests[5] = {4, 18, 19, 0, -3};

    std::cout << "Запрос   Прогноз   Запас после preview" << std::endl;
    for (int i = 0; i < 5; i++)
    {
        int rest = preview(stock, requests[i]);
        std::cout << std::setw(6) << requests[i]
                  << std::setw(10) << rest
                  << std::setw(22) << stock << std::endl;
    }

    std::cout << std::endl;
    std::cout << "Проверка issue (старт 18):" << std::endl;
    int testOrders[3] = {4, 14, 1};
    for (int i = 0; i < 3; i++)
    {
        bool ok = issue(stock, testOrders[i]);
        std::cout << testOrders[i] << " " << (ok ? "OK" : "NO") << " " << stock << std::endl;
    }

    return 0;
}