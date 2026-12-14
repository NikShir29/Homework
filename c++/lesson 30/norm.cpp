#include <iostream>

// Тип ответа функции isEnough — bool (логический: true или false).
// Оператор if проверяет это логическое значение напрямую: если функция вернула true, выполняется ветка if,
// если false — ветка else. При этом само значение true/false на экран не печатается.
bool isEnough(int boxes, int norm) {
    return boxes >= norm;
}

int main() {
    const int norm = 80;

    for (int i = 0; i < 3; ++i) {
        int boxes = 0;
        std::cout << "Остаток: ";
        std::cin >> boxes;

        if (isEnough(boxes, norm)) {
            std::cout << "Норма выполнена\n";
        } else {
            std::cout << "Мало: не хватает " << (norm - boxes) << '\n';
        }
    }

    return 0;
}