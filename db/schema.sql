-- Безопасное пересоздание таблиц (сначала удаляем в правильном порядке)
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS users CASCADE;

CREATE TABLE ticket_statuses (id SMALLINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, code VARCHAR(20) NOT NULL UNIQUE);
CREATE TABLE site_kinds (id SMALLINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, code VARCHAR(20) NOT NULL UNIQUE);
CREATE TABLE user_roles (id SMALLINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, code VARCHAR(20) NOT NULL UNIQUE);

-- Заполняем справочники
INSERT INTO ticket_statuses (code) VALUES ('New'), ('InProgress'), ('Closed'), ('Cancelled');
INSERT INTO site_kinds (code) VALUES ('Server'), ('PC'), ('Laptop'), ('Network');
INSERT INTO user_roles (code) VALUES ('Dispatcher'), ('Engineer');

-- Основные таблицы
CREATE TABLE users (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    role_id SMALLINT NOT NULL REFERENCES user_roles(id),
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(60) NOT NULL
);

CREATE TABLE sites (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    kind_id SMALLINT NOT NULL REFERENCES site_kinds(id),
    serial VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE tickets (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number VARCHAR(16) NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL,
    description VARCHAR(500),
    status_id SMALLINT NOT NULL REFERENCES ticket_statuses(id),
    site_id INT NOT NULL REFERENCES sites(id),
    created_by_user_id INT NOT NULL REFERENCES users(id),
    assignee_user_id INT REFERENCES users(id),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Индексы
-- ИСПРАВЛЕНО: tickets_status_idx теперь ссылается на status_id
CREATE INDEX tickets_status_id_idx ON tickets (status_id); 
CREATE INDEX tickets_site_id_idx ON tickets (site_id);
CREATE INDEX tickets_created_by_user_id_idx ON tickets (created_by_user_id);
CREATE INDEX tickets_assignee_user_id_idx ON tickets (assignee_user_id);