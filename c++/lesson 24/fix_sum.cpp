#include <iostream>

int main()
{
    const int N = 5;
    int rest[N] = {12, 9, 14, 7, 11};
    int sum = 0;
    // Исправлено: было int i = 1 (пропускался первый элемент rest[0] = 12, сумма была 41), стало int i = 0
    for (int i = 0; i < N; i++) // строка А
    {
        sum = sum + rest[i];
    }
    std::cout << "За смену: " << sum << " ящ" << std::endl;
    return 0;
}