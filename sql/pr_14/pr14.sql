-- =========================================================================
-- ПР14. Сортировка, фильтрация и поиск данных
-- =========================================================================

-- ШАГ 0. Подготовка базы (создаем таблицы и данные для тестов)
DROP TABLE IF EXISTS rentals;
DROP TABLE IF EXISTS tools;
DROP TABLE IF EXISTS clients;

CREATE TABLE clients (id INTEGER PRIMARY KEY, name TEXT NOT NULL, phone TEXT);
CREATE TABLE tools (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE, category TEXT NOT NULL, price_per_day REAL NOT NULL);
CREATE TABLE rentals (id INTEGER PRIMARY KEY, client_id INTEGER NOT NULL, tool_id INTEGER NOT NULL, rent_date TEXT NOT NULL, return_date TEXT, deposit REAL NOT NULL);

-- Данные клиентов (Пётр с буквой ё!)
INSERT INTO clients (id, name, phone) VALUES
  (1, 'Иванов Пётр', '+7 912 000-11-22'), 
  (2, 'Смирнова Анна', NULL),
  (3, 'Кузнецов Пётр', '+7 913 111-22-33'), 
  (4, 'Орлова Мария', '+7 914 222-33-44'), 
  (5, 'Волков Игорь', NULL);

-- Данные инструментов
INSERT INTO tools (id, name, category, price_per_day) VALUES
  (1, 'Дрель ударная', 'Электроинструмент', 350), (2, 'Шуруповёрт', 'Электроинструмент', 280),
  (3, 'Перфоратор', 'Электроинструмент', 420), (4, 'Молоток', 'Ручной инструмент', 90),
  (5, 'Стамеска', 'Ручной инструмент', 60), (6, 'Рубанок', 'Ручной инструмент', 120),
  (7, 'Уровень лазерный', 'Измерение', 240), (8, 'Рулетка', 'Измерение', 40);

-- Данные выдач (есть пустые return_date, есть одинаковые залоги)
INSERT INTO rentals (id, client_id, tool_id, rent_date, return_date, deposit) VALUES
  (1, 1, 1, '2026-10-05', '2026-10-09', 1000), (2, 2, 4, '2026-10-12', '2026-10-14', 300),
  (3, 3, 3, '2026-10-18', '2026-10-25', 1200), (4, 1, 6, '2026-10-20', '2026-10-27', 400),
  (5, 4, 2, '2026-11-02', NULL, 800),         (6, 5, 7, '2026-11-05', NULL, 600),
  (7, 2, 8, '2026-11-08', '2026-11-10', 150), (8, 3, 1, '2026-11-12', NULL, 1000);

-- =========================================================================
-- ЧАСТЬ 1. Сортировка
-- =========================================================================
-- 1.1. Топ-3 самых дорогих инструмента (сортировка по убыванию цены)
SELECT name, price_per_day FROM tools ORDER BY price_per_day DESC LIMIT 3;

-- 1.2. Сначала категория по алфавиту, внутри категории — от дорогих к дешёвым
SELECT category, name, price_per_day FROM tools ORDER BY category, price_per_day DESC;

-- 1.3. Третья страница по два инструмента (пропустить 4, показать 2)
SELECT name, price_per_day FROM tools ORDER BY price_per_day DESC LIMIT 2 OFFSET 4;

-- 1.4. Пустые возвраты (NULL) в начале списка (при возрастании)
SELECT id, tool_id, rent_date, return_date FROM rentals ORDER BY return_date;

-- 1.5. Задание: список выдач по убыванию залога, при равном залоге — по дате выдачи
SELECT id, deposit, rent_date FROM rentals ORDER BY deposit DESC, rent_date ASC;

-- =========================================================================
-- ЧАСТЬ 2. Фильтрация
-- =========================================================================
-- 2.1. Диапазон (BETWEEN)
SELECT name, price_per_day FROM tools WHERE price_per_day BETWEEN 60 AND 500 ORDER BY price_per_day;

-- 2.2. Список (IN)
SELECT * FROM rentals WHERE client_id IN (1, 2, 3);

-- 2.3. Пустота (IS NULL)
SELECT * FROM rentals WHERE return_date IS NULL;

-- 2.4. Ловушка: так пустоту НЕ находят (вернет 0 строк)
SELECT COUNT(*) FROM rentals WHERE return_date = NULL;

-- 2.5. Приоритет AND и OR (со скобками) -> (Клиент 1 или 2) И (Не возвращено)
SELECT * FROM rentals WHERE (client_id = 1 OR client_id = 2) AND return_date IS NULL;

-- 2.6. Без скобок -> Клиент 1 ИЛИ (Клиент 2 И Не возвращено). Результат отличается!
SELECT * FROM rentals WHERE client_id = 1 OR client_id = 2 AND return_date IS NULL;

