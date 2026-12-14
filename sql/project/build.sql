-- Файл сборки: Сервисный центр по ремонту техники (SQLite)

PRAGMA foreign_keys = ON;

-- 1. ОЧИСТКА (в обратном порядке: сначала виды и дочерние таблицы)

DROP VIEW IF EXISTS v_public_orders;
DROP VIEW IF EXISTS v_revenue_by_service;
DROP VIEW IF EXISTS v_active_orders;

DROP TABLE IF EXISTS orders_backup;
DROP TABLE IF EXISTS payments;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS devices;
DROP TABLE IF EXISTS services;
DROP TABLE IF EXISTS clients;

-- 2. СХЕМА БАЗЫ ДАННЫХ

CREATE TABLE clients (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,     --первич ключ
    full_name     TEXT NOT NULL,
    phone         TEXT NOT NULL UNIQUE,           -- UNIQUE: один телефон = один клиент
    email         TEXT,                           -- может быть NULL, если почту не оставили
    registered_at TEXT NOT NULL DEFAULT (date('now')) -- DEFAULT: текущая дата
);

CREATE TABLE devices (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    client_id     INTEGER NOT NULL,
    device_type   TEXT NOT NULL CHECK (device_type IN ('ноутбук', 'смартфон', 'планшет', 'ПК', 'монитор')),
    brand_model   TEXT NOT NULL,
    serial_number TEXT NOT NULL UNIQUE,
    FOREIGN KEY (client_id) REFERENCES clients(id) ON DELETE CASCADE
);

CREATE TABLE services (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    title         TEXT NOT NULL UNIQUE,
    category      TEXT NOT NULL,
    base_price    INTEGER NOT NULL CHECK (base_price > 0), -- CHECK: цена строго больше 0
    warranty_days INTEGER NOT NULL DEFAULT 30 CHECK (warranty_days >= 0)
);

CREATE TABLE orders (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    device_id    INTEGER NOT NULL,
    service_id   INTEGER NOT NULL,
    status       TEXT NOT NULL DEFAULT 'принят'
                 CHECK (status IN ('принят', 'в работе', 'готов', 'выдан')),
    created_at   TEXT NOT NULL DEFAULT (date('now')),
    -- completed_at = NULL, пока заказ не завершен.
    completed_at TEXT,
    -- final_price = NULL до завершения диагностики/оценки
    final_price  INTEGER CHECK (final_price IS NULL OR final_price >= 0),
    notes        TEXT,
    FOREIGN KEY (device_id)  REFERENCES devices(id)  ON DELETE RESTRICT,
    FOREIGN KEY (service_id) REFERENCES services(id) ON DELETE RESTRICT
);

CREATE TABLE payments (
    id       INTEGER PRIMARY KEY AUTOINCREMENT,
    order_id INTEGER NOT NULL UNIQUE,
    paid_at  TEXT NOT NULL DEFAULT (date('now')),
    amount   INTEGER NOT NULL CHECK (amount > 0),
    method   TEXT NOT NULL CHECK (method IN ('карта', 'наличные', 'перевод')),
    FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE RESTRICT
);

CREATE TABLE orders_backup (
    id           INTEGER PRIMARY KEY,
    device_id    INTEGER NOT NULL,
    service_id   INTEGER NOT NULL,
    status       TEXT NOT NULL,
    created_at   TEXT NOT NULL,
    completed_at TEXT,
    final_price  INTEGER,
    notes        TEXT
);

-- 3. ЗАПОЛНЕНИЕ ДАННЫМИ

INSERT INTO clients (full_name, phone, email, registered_at) VALUES
    ('Алексей Смирнов', '+7-916-234-11-01', 'smirnov.a@mail.ru',    '2026-09-10'),
    ('Мария Козлова',   '+7-903-512-44-18', 'm.kozlova@yandex.ru',  '2026-09-18'),
    ('Дмитрий Волков',  '+7-926-880-09-32', NULL,                   '2026-10-02'),
    ('Елена Соколова',  '+7-985-147-63-20', 'sokolova.e@gmail.com', '2026-10-15'),
    ('Иван Морозов',    '+7-915-773-29-55', 'morozov.i@bk.ru',      '2026-11-01'),
    ('Ольга Новикова',  '+7-905-391-82-74', NULL,                   '2026-11-12');

INSERT INTO devices (client_id, device_type, brand_model, serial_number) VALUES
    (1, 'ноутбук',  'Lenovo ThinkPad T14',   'SN-LNV-88410'),
    (1, 'смартфон', 'iPhone 14 Pro',         'SN-APL-33912'),
    (2, 'ноутбук',  'ASUS ZenBook 14',       'SN-ASU-55201'),
    (3, 'ПК',       'Сборка Ryzen 5 / RTX',  'SN-PC-10294'),
    (4, 'планшет',  'Samsung Galaxy Tab S9', 'SN-SAM-77430'),
    (5, 'смартфон', 'Xiaomi 13T',            'SN-XIA-61905'),
    (6, 'монитор',  'Dell UltraSharp U2723', 'SN-DEL-40811');

INSERT INTO services (title, category, base_price, warranty_days) VALUES
    ('Диагностика неисправности',     'Диагностика',  1000, 0),
    ('Чистка от пыли и замена пасты', 'Профилактика', 2500, 30),
    ('Замена экрана',                 'Модульный',    8500, 90),
    ('Замена аккумулятора',           'Модульный',    4200, 90),
    ('Восстановление ОС и данных',    'ПО',           3000, 14),
    ('Ремонт цепи питания',           'Пайка',        6500, 60);

