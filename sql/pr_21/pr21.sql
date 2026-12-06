-- =========================================================================
-- ПР21. Ограничения поля, проверка ввода, числа и даты
-- =========================================================================

-- [ШАГ 0] Подготовка родительской таблицы для внешнего ключа
DROP TABLE IF EXISTS payments;
DROP TABLE IF EXISTS reviews;
DROP TABLE IF EXISTS rentals;

CREATE TABLE rentals (id INTEGER PRIMARY KEY, rent_date TEXT);
INSERT INTO rentals (id, rent_date) VALUES (1, '2026-11-02'), (2, '2026-11-03'), (3, '2026-11-04'), (4, '2026-11-05'), (5, '2026-11-06');

-- =========================================================================
-- ЧАСТЬ 1. Задание значений и ограничений
-- =========================================================================
CREATE TABLE payments (
  id        INTEGER PRIMARY KEY,
  rental_id INTEGER NOT NULL REFERENCES rentals(id),  -- NOT NULL
  amount    REAL    NOT NULL CHECK (amount > 0),      -- CHECK (диапазон) + NOT NULL
  method    TEXT    NOT NULL CHECK (method IN ('наличные', 'карта', 'перевод')), -- CHECK (список)
  receipt   TEXT    UNIQUE,                           -- UNIQUE (допускает много NULL)
  paid_at   TEXT    NOT NULL DEFAULT (date('now'))    -- DEFAULT (дата)
);

-- Заполнение (3 корректные строки)
INSERT INTO payments (rental_id, amount, method, receipt) VALUES (1, 500, 'карта', 'ЧК-0001');
-- Во второй строке не передаем paid_at, сработает DEFAULT
INSERT INTO payments (rental_id, amount, method) VALUES (3, 100, 'наличные');
-- В третьей строке передаем NULL в UNIQUE-поле (это разрешено)
INSERT INTO payments (rental_id, amount, method, receipt) VALUES (2, 400, 'карта', NULL);

-- =========================================================================
-- ЧАСТЬ 2. Проверка введённого значения: попытки нарушения
-- =========================================================================
-- (Раскомментируйте любую строку, чтобы увидеть ошибку в SQLite)

-- 1. Отсутствует NOT NULL поле (amount)
-- INSERT INTO payments (rental_id, method) VALUES (2, 'наличные');
-- Ошибка: IntegrityError: NOT NULL constraint failed: payments.amount

-- 2. Явный NULL в NOT NULL поле
-- INSERT INTO payments (rental_id, amount, method) VALUES (2, NULL, 'наличные');
-- Ошибка: IntegrityError: NOT NULL constraint failed: payments.amount

-- 3. Нарушение CHECK (диапазон: отрицательная сумма)
-- INSERT INTO payments (rental_id, amount, method, receipt) VALUES (4, -400, 'наличные', 'ЧК-0004');
-- Ошибка: IntegrityError: CHECK constraint failed: amount > 0

-- 4. Нарушение CHECK (список: способ не из списка)
-- INSERT INTO payments (rental_id, amount, method) VALUES (4, 300, 'бартер');
-- Ошибка: IntegrityError: CHECK constraint failed: method IN ('наличные', 'карта', 'перевод')

-- 5. Нарушение UNIQUE (дубликат чека)
-- INSERT INTO payments (rental_id, amount, method, receipt) VALUES (4, 300, 'перевод', 'ЧК-0001');
-- Ошибка: IntegrityError: UNIQUE constraint failed: payments.receipt

-- 6. Нарушение CHECK при UPDATE
-- UPDATE payments SET method = 'бартер' WHERE id = 1;
-- Ошибка: IntegrityError: CHECK constraint failed: method IN ('наличные', 'карта', 'перевод')

-- =========================================================================
-- ЧАСТЬ 3. Добавить и снять ограничение (ALTER TABLE)
-- =========================================================================
-- Добавляем колонку с ограничениями
ALTER TABLE payments ADD COLUMN tip REAL NOT NULL DEFAULT 0 CHECK (tip >= 0);
SELECT id, amount, tip FROM payments;

-- Удаляем колонку (SQLite 3.35+)
ALTER TABLE payments DROP COLUMN tip;

-- Попытка добавить ограничение к существующей колонке
-- ALTER TABLE payments ADD CONSTRAINT chk_amount CHECK (amount <= 100000);
-- Ошибка SQLite: OperationalError: near "CONSTRAINT": syntax error

-- Снятие ограничения в SQLite (пересоздание таблицы без CHECK amount > 0)
DROP TABLE IF EXISTS payments_new;
CREATE TABLE payments_new (
  id        INTEGER PRIMARY KEY,
  rental_id INTEGER NOT NULL REFERENCES rentals(id),
  amount    REAL    NOT NULL, -- убрали CHECK (amount > 0)
  method    TEXT    NOT NULL CHECK (method IN ('наличные', 'карта', 'перевод')),
  receipt   TEXT    UNIQUE,
  paid_at   TEXT    NOT NULL DEFAULT (date('now'))
);
INSERT INTO payments_new SELECT * FROM payments;
DROP TABLE payments;
ALTER TABLE payments_new RENAME TO payments;

-- Проверяем, что ограничение снято (теперь отрицательная сумма проходит)
-- INSERT INTO payments (rental_id, amount, method) VALUES (5, -50, 'перевод');

-- =========================================================================
-- ЧАСТЬ 4. Отображение чисел
-- =========================================================================
SELECT 10 / 3;      -- Результат: 3 (целочисленное деление)
SELECT 10.0 / 3;    -- Результат: 3.3333333333333335 (дробное)

SELECT AVG(amount) FROM payments;             -- 333.3333333333333
SELECT ROUND(AVG(amount), 2) FROM payments;   -- 333.33

SELECT CAST(400.9 AS INTEGER);                -- 400 (дробная часть отброшена)
SELECT printf('%.2f', 500.0);                 -- 500.00 (форматирование)

-- =========================================================================
-- ЧАСТЬ 5. Отображение дат
-- =========================================================================
-- Формат ДД.ММ.ГГГГ
SELECT id, rent_date, strftime('%d.%m.%Y', rent_date) AS formatted_date FROM rentals ORDER BY id;

-- Арифметика дат (срок в днях)
SELECT id, rent_date, julianday('2026-11-06') - julianday(rent_date) AS days FROM rentals WHERE id = 1;

-- Ловушка со сравнением дат
SELECT COUNT(*) FROM rentals WHERE rent_date >= '2026-11-05'; -- 2 (правильно)
SELECT COUNT(*) FROM rentals WHERE rent_date >= '05.11.2026'; -- 5 (ловушка: строки сравниваются посимвольно)

-- =========================================================================
-- ЧАСТЬ 6. Сборка: ограничения на своей базе (таблица reviews)
-- =========================================================================
CREATE TABLE reviews (
  id         INTEGER PRIMARY KEY,
  rental_id  INTEGER NOT NULL REFERENCES rentals(id), -- NOT NULL
  rating     INTEGER NOT NULL CHECK (rating BETWEEN 1 AND 5), -- CHECK диапазон
  comment    TEXT    UNIQUE,                          -- UNIQUE
  status     TEXT    NOT NULL CHECK (status IN ('опубликован', 'скрыт')), -- CHECK список
  created_at TEXT    NOT NULL DEFAULT (date('now'))   -- DEFAULT
);

-- Заполнение
INSERT INTO reviews (rental_id, rating, comment, status) VALUES (1, 5, 'Отличный инструмент', 'опубликован');
-- Без DEFAULT (сработает created_at)
INSERT INTO reviews (rental_id, rating, comment, status) VALUES (2, 4, 'Хорошо', 'опубликован');
-- С NULL в UNIQUE
INSERT INTO reviews (rental_id, rating, comment, status) VALUES (3, 3, NULL, 'скрыт');

-- Попытки нарушения (раскомментируйте для проверки)
-- INSERT INTO reviews (rental_id, rating, comment, status) VALUES (4, 6, 'Супер', 'опубликован'); -- CHECK rating
-- INSERT INTO reviews (rental_id, rating, comment, status) VALUES (4, 5, 'Супер', 'удален'); -- CHECK status
-- INSERT INTO reviews (rental_id, rating, comment, status) VALUES (4, 5, 'Отличный инструмент', 'опубликован'); -- UNIQUE comment

-- Секция вывода
SELECT id, rating, ROUND(rating * 10.5, 2) AS calc_value, strftime('%d.%m.%Y', created_at) AS date_ru FROM reviews;