PRAGMA foreign_keys = ON;

-- 1. Цепочка из 3 таблиц через JOIN (clients -> devices -> orders):
-- Какие клиенты и с какими устройствами обращались в ноябре 2026 года?
SELECT c.full_name, d.device_type, d.brand_model, o.status, o.created_at
FROM clients c
JOIN devices d ON d.client_id = c.id
JOIN orders  o ON o.device_id = d.id
WHERE o.created_at BETWEEN '2026-11-01' AND '2026-11-30'
ORDER BY o.created_at;

-- 2. Второй запрос с JOIN:
-- Какие устройства сейчас не выданы и какая услуга по ним заказана?
SELECT o.id AS order_id, d.brand_model, s.title AS service_title, o.status, o.created_at
FROM orders o
JOIN devices  d ON o.device_id  = d.id
JOIN services s ON o.service_id = s.id
WHERE o.status <> 'выдан'
ORDER BY o.created_at;

-- 3. GROUP BY + агрегат:
-- Сколько платежей и на какую сумму прошло по каждому способу оплаты?
SELECT method, COUNT(*) AS payments_cnt, SUM(amount) AS total_amount
FROM payments
GROUP BY method
ORDER BY total_amount DESC;

-- 4. GROUP BY + HAVING:
-- Какие услуги среди выданных заказов выполнялись не менее 2 раз, и какой средний чек?
-- Разница WHERE и HAVING: WHERE отбирает строки ДО группировки (только status = 'выдан'),
-- а HAVING фильтрует уже собранные группы по агрегату (COUNT >= 2).
SELECT s.title, COUNT(o.id) AS done_cnt, ROUND(AVG(o.final_price), 2) AS avg_price
FROM orders o
JOIN services s ON o.service_id = s.id
WHERE o.status = 'выдан'
GROUP BY s.id, s.title
HAVING COUNT(o.id) >= 2;

-- 5. Сортировка по двум колонкам + поиск по части текста (LIKE):
-- Найти заказы, связанные с питанием или батареей, отсортированные по статусу и дате.
SELECT id, status, created_at, notes
FROM orders
WHERE notes LIKE '%питани%' OR notes LIKE '%батаре%' OR notes LIKE '%АКБ%'
ORDER BY status ASC, created_at DESC;

-- 6. CTE (подзапрос через WITH):
-- Какие заказы оказались дороже среднего чека по сервису?
WITH avg_order AS (
    SELECT AVG(final_price) AS avg_price
    FROM orders
    WHERE final_price IS NOT NULL
)
SELECT
    o.id AS order_id,
    s.title,
    o.final_price,
    ROUND((SELECT avg_price FROM avg_order), 2) AS service_avg
FROM orders o
JOIN services s ON o.service_id = s.id
WHERE o.final_price > (SELECT avg_price FROM avg_order)
ORDER BY o.final_price DESC;

-- 7. Вид-меню и вид-форма:
SELECT * FROM v_active_orders;
SELECT * FROM v_revenue_by_service;
SELECT * FROM v_public_orders LIMIT 5;

-- 8. Индекс под частый запрос (фильтр по статусу и дате) + EXPLAIN QUERY PLAN:
DROP INDEX IF EXISTS idx_orders_status_date;

EXPLAIN QUERY PLAN
SELECT id, device_id, created_at
FROM orders
WHERE status = 'в работе' AND created_at >= '2026-12-01';
-- Вывод ДО: SCAN orders

CREATE INDEX idx_orders_status_date ON orders(status, created_at);

EXPLAIN QUERY PLAN
SELECT id, device_id, created_at
FROM orders
WHERE status = 'в работе' AND created_at >= '2026-12-01';
-- Вывод ПОСЛЕ: SEARCH orders USING INDEX idx_orders_status_date (status=? AND created_at>?)

-- 9. Массовый UPDATE по правилу двух шагов (скидка 10% на готовые заказы):
SELECT id, status, final_price FROM orders WHERE status = 'готов' AND final_price IS NOT NULL;
UPDATE orders
SET final_price = CAST(ROUND(final_price * 0.9) AS INTEGER)
WHERE status = 'готов' AND final_price IS NOT NULL;

-- 10. Массовый DELETE по правилу двух шагов (чистка октябрьского архива в резервной копии):
SELECT id, status, created_at FROM orders_backup WHERE status = 'выдан' AND created_at < '2026-11-01';
DELETE FROM orders_backup WHERE status = 'выдан' AND created_at < '2026-11-01';