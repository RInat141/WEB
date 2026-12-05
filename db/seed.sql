-- Справочники
INSERT INTO user_roles (code) VALUES ('Dispatcher'), ('Engineer');
INSERT INTO site_kinds (code) VALUES ('Server'), ('PC'), ('Laptop'), ('Network');
INSERT INTO ticket_statuses (code) VALUES ('New'), ('InProgress'), ('Closed'), ('Cancelled');

-- Пользователи (role_id: 1 - Dispatcher, 2 - Engineer)
INSERT INTO users (full_name, role_id, username, password_hash) VALUES
('Иван Диспетчеров', 1, 'dispatcher', '$2a$11$xEOFGZUxeQGzPE7Ifr4xduFuqLyD008EsYACPLT/ujTBmmbm4QyUG'),
('Пётр Инженеров',  2, 'engineer',   '$2a$11$xEOFGZUxeQGzPE7Ifr4xduFuqLyD008EsYACPLT/ujTBmmbm4QyUG');

-- Оборудование (kind_id: 1 - Server, 2 - PC)
INSERT INTO sites (name, kind_id, serial) VALUES
('Сервер БД', 1, 'SRV-001'),
('Рабочая станция 1', 2, 'PC-101');

-- Заявки (status_id: 1 - New, 2 - InProgress, 3 - Closed, 4 - Cancelled)
INSERT INTO tickets (number, title, description, status_id, site_id, created_by_user_id, assignee_user_id) VALUES
('T-2026-0001', 'Не запускается сервер', 'Нет POST', 1, 1, 1, NULL),
('T-2026-0002', 'Замена SSD', 'Диск сыпется', 2, 2, 1, 2),
('T-2026-0003', 'Сгорел блок питания', 'Запах гари', 3, 1, 2, 2),
('T-2026-0004', 'Ошибка сети', 'Нет пинга', 4, 2, 1, NULL);