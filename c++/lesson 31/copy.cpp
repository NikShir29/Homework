#include <iomanip>
#include <iostream>

// Итоговая версия с передачей по ссылке (int& stock).
// Изменяется первый параметр stock (ссылка на переменную boxes из main).
// Второй параметр count передаётся по значению — его копия нужна только для расчёта.
//
// При передаче по значению (void demo(int stock, int count)):
// - функция меняет только локальную копию, поэтому в main остаётся 18 после обоих вызовов.
// При передаче по ссылке (void demo(int& stock, int count)):
// - функция меняет саму переменную boxes из main: 18 -> 14 -> 10.
void demo(int& stock, int count)
{
    stock -= count;
    std::cout << std::setw(14) << stock;
}

int main()
{
    int boxes = 18;

    std::cout << "Вызов   Внутри   В main" << std::endl;
    for (int call = 1; call <= 2; call++)
    {
        std::cout << call;
        demo(boxes, 4);
        std::cout << std::setw(9) << boxes << std::endl;
    }

    return 0;
}