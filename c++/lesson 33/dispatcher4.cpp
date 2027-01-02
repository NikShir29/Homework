#include <iostream>

// Перегрузка 1: печать одного значения остатка.
// При вызове show(a[idx]) компилятор выбирает эту версию, так как передан один аргумент типа int.
void show(int value)
{
    std::cout << "Stock " << value << std::endl;
}

// Перегрузка 2: печать массива (только для чтения) и его длины.
// При вызове show(a, 4) компилятор выбирает эту версию по двум аргументам (const int[], int).
// При n == 0 цикл не выполняется и ячейки не печатаются.
void show(const int a[], int n)
{
    for (int i = 0; i < n; i++)
    {
        std::cout << (i + 1) << " " << a[i] << std::endl;
    }
}

// Подсчёт ячеек строго ниже порога limit.
// Если третий аргумент пропущен (например, countLow(a, 4)), компилятор
// подставляет значение по умолчанию limit = 5.
int countLow(const int a[], int n, int limit = 5)
{
    int count = 0;
    for (int i = 0; i < n; i++)
    {
        if (a[i] < limit)
        {
            count++;
        }
    }
    return count;
}

// Индекс первой ячейки строго ниже порога limit (либо -1, если такой нет).
// Использует тот же стандартный порог limit = 5, что и countLow.
int firstLow(const int a[], int n, int limit = 5)
{
    for (int i = 0; i < n; i++)
    {
        if (a[i] < limit)
        {
            return i;
        }
    }
    return -1;
}

int main()
{
    const int N = 4;
    int a[N];
    for (int i = 0; i < N; i++)
    {
        if (!(std::cin >> a[i]))
        {
            return 0;
        }
    }

    int limit;
    if (!(std::cin >> limit))
    {
        return 0;
    }

    show(a, N);

    // Вызов без третьего аргумента: подставляется limit = 5.
    int defaultCount = countLow(a, N);
    // Вызов с явным пользовательским порогом.
    int customCount = countLow(a, N, limit);

    std::cout << "Стандарт: " << defaultCount << std::endl;
    std::cout << "Свой: " << customCount << std::endl;

    int idx = firstLow(a, N, limit);
    if (idx >= 0)
    {
        show(a[idx]);
    }
    else
    {
        std::cout << "NONE" << std::endl;
    }

    return 0;
}