-- 2.7. Задание: диапазон дат выдач за ноябрь (текстовое сравнение ГГГГ-ММ-ДД)
SELECT * FROM rentals WHERE rent_date BETWEEN '2026-11-01' AND '2026-11-30';

-- 2.8. Задание: инструменты двух категорий
SELECT * FROM tools WHERE category IN ('Электроинструмент', 'Измерение');

-- 2.9. Задание: клиенты без телефона
SELECT * FROM clients WHERE phone IS NULL;

-- =========================================================================
-- ЧАСТЬ 3. Поиск по тексту (LIKE)
-- =========================================================================
-- 3.1. Начинается с «Дрел»
SELECT name FROM tools WHERE name LIKE 'Дрел%';

-- 3.2. Содержит «олоток» в любом месте
SELECT name FROM tools WHERE name LIKE '%олоток%';

-- 3.3. Проверка регистра (в SQLite кириллица чувствительна к регистру в LIKE)
SELECT name FROM tools WHERE name LIKE '%Молоток%';
SELECT name FROM tools WHERE name LIKE '%молоток%'; -- Вернет пусто (в SQLite)

-- 3.4. Проблема буквы ё (Петр не найдет Пётр)
SELECT * FROM clients WHERE name LIKE '%Петр%'; -- Найдет Кузнецов Пётр? Нет. (Вернет пусто)
SELECT * FROM clients WHERE name LIKE '%Пет_р%'; -- Найдет Иванов Пётр (через _)

-- 3.5. Задание: инструменты для работы с деревом
SELECT name, category FROM tools WHERE name LIKE '%Рубанок%' OR name LIKE '%Стамеска%' OR category LIKE '%Ручной%';

-- =========================================================================
-- ЧАСТЬ 4. Поиск по нескольким полям
-- =========================================================================
-- 4.1. AND-поиск: дорого и давно (залог от 1000 и выдано до ноября)
SELECT * FROM rentals WHERE deposit >= 1000 AND rent_date < '2026-11-01';

-- 4.2. OR-поиск: всё, что касается инструмента 5 ИЛИ клиента 3
SELECT * FROM rentals WHERE tool_id = 5 OR client_id = 3;

-- 4.3. Двухшаговый поиск (Шаг 1: найти ID клиента по имени)
SELECT id, name FROM clients WHERE name LIKE '%Мария%'; -- id = 4

-- 4.4. Двухшаговый поиск (Шаг 2: найти выдачи по ID)
SELECT * FROM rentals WHERE client_id = 4;

-- 4.5. Задание со скобками: невозвращённые, клиента 1 или 4, залог >= 500
SELECT * FROM rentals WHERE return_date IS NULL AND (client_id = 1 OR client_id = 4) AND deposit >= 500;

-- =========================================================================
-- ЧАСТЬ 5. Инвентаризация: 10 запросов
-- =========================================================================
-- 1. Сортировка по двум колонкам (категория, затем цена)
SELECT category, name, price_per_day FROM tools ORDER BY category ASC, price_per_day DESC;
-- 2. Сортировка с LIMIT/OFFSET (3-я страница по 2 записи)
SELECT * FROM tools ORDER BY id LIMIT 2 OFFSET 4;
-- 3. Сортировка с NULL (сначала пустые возвраты)
SELECT * FROM rentals ORDER BY return_date ASC;

-- 4. Фильтр BETWEEN (цены от 100 до 300)
SELECT * FROM tools WHERE price_per_day BETWEEN 100 AND 300;
-- 5. Фильтр IN (выдачи клиентов 2 и 5)
SELECT * FROM rentals WHERE client_id IN (2, 5);
-- 6. Фильтр IS NULL (клиенты без телефона)
SELECT * FROM clients WHERE phone IS NULL;

-- 7. Поиск по тексту с проверкой регистра (в SQLite 'Дрель' != 'дрель')
SELECT * FROM tools WHERE name LIKE '%Дрель%';
-- 8. Поиск по тексту с '_' (найдет 'Рулетка' и 'Рубанок' по шаблону 'Ру_')
SELECT * FROM tools WHERE name LIKE 'Ру_%';

-- 9. Составной поиск: (категория Электро ИЛИ цена > 200) И залог < 1000
SELECT * FROM tools WHERE (category = 'Электроинструмент' OR price_per_day > 200) AND price_per_day < 1000;
-- 10. Двухшаговый поиск: найти ID инструмента по имени, затем выдачи
SELECT id FROM tools WHERE name LIKE '%Дрель%'; -- Шаг 1 (id=1)
SELECT * FROM rentals WHERE tool_id = 1;        -- Шаг 2