INSERT INTO orders (device_id, service_id, status, created_at, completed_at, final_price, notes) VALUES
    (1, 2, 'выдан',    '2026-10-05', '2026-10-06', 2500, 'Шумел кулер под нагрузкой'),
    (2, 3, 'выдан',    '2026-10-12', '2026-10-14', 9200, 'Оригинальный дисплейный модуль'),
    (3, 1, 'выдан',    '2026-10-18', '2026-10-18', 1000, 'Проверка контроллера питания'),
    (3, 6, 'выдан',    '2026-10-19', '2026-10-22', 6800, 'Замена сгоревшего MOSFET'),
    (4, 2, 'выдан',    '2026-10-25', '2026-10-26', 2500, 'Замена термопасты на CPU и GPU'),
    (5, 4, 'выдан',    '2026-11-02', '2026-11-04', 4200, 'Быстрый разряд батареи'),
    (6, 3, 'выдан',    '2026-11-05', '2026-11-08', 8500, 'Разбит тачскрин после падения'),
    (1, 5, 'выдан',    '2026-11-10', '2026-11-11', 3000, 'Перенос профиля и настройка SSD'),
    (7, 6, 'выдан',    '2026-11-15', '2026-11-19', 7100, 'Не включалась подсветка матрицы'),
    (2, 4, 'выдан',    '2026-11-22', '2026-11-23', 4500, 'Ёмкость батареи была 71%'),
    (4, 5, 'готов',    '2026-12-01', NULL,         3200, 'Ожидает выдачи клиенту'),
    (5, 2, 'готов',    '2026-12-03', NULL,         2500, 'Профилактика разъёма USB-C'),
    (6, 4, 'в работе', '2026-12-07', NULL,         NULL, 'Ждём поставку АКБ со склада'),
    (1, 6, 'в работе', '2026-12-09', NULL,         NULL, 'Диагностика материнской платы'),
    (3, 2, 'принят',   '2026-12-12', NULL,         NULL, 'Записан на плановую чистку'),
    (7, 1, 'принят',   '2026-12-13', NULL,         NULL, 'Мерцает изображение по DP');

INSERT INTO payments (order_id, paid_at, amount, method) VALUES
    (1,  '2026-10-06', 2500, 'карта'),
    (2,  '2026-10-14', 9200, 'перевод'),
    (3,  '2026-10-18', 1000, 'наличные'),
    (4,  '2026-10-22', 6800, 'карта'),
    (5,  '2026-10-26', 2500, 'наличные'),
    (6,  '2026-11-04', 4200, 'карта'),
    (7,  '2026-11-08', 8500, 'перевод'),
    (8,  '2026-11-11', 3000, 'карта'),
    (9,  '2026-11-19', 7100, 'карта'),
    (10, '2026-11-23', 4500, 'наличные');

-- 4. РЕЗЕРВНАЯ КОПИЯ И ПРОВЕРКА ОБЪЁМОВ

INSERT INTO orders_backup (id, device_id, service_id, status, created_at, completed_at, final_price, notes)
SELECT id, device_id, service_id, status, created_at, completed_at, final_price, notes
FROM orders;

SELECT 'clients' AS tbl, COUNT(*) AS cnt FROM clients
UNION ALL SELECT 'devices',       COUNT(*) FROM devices
UNION ALL SELECT 'services',      COUNT(*) FROM services
UNION ALL SELECT 'orders',        COUNT(*) FROM orders
UNION ALL SELECT 'payments',      COUNT(*) FROM payments
UNION ALL SELECT 'orders_backup', COUNT(*) FROM orders_backup;
-- Вывод: clients=6, devices=7, services=6, orders=16, payments=10, orders_backup=16

-- 5. ПРЕДСТАВЛЕНИЯ (VIEW)

-- Вид 1: Активные заказы для мастеров
CREATE VIEW v_active_orders AS
SELECT
    o.id AS order_id,
    d.device_type || ' ' || d.brand_model AS device,
    s.title AS service,
    o.status,
    strftime('%d.%m.%Y', o.created_at) AS created_date,
    COALESCE(o.notes, '—') AS notes
FROM orders o
JOIN devices  d ON o.device_id  = d.id
JOIN services s ON o.service_id = s.id
WHERE o.status IN ('принят', 'в работе', 'готов');

-- Вид 2: Выручка по услугам с округлением
CREATE VIEW v_revenue_by_service AS
SELECT
    s.title AS service,
    COUNT(o.id) AS orders_count,
    COALESCE(SUM(o.final_price), 0) AS total_revenue,
    ROUND(COALESCE(AVG(o.final_price), 0), 2) AS avg_check
FROM services s
LEFT JOIN orders o ON o.service_id = s.id AND o.final_price IS NOT NULL
GROUP BY s.id, s.title;

-- Вид 3 (вид-форма + безопасный вид для гостя):
-- Чувствительные колонки (clients.phone, clients.email, payments.method) исключены.
CREATE VIEW v_public_orders AS
SELECT
    o.id AS order_id,
    c.full_name AS client_name,
    d.brand_model AS device,
    s.title AS service,
    o.status,
    strftime('%d.%m.%Y', o.created_at) AS created_date,
    COALESCE(strftime('%d.%m.%Y', o.completed_at), 'в работе') AS completed_date,
    ROUND(COALESCE(o.final_price, s.base_price), 2) AS estimated_or_final_rub
FROM orders o
JOIN devices  d ON o.device_id  = d.id
JOIN clients  c ON d.client_id  = c.id
JOIN services s ON o.service_id = s.id;