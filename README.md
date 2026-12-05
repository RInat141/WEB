название темы: Разработка веб-сервиса контроля технического состояния системного
оборудования (компьютеры, серверы, сетевое оборудование) и плановых
ремонтов.
ФИО: Сафин Ринат Маратович
Группа: ТРИС-3-23
Стек: (Vue 3 + ASP.NET Core + PostgreSQL — код позже)
Статус темы: 

## Запуск backend (ASP.NET Core)

Нужен .NET SDK 8 или новее.

```bash
cd backend
dotnet restore
dotnet run
```

## Маршруты API (ЛР8)

- `POST /api/tickets` — создать заявку (201)
- `GET /api/tickets` — список (200, `[]` если пусто)
- `GET /api/tickets/{id}` — одна заявка (200 / 404)
- `PATCH /api/tickets/{id}/assignee` — назначить исполнителя (200 / 404)
- `PATCH /api/tickets/{id}/status` — сменить статус (200 / 400 / 404 / 409)

Данные пока в памяти — после перезапуска пропадут. PostgreSQL появится позже.

## Схема БД

- `db/schema.sql` — эталонная схема (snake_case: `site_id`, `created_at`).
- `backend/Data/AppDbContext.cs` — имена колонок прописаны явно через `.HasColumnName(...)`.
- Миграции EF Core создают колонки с теми же именами, что и `schema.sql`.

## Развёртывание

### 1. Создать базу данных
createdb -U postgres course_tickets

### 2. Задать строку подключения (вне Git)
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=ВАШ_ПАРОЛЬ"

### 3. Применить миграции
dotnet ef database update

### 4. Запустить API
dotnet run

## Аутентификация и авторизация

В проекте используется JWT (JSON Web Tokens). 
Для доступа к защищенным эндпоинтам передавайте токен в заголовке:
`Authorization: Bearer <ваш_токен>`

### Тестовые пользователи (после выполнения seed.sql)
| Логин | Пароль | Роль |
|-------|--------|------|
| dispatcher | Passw0rd! | Dispatcher |
| engineer | Passw0rd! | Engineer |

*Пароли в базе данных хранятся в виде BCrypt-хэшей.*