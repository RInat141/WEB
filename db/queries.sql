-- 6.1. Фильтр и сортировка
-- Получить все новые заявки, сначала самые свежие
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

-- 6.2. JOIN
-- Получить список заявок с названием оборудования
SELECT t.number, t.title, s.name AS site_name, t.status
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
ORDER BY t.created_at DESC;

-- 6.3. GROUP BY
-- Посчитать количество заявок в каждом статусе
SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;

-- 6.4. Проверка CHECK: статус Done — ожидаем ERROR (23514)
BEGIN;
INSERT INTO tickets (number, title, description, status, site_id, created_by_user_id) 
VALUES ('T-2026-0005', 'Тест CHECK', 'Проверка недопустимого статуса', 'Done', 1, 1);
ROLLBACK;

-- 6.5. Проверка FK: несуществующее оборудование (site_id = 999) — ожидаем ERROR (23503)
BEGIN;
INSERT INTO tickets (number, title, description, status, site_id, created_by_user_id) 
VALUES ('T-2026-0006', 'Тест FK', 'Проверка несуществующего оборудования', 'New', 999, 1);
ROLLBACK;

-- 6.6. Проверка UNIQUE: дубликат номера заявки — ожидаем ERROR (23505)
BEGIN;
INSERT INTO tickets (number, title, description, status, site_id, created_by_user_id) 
VALUES ('T-2026-0001', 'Тест UNIQUE', 'Проверка дубликата номера', 'New', 1, 1);
ROLLBACK;

-- 6.7. Контроль: после всех проверок данные не изменились
SELECT COUNT(*) AS total_tickets FROM tickets;