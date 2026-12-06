-- =========================================================================
-- ПР22. Контрольная точка: смена в прокате
-- =========================================================================
PRAGMA foreign_keys = ON; -- Включаем проверку внешних ключей!

-- [ШАГ 0] Подготовка базовых таблиц и данных (как после ПР21)
DROP TABLE IF EXISTS payments_archive;
DROP TABLE IF EXISTS rentals_archive;
DROP TABLE IF EXISTS payments;
DROP TABLE IF EXISTS rentals;
DROP TABLE IF EXISTS tools;
DROP TABLE IF EXISTS clients;

CREATE TABLE clients (id INTEGER PRIMARY KEY, name TEXT, phone TEXT);
CREATE TABLE tools (id INTEGER PRIMARY KEY, name TEXT, price_per_day REAL);
CREATE TABLE rentals (id INTEGER PRIMARY KEY, client_id INTEGER REFERENCES clients(id), tool_id INTEGER REFERENCES tools(id), rent_date TEXT, return_date TEXT, deposit REAL);
CREATE TABLE payments (id INTEGER PRIMARY KEY, rental_id INTEGER REFERENCES rentals(id), amount REAL, method TEXT);

INSERT INTO clients VALUES 
  (1, 'Абрамов Пётр', '123'), 
  (2, 'Ковалёва Мария', NULL), 
  (3, 'Смирнов Игорь', '456'); -- У Смирнова не будет выдач (для приказа 4)

INSERT INTO tools VALUES 
  (1, 'Дрель', 150), (2, 'Шуруповёрт', 120), 
  (3, 'Перфоратор', 250), (4, 'Пила', 80), (5, 'Молоток', 60);

-- 5 выдач: 1, 3, 5 - закрытые; 2, 4 - на руках
INSERT INTO rentals VALUES 
  (1, 1, 1, '2026-11-02', '2026-11-05', 500),
  (2, 2, 2, '2026-11-03', NULL, 400),
  (3, 2, 3, '2026-11-04', '2026-11-06', 100),
  (4, 1, 4, '2026-11-06', NULL, 800),
  (5, 2, 5, '2026-11-07', '2026-11-09', 150);

-- 3 платежа: 2 из них по закрытым выдачам
INSERT INTO payments VALUES 
  (1, 1, 500, 'карта'), 
  (2, 3, 100, 'наличные'), 
  (3, 2, 400, 'карта');

-- =========================================================================
-- ЧАСТЬ 1. Приказ: открыть архив выдач
-- =========================================================================
CREATE TABLE rentals_archive (
  id          INTEGER PRIMARY KEY,
  client_id   INTEGER NOT NULL,
  tool_id     INTEGER NOT NULL,
  rent_date   TEXT NOT NULL,
  return_date TEXT NOT NULL,   -- В архиве пустых возвратов нет!
  deposit     INTEGER NOT NULL
);

INSERT INTO rentals_archive (id, client_id, tool_id, rent_date, return_date, deposit)
SELECT id, client_id, tool_id, rent_date, return_date, deposit
FROM rentals
WHERE return_date IS NOT NULL;

-- Проверка "Архив открыт": числа должны совпасть
SELECT COUNT(*) FROM rentals WHERE return_date IS NOT NULL; -- Ожидание: 3
SELECT COUNT(*) FROM rentals_archive;                       -- Ожидание: 3

-- =========================================================================
-- ЧАСТЬ 2. Приказ: добавить колонку и заполнить по правилу
-- =========================================================================
ALTER TABLE tools ADD COLUMN qty INTEGER NOT NULL DEFAULT 1;

-- Шаг 1: смотрим, кого коснется правило (цена >= 150)
SELECT id, name, price_per_day FROM tools WHERE price_per_day >= 150;

-- Шаг 2: обновляем
UPDATE tools SET qty = 2 WHERE price_per_day >= 150;

-- Проверка: changes() показывает, сколько строк обновлено
SELECT changes(); -- Ожидание: 2

SELECT id, name, qty FROM tools ORDER BY id;

-- =========================================================================
-- ЧАСТЬ 3. Приказ: отчёты к планёрке
-- =========================================================================
-- Отчёт 1: Поступления по способам оплаты
SELECT method, COUNT(*) AS count, ROUND(SUM(amount), 2) AS total
FROM payments GROUP BY method ORDER BY total DESC;

-- Отчёт 2: Топ-3 по залогу
SELECT t.name, r.deposit FROM rentals r
JOIN tools t ON r.tool_id = t.id
ORDER BY r.deposit DESC LIMIT 3;

-- Отчёт 3: Кто не оставил телефон
SELECT id, name FROM clients WHERE phone IS NULL;

-- Отчёт 4: Свой отчёт (Инструменты с 2+ выдачами)
SELECT t.name, COUNT(*) AS rental_count FROM rentals r
JOIN tools t ON r.tool_id = t.id
GROUP BY t.id, t.name HAVING COUNT(*) >= 2;

-- =========================================================================
-- ЧАСТЬ 4. Приказ: убрать закрытое — с гарантией отката
-- =========================================================================
-- 1. Попытка-репетиция (ОЖИДАЕТСЯ ОШИБКА ИЗ-ЗА FOREIGN KEY)
BEGIN;
DELETE FROM rentals WHERE return_date IS NOT NULL; 
-- ОШИБКА: FOREIGN KEY constraint failed (т.к. на эти выдачи ссылаются payments)
ROLLBACK;

-- 2. Маршрут, который пройдет
BEGIN;
-- 2.1 Архив платежей закрытых выдач
CREATE TABLE payments_archive (
  id INTEGER PRIMARY KEY, rental_id INTEGER NOT NULL, amount REAL NOT NULL, method TEXT NOT NULL
);
INSERT INTO payments_archive (id, rental_id, amount, method)
SELECT p.id, p.rental_id, p.amount, p.method
FROM payments p JOIN rentals r ON p.rental_id = r.id
WHERE r.return_date IS NOT NULL;

-- 2.2 Удаление детей (платежей)
DELETE FROM payments WHERE rental_id IN (SELECT id FROM rentals_archive);

-- 2.3 Удаление родителей (выдач)
DELETE FROM rentals WHERE return_date IS NOT NULL;
COMMIT;

-- 3. Контроль после COMMIT (4 COUNT)
SELECT COUNT(*) FROM rentals;            -- 2 (только "на руках")
SELECT COUNT(*) FROM rentals_archive;    -- 3 (все закрытые)
SELECT COUNT(*) FROM payments;           -- 1 (платеж выдачи "на руках")
SELECT COUNT(*) FROM payments_archive;   -- 2 (их платежи в архиве)

-- 4. Проба на прочность (клиенты)
-- Попытка удалить клиента с живой выдачей (ОЖИДАЕТСЯ ОШИБКА)
DELETE FROM clients WHERE id = 1;
-- ОШИБКА: FOREIGN KEY constraint failed

-- Удаление клиента без выдач (Успешно)
DELETE FROM clients WHERE id = 3;
SELECT COUNT(*) FROM clients; -- Ожидание: 2

-- =========================================================================
-- ЧАСТЬ 5. Приказ: закрыть смену (Итоговая секция проверок)
-- =========================================================================
SELECT 'rentals' AS tbl, COUNT(*) FROM rentals
UNION ALL SELECT 'rentals_archive', COUNT(*) FROM rentals_archive
UNION ALL SELECT 'payments', COUNT(*) FROM payments
UNION ALL SELECT 'payments_archive', COUNT(*) FROM payments_archive;