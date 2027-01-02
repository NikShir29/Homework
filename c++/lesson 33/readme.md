# Занятие 33. Практика. Перегрузка функций и параметры по умолчанию (`dispatcher4.cpp`)

Рабочий файл `dispatcher4.cpp` реализует две перегрузки `show` и функции `countLow` / `firstLow` с параметром по умолчанию `int limit = 5`. Компиляция с флагами `g++ -std=c++17 -Wall -Wextra` проходит без ошибок и предупреждений.

## Сборка и запуск

```bash
g++ -std=c++17 -Wall -Wextra dispatcher4.cpp -o dispatcher4 && ./dispatcher4
```

## Фактический вывод четырёх запусков `dispatcher4.cpp`

### Запуск 1 (`8 4 5 0 4`)
```text
1 8
2 4
3 5
4 0
Стандарт: 2
Свой: 1
Stock 0
```

### Запуск 2 (`8 4 5 0 0`)
```text
1 8
2 4
3 5
4 0
Стандарт: 2
Свой: 0
NONE
```

### Запуск 3 (`5 5 5 5 6`)
```text
1 5
2 5
3 5
4 5
Стандарт: 0
Свой: 4
Stock 5
```

### Запуск 4 (`5 5 5 5 5`)
```text
1 5
2 5
3 5
4 5
Стандарт: 0
Свой: 0
NONE
```

## Дополнительные проверки этапов 1–2

- `a = {0, 4, 5, 8}`:
  - `show(a[2])` → `Stock 5`
  - `show(a, 4)` → `1 0`, `2 4`, `3 5`, `4 8`
  - `show(a, 2)` → `1 0`, `2 4`
  - `show(a, 0)` → пустой вывод (ячейки не печатаются)
- Таблица `countLow` / `firstLow` на `{0, 4, 5, 8}`:
  - порог пропущен: `2`, первый индекс `0`
  - `0`: `0`, `-1`
  - `4`: `1`, `0`
  - `5`: `2`, `0`
  - `8`: `3`, `0`
  - `9`: `4`, `0`
- Ряд `{8, 8, 5, 4}` при стандартном пороге: `count = 1`, `idx = 3`, `Stock 4`.

## Выбор перегрузки и параметр по умолчанию

- **Для одного вызова `show`:** компилятор выбирает перегрузку по числу и типам аргументов. `show(a[idx])` вызывает `void show(int value)` (печатает `Stock <value>`), а `show(a, 4)` вызывает `void show(const int a[], int n)` (печатает пронумерованный ряд).
- **Для вызова `countLow(a, 4)`:** третий аргумент пропущен, поэтому компилятор автоматически подставляет значение по умолчанию `limit = 5` из объявления `int countLow(const int a[], int n, int limit = 5)`.

## Эксперимент с конфликтом объявлений (`conflict.cpp`)

При добавлении второй функции `int countLow(const int a[], int n)` рядом с `int countLow(const int a[], int n, int limit = 5)` вызов `countLow(a, 4)` становится неоднозначным.

Сообщение компилятора (`g++ -std=c++17 -Wall -Wextra`):

```text
conflict.cpp: In function ‘int main()’:
conflict.cpp:12:26: error: call of overloaded ‘countLow(int [4], int)’ is ambiguous
   12 |     std::cout << countLow(a, 4) << std::endl;
      |                  ~~~~~~~~^~~~~~
conflict.cpp:2:5: note: candidate: ‘int countLow(const int*, int, int)’
    2 | int countLow(const int a[], int n, int limit = 5) {
      |     ^~~~~~~~
conflict.cpp:7:5: note: candidate: ‘int countLow(const int*, int)’
    7 | int countLow(const int a[], int n) {
      |     ^~~~~~~~
```

Оба объявления одинаково подходят под вызов с двумя аргументами:
1. `int countLow(const int a[], int n, int limit = 5)` — недостающий порог `5` берётся из параметра по умолчанию.
2. `int countLow(const int a[], int n)` — совпадает по числу параметров напрямую.

В итоговом `dispatcher4.cpp` конфликтующее объявление отсутствует, программа собирается чисто.
