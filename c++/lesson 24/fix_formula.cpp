#include <iostream>

int main()
{
    const int N = 5;
    int plan[N];
    for (int i = 0; i < N; i++)
    {
        // Исправлено: было i * 10 (индекс 0..4 принят за номер 1..5, поэтому начиналось с 0), стало (i + 1) * 10
        plan[i] = (i + 1) * 10; // строка А
    }
    for (int i = 0; i < N; i++)
    {
        std::cout << "План " << i + 1 << ": " << plan[i] << " ящ" << std::endl;
    }
    return 0;
}