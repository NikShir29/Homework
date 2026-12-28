#include <iostream>

int main()
{
    const int N = 5;
    int stock[N] = {120, 90, 95, 60, 40};

    std::cout << "Исходный журнал:" << std::endl;
    for (int i = 0; i < N; i++)
        std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;

    // Циклический сдвиг влево на один день:
    // Запоминать уходящий элемент stock[0] в temp можно ТОЛЬКО до цикла:
    // уже на первой итерации (i = 0) строка stock[0] = stock[1] затрёт старое значение 120 значением 90,
    // и если сохранить temp после цикла, в конец массива попадёт 90 вместо 120.
    int temp = stock[0];
    for (int i = 0; i <= N - 2; i++)
        stock[i] = stock[i + 1];
    stock[N - 1] = temp;

    std::cout << "После сдвига влево:" << std::endl;
    for (int i = 0; i < N; i++)
        std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;

    // Циклический сдвиг вправо на один день (обход со свободной стороны — справа налево):
    temp = stock[N - 1];
    for (int i = N - 1; i >= 1; i--)
        stock[i] = stock[i - 1];
    stock[0] = temp;

    std::cout << "После сдвига вправо:" << std::endl;
    for (int i = 0; i < N; i++)
        std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;

    return 0;
}