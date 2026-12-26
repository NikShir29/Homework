#include <iostream>

int main()
{
    // При переходе на семидневную смену с константой N меняется ровно одно место —
    // значение N (с 5 на 7) и список инициализации массива, а оба цикла подстраиваются автоматически.
    const int N = 5;
    int rest[N] = {12, 9, 14, 7, 11};

    for (int i = 0; i < N; i++)
    {
        std::cout << "День " << i + 1 << ": " << rest[i] << " ящ" << std::endl;
    }

    int sum = 0;
    for (int i = 0; i < N; i++)
    {
        sum = sum + rest[i];
    }
    std::cout << "ЗА СМЕНУ: " << sum << " ящ" << std::endl;
    return 0;
}