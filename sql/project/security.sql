PRAGMA foreign_keys = ON;

-- 1. ЩИТ ОГРАНИЧЕНИЙ (попытки сломать базу — реальные отказы SQLite):
INSERT INTO services (title, category, base_price) VALUES ('Тест', 'ПО', -100);
-- Ошибка: CHECK constraint failed: base_price > 0

INSERT INTO clients (full_name, phone) VALUES ('Дубль', '+7-916-234-11-01');
-- Ошибка: UNIQUE constraint failed: clients.phone

DELETE FROM devices WHERE id = 1;
-- Ошибка: FOREIGN KEY constraint failed (сработал ON DELETE RESTRICT)

-- 2. УСПЕШНАЯ ТРАНЗАКЦИЯ ИЗ ДВУХ ШАГОВ (выдача заказа №11 + фиксация оплаты):
BEGIN;
UPDATE orders
SET status = 'выдан', completed_at = '2026-12-14', final_price = 3200
WHERE id = 11;
INSERT INTO payments (order_id, paid_at, amount, method)
VALUES (11, '2026-12-14', 3200, 'карта');
COMMIT;
-- Итог: заказ 11 -> ('выдан', 3200), записей в payments -> 11.

-- 3. СОРВАННАЯ ТРАНЗАКЦИЯ (второй шаг ломается ограничением, затем ROLLBACK):
SELECT id, status, completed_at FROM orders WHERE id = 12; -- До: (12, 'готов', NULL)
SELECT COUNT(*) FROM payments;                              -- До: 11

BEGIN;
UPDATE orders
SET status = 'выдан', completed_at = '2026-12-14', final_price = 2500
WHERE id = 12;
INSERT INTO payments (order_id, paid_at, amount, method)
VALUES (12, '2026-12-14', -500, 'карта');
-- Ошибка шага 2: CHECK constraint failed: amount > 0
ROLLBACK;

SELECT id, status, completed_at FROM orders WHERE id = 12; -- После: (12, 'готов', NULL)
SELECT COUNT(*) FROM payments;                              -- После: 11
-- Значения до и после попарно равны: целостность сохранена.


-- Показ COMMIT и изоляции:
-- В окне 1:
BEGIN;
UPDATE orders SET status = 'выдан', completed_at = '2026-12-14', final_price = 3200 WHERE id = 11;
INSERT INTO payments (order_id, paid_at, amount, method) VALUES (11, '2026-12-14', 3200, 'карта');
-- В окне 2 (до COMMIT): 
SELECT status FROM orders WHERE id = 11;

-- В окне 1: 
COMMIT;

--В окне 2 (после COMMIT): 
SELECT status FROM orders WHERE id = 11;

--Показ ROLLBACK:
--В окне 1:
BEGIN;
UPDATE orders SET status = 'выдан', completed_at = '2026-12-14', final_price = 2500 WHERE id = 12;
INSERT INTO payments (order_id, paid_at, amount, method) VALUES (12, '2026-12-14', -500, 'карта');
--Второй шаг падает с CHECK constraint failed: amount > 0.

--Выполните ROLLBACK; и проверьте: 
SELECT status FROM orders WHERE id = 12;