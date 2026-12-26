#include <iostream>

int main()
{
    const int N = 5;
    int rest[N] = {12, 9, 14, 7, 11};
    for (int i = 0; i < N; i++)
    {
        // Исправлено: было rest[0] (фиксированный индекс всегда печатал 12), стало rest[i]
        std::cout << "День " << i + 1 << ": " << rest[i] << " ящ" << std::endl; // строка А
    }
    return 0;
}