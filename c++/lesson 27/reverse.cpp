#include <iostream>

int main()
{
    const int N = 7;
    int stock[N] = {120, 90, 95, 60, 40, 75, 110};

    std::cout << "До реверса:" << std::endl;
    for (int i = 0; i < N; i++)
    {
        std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;
    }

    // Середина массива при N = 7 — это индекс 3 (День 4, значение 60).
    // Цикл со строгим условием left < right не трогает его, потому что при left == 3 и right == 3
    // условие становится ложным.
    // При нестрогом условии left <= right делается один лишний оборот — обмен stock[3] с самим собой:
    // результат не меняется, но это лишняя работа, поэтому условие оставляют строгим (left < right).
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

    std::cout << "После реверса:" << std::endl;
    for (int i = 0; i < N; i++)
    {
        std::cout << "День " << (i + 1) << ": " << stock[i] << std::endl;
    }

    return 0;
}