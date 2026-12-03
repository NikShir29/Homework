-- =========================================================================
-- ПР18. Создание рабочих и системных окон. Элементы управления.
-- =========================================================================

-- [ШАГ 0] ПОДГОТОВКА БАЗЫ
DROP TABLE IF EXISTS tools;
DROP TABLE IF EXISTS categories;

-- Создаем таблицу без внешнего ключа (как в начале части 3)
CREATE TABLE tools (
  id            INTEGER PRIMARY KEY,
  name          TEXT NOT NULL,
  category      TEXT NOT NULL,
  price_per_day REAL NOT NULL
);

INSERT INTO tools (id, name, category, price_per_day) VALUES
  (1, 'Перфоратор',      'электроинструмент', 250),
  (2, 'Дрель ударная',   'электроинструмент', 150),
  (3, 'Шуруповёрт',      'электроинструмент', 120),
  (4, 'Пила',            'ручной инструмент', 80),
  (5, 'Молоток',         'ручной инструмент', 60);

-- =========================================================================
-- ЧАСТЬ 1. Рабочие окна: три экрана клиента
-- =========================================================================
-- «Обозреватель объектов» одним запросом (что лежит в базе)
SELECT name, type FROM sqlite_master WHERE type IN ('table', 'view') ORDER BY name;

-- Что покажет сетка результатов: инструменты от дорогих к дешёвым
SELECT name, price_per_day FROM tools ORDER BY price_per_day DESC;

-- =========================================================================
-- ЧАСТЬ 2. «Поле ввода»: параметр запроса
-- =========================================================================
-- В SQLite параметры задаются через .parameter в CLI или через bindings в коде.
-- Для демонстрации используем замену, но в реальном приложении это :min_price.
-- Запрос: SELECT name, price_per_day FROM tools WHERE price_per_day >= :min_price
-- При min_price = 120: Перфоратор, Дрель, Шуруповёрт.
-- При min_price = 80: + Пила.

-- =========================================================================
-- ЧАСТЬ 3. «Выпадающий список»: справочник и внешний ключ
-- =========================================================================
-- Шаг 1. Создаем справочник категорий
CREATE TABLE categories (
  id   INTEGER PRIMARY KEY,
  name TEXT NOT NULL UNIQUE
);
INSERT INTO categories (name) SELECT DISTINCT category FROM tools ORDER BY category;

-- Шаг 2. Доказываем, что контроля пока нет (опечатка проходит)
INSERT INTO tools (id, name, category, price_per_day) VALUES (6, 'Ножовка', 'электроинструментт', 90);
-- Удаляем строку с опечаткой
DELETE FROM tools WHERE id = 6; 

-- Шаг 3. Миграция: пересоздаем таблицу с внешним ключом (SQLite)
PRAGMA foreign_keys = OFF;
BEGIN;
CREATE TABLE tools_new (
  id            INTEGER PRIMARY KEY,
  name          TEXT NOT NULL,
  category_id   INTEGER NOT NULL REFERENCES categories(id),
  price_per_day REAL NOT NULL
);
INSERT INTO tools_new (id, name, category_id, price_per_day)
SELECT t.id, t.name, c.id, t.price_per_day
FROM tools t JOIN categories c ON c.name = t.category;
DROP TABLE tools;
ALTER TABLE tools_new RENAME TO tools;
COMMIT;
PRAGMA foreign_keys = ON;

-- Шаг 4. Проверка контроля
-- Эта строка вызовет ошибку: FOREIGN KEY constraint failed (категории с id=3 нет)
-- INSERT INTO tools (id, name, category_id, price_per_day) VALUES (7, 'Гаечный ключ', 3, 90);

-- Эта строка пройдет (категория 2 существует)
INSERT INTO tools (id, name, category_id, price_per_day) VALUES (7, 'Гаечный ключ', 2, 90);

-- Проверка удаления используемого пункта (вызовет ошибку FOREIGN KEY constraint failed)
-- DELETE FROM categories WHERE id = 1;

-- Экран с расшифровкой (соединение)
SELECT t.name, c.name AS category, t.price_per_day
FROM tools t JOIN categories c ON t.category_id = c.id
ORDER BY t.price_per_day DESC;

-- =========================================================================
-- ЧАСТЬ 4. Системные окна: подключение, импорт и экспорт
-- =========================================================================
-- Собираем дамп «руками» через quote()
SELECT 'INSERT INTO tools VALUES (' || id || ', ' || quote(name)
       || ', ' || category_id || ', ' || quote(price_per_day) || ');'
FROM tools ORDER BY id;

-- Сверка перед экспортом
SELECT COUNT(*), SUM(price_per_day) FROM tools;

-- =========================================================================
-- ЧАСТЬ 5. Сборка: экран вашей базы
-- =========================================================================
-- Вид-экран: соединение рабочей таблицы со справочником
CREATE VIEW v_tools_full AS
SELECT t.id, t.name, c.name AS category, t.price_per_day
FROM tools t JOIN categories c ON t.category_id = c.id;

-- Параметризованный запрос поверх вида
-- (В реальном коде: WHERE price_per_day >= :min_price)
SELECT name, price_per_day FROM v_tools_full 
WHERE price_per_day >= 100 -- Допустим, параметр = 100
ORDER BY price_per_day DESC;