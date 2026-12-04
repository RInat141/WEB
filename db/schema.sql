-- Безопасное пересоздание таблиц (сначала удаляем в правильном порядке)
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- 1. Пользователи
CREATE TABLE users (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('Dispatcher', 'Engineer')),
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(60) NOT NULL
);

-- 2. Справочник (оборудование)
CREATE TABLE sites (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    kind VARCHAR(20) NOT NULL CHECK (kind IN ('Server', 'PC', 'Laptop', 'Network')), -- <-- ДОБАВИЛИ CHECK
    serial VARCHAR(30) NOT NULL UNIQUE
);

-- 3. Главный объект (Заявка)
CREATE TABLE tickets (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number VARCHAR(16) NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL,
    description VARCHAR(500),
    status VARCHAR(16) NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    site_id INT NOT NULL REFERENCES sites(id),
    created_by_user_id INT NOT NULL REFERENCES users(id),
    assignee_user_id INT REFERENCES users(id),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Индексы (ускоряют фильтрацию по статусу и поиск по оборудованию)
CREATE INDEX tickets_status_idx ON tickets (status);
CREATE INDEX tickets_site_id_idx ON tickets (site_id);
-- зачем: фильтр «заявки, созданные мной» (WHERE created_by_user_id = ...)
CREATE INDEX tickets_created_by_user_id_idx ON tickets (created_by_user_id);

-- зачем: фильтр «мои заявки» для исполнителя (WHERE assignee_user_id = ...)
CREATE INDEX tickets_assignee_user_id_idx ON tickets (assignee_user_id);
