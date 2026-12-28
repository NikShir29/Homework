#include <iostream>

int main()
{
    const int DAYS = 4;
    int load[DAYS] = {300, 350, 290, 363}; // тест 2 (короткая неделя) -> 325.75
    // Для теста 1: const int DAYS = 7; int load[DAYS] = {320, 410, 270, 380, 300, 350, 280}; -> 330

    int total = 0;
    for (int i = 0; i < DAYS; i++)
    {
        total += load[i];
    }

    // Саботаж 2: без static_cast<double> выполняется целочисленное деление 1303 / 4 = 325.
    // Теряется дробная часть 0.75 (три четверти паллеты); компилятор молчит, потому что
    // деление int / int в C++ законно и молча отбрасывает остаток (усечение к нулю).
    // Если написать static_cast<double>(total / DAYS), дробная часть 0.75 также успеет
    // отрезаться ещё внутри скобок, до приведения к double, и результат всё равно станет 325.
    double avg = static_cast<double>(total) / DAYS;
    std::cout << "Средняя загрузка: " << avg << std::endl;
    return 0;
}