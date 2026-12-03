-- =========================================================================
-- ПР20. Создание формы. Управление внешним видом формы
-- =========================================================================

-- [ШАГ 0] ПОДГОТОВКА БАЗЫ (для демонстрации)
DROP VIEW IF EXISTS v_rent_card;
DROP VIEW IF EXISTS v_price_list;
DROP VIEW IF EXISTS v_client_summary;
DROP TABLE IF EXISTS rentals;
DROP TABLE IF EXISTS tools;
DROP TABLE IF EXISTS clients;

CREATE TABLE clients (id INTEGER PRIMARY KEY, name TEXT, phone TEXT);
CREATE TABLE tools (id INTEGER PRIMARY KEY, name TEXT, category TEXT, price_per_day REAL);
CREATE TABLE rentals (id INTEGER PRIMARY KEY, client_id INTEGER, tool_id INTEGER, rent_date TEXT, return_date TEXT, deposit REAL);

INSERT INTO clients VALUES 
  (1, 'Абрамов Пётр', '+7-913-100-01-01'),
  (2, 'Ковалёва Мария', NULL), -- NULL для проверки COALESCE
  (3, 'Смирнов Игорь', '+7-913-100-02-02');

INSERT INTO tools VALUES 
  (1, 'Дрель ударная', 'электро', 150),
  (2, 'Шуруповёрт', 'электро', 120),
  (3, 'Перфоратор', 'электро', 250),
  (4, 'Пила', 'ручной', 80),
  (5, 'Молоток', 'ручной', 60);

INSERT INTO rentals VALUES 
  (1, 1, 1, '2026-11-02', '2026-11-05', 500),
  (2, 2, 2, '2026-11-03', NULL, 400), -- NULL для проверки статуса
  (3, 3, 5, '2026-11-04', '2026-11-06', 100),
  (4, 1, 3, '2026-11-06', NULL, 800),
  (5, 2, 4, '2026-11-07', '2026-11-09', 150);

-- =========================================================================
-- ЧАСТЬ 1. «Сырой» SELECT
-- =========================================================================
-- Сырой запрос: 13 колонок (много дублей id и name, телефон не к месту)
SELECT r.id, r.client_id, r.tool_id, c.name, t.name, r.deposit
FROM rentals r
JOIN clients c ON r.client_id = c.id
JOIN tools t   ON r.tool_id = t.id;

-- =========================================================================
-- ЧАСТЬ 2. Форма: имена и порядок колонок
-- =========================================================================
-- Создаем форму (вид) с понятными алиасами и нужным порядком
CREATE VIEW v_rent_card AS
SELECT c.name      AS "Клиент",
       t.name      AS "Инструмент",
       r.rent_date AS "Выдано",
       r.deposit   AS "Залог"
FROM rentals r
JOIN clients c ON r.client_id = c.id
JOIN tools t   ON r.tool_id = t.id;

-- Смотрим, как выглядит форма
SELECT * FROM v_rent_card;

-- Сортировка по алиасу
SELECT * FROM v_rent_card ORDER BY "Залог" DESC;

-- =========================================================================
-- ЧАСТЬ 3. Числа и даты по-человечески
-- =========================================================================
-- Округление процента залога от цены
SELECT r.id,
       r.deposit * 100.0 / t.price_per_day           AS pct_raw,
       ROUND(r.deposit * 100.0 / t.price_per_day, 1) AS pct,
       CAST(ROUND(r.deposit * 100.0 / t.price_per_day) AS INTEGER) AS pct_int
FROM rentals r
JOIN tools t ON r.tool_id = t.id;

-- Оформление даты: месяц и формат ДД.ММ.ГГГГ через substr
SELECT r.id, r.rent_date,
       substr(r.rent_date, 1, 7) AS month,
       substr(r.rent_date, 9, 2) || '.' || substr(r.rent_date, 6, 2) || '.' || substr(r.rent_date, 1, 4) AS ru
FROM rentals r;

-- =========================================================================
-- ЧАСТЬ 4. Склейка и обработка NULL
-- =========================================================================
-- Ловушка: склейка с NULL дает NULL
SELECT r.id, 'вернул ' || r.return_date AS status FROM rentals r;

-- Лечение через CASE
SELECT r.id,
       CASE WHEN r.return_date IS NULL THEN 'на руках'
            ELSE 'вернул ' || r.return_date END AS status
FROM rentals r;

-- Полная человекочитаемая карточка
SELECT c.name || ' · ' || t.name || ' — ' ||
       CASE WHEN r.return_date IS NULL THEN 'на руках'
            ELSE 'вернул ' || r.return_date END AS card
FROM rentals r
JOIN clients c ON r.client_id = c.id
JOIN tools t   ON r.tool_id = t.id;

-- =========================================================================
-- ЧАСТЬ 5. Управление внешним видом: изменить форму
-- =========================================================================
-- В SQLite меняем форму через DROP + CREATE
DROP VIEW v_rent_card;
CREATE VIEW v_rent_card AS
SELECT c.name AS "Клиент",
       t.name AS "Инструмент",
       CASE WHEN r.return_date IS NULL THEN 'на руках'
            ELSE 'вернул ' || r.return_date END AS "Статус",
       r.deposit   AS "Залог",
       r.rent_date AS "Выдано"
FROM rentals r
JOIN clients c ON r.client_id = c.id
JOIN tools t   ON r.tool_id = t.id;

-- Проверка новой формы
SELECT * FROM v_rent_card;

-- Выборка части колонок с сортировкой
SELECT "Клиент", "Статус" FROM v_rent_card ORDER BY "Залог" DESC;

-- =========================================================================
-- ЧАСТЬ 6. Сборка: три формы вашей базы
-- =========================================================================

-- Форма 1: Прайс-лист (категория, название, округленная цена)
DROP VIEW IF EXISTS v_price_list;
CREATE VIEW v_price_list AS
SELECT category AS "Категория",
       name AS "Название",
       ROUND(price_per_day, 0) AS "Цена (руб)"
FROM tools;

-- Форма 2: Карточка выдачи (обновленная в части 5)
-- (v_rent_card уже создана выше)

-- Форма 3: Сводка по клиенту (имя, телефон, число выдач, сумма залогов)
DROP VIEW IF EXISTS v_client_summary;
CREATE VIEW v_client_summary AS
SELECT c.name AS "Клиент",
       COALESCE(c.phone, 'Нет телефона') AS "Телефон", -- Запасное значение
       COUNT(r.id) AS "Кол-во выдач",
       SUM(r.deposit) AS "Сумма залогов"
FROM clients c
LEFT JOIN rentals r ON c.id = r.client_id
GROUP BY c.id, c.name, c.phone;

-- ПРОВЕРКИ (Часть 6)
-- 1. SELECT * от каждой формы
SELECT * FROM v_price_list;
SELECT * FROM v_rent_card;
SELECT * FROM v_client_summary;

-- 2. Запрос с подмножеством колонок и ORDER BY по алиасу
SELECT "Клиент", "Сумма залогов" 
FROM v_client_summary 
ORDER BY "Сумма залогов" DESC;