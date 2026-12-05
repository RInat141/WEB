название темы: Разработка веб-сервиса контроля технического состояния системного
оборудования (компьютеры, серверы, сетевое оборудование) и плановых
ремонтов.
ФИО: Сафин Ринат Маратович
Группа: ТРИС-3-23
Стек: Vue 3 + ASP.NET Core + PostgreSQL
Статус темы: утверждено

## Запуск backend (ASP.NET Core)

Нужен .NET SDK 8 или новее.

```bash
cd backend
dotnet restore
dotnet run
```

После запуска API доступно по адресу: http://localhost:5000
Документация Swagger: http://localhost:5000/swagger

## Маршруты API (ЛР8)

- `POST /api/tickets` — создать заявку (201)
- `GET /api/tickets` — список (200, `[]` если пусто)
- `GET /api/tickets/{id}` — одна заявка (200 / 404)
- `PATCH /api/tickets/{id}/assignee` — назначить исполнителя (200 / 404)
- `PATCH /api/tickets/{id}/status` — сменить статус (200 / 400 / 404 / 409)

## Схема БД

- `db/schema.sql` — эталонная схема (snake_case: `site_id`, `created_at`).
- `backend/Data/AppDbContext.cs` — имена колонок прописаны явно через `.HasColumnName(...)`.
- Миграции EF Core создают колонки с теми же именами, что и `schema.sql`.
- Таблицы-справочники (`ticket_statuses`, `site_kinds`, `user_roles`) обеспечивают целостность данных без хардкода.

## Развёртывание

### 1. Создать базу данных
createdb -U postgres course_tickets

### 2. Задать строку подключения (вне Git)
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=ВАШ_ПАРОЛЬ"

### 3. Задать секрет для JWT
bash
dotnet user-secrets set "Jwt:Key" "SUPER_SECRET_KEY_FOR_LAB_11_12345"

### 4. Применить миграции
dotnet ef database update

### 5. Запустить API
dotnet run

## Аутентификация и авторизация

В проекте используется JWT (JSON Web Tokens). 
Токен хранится на фронтенде в localStorage и передаётся в заголовке:
Authorization: Bearer <ваш_токен>

### Тестовые пользователи (после выполнения seed.sql)
| Логин | Пароль | Роль |
|-------|--------|------|
| dispatcher | Passw0rd! | Dispatcher |
| engineer | Passw0rd! | Engineer |

*Пароли в базе данных хранятся в виде BCrypt-хэшей.*

## Проверочный сценарий (для ЛР12)

Чтобы убедиться, что система работает корректно, выполните следующие шаги:

1. **Запустите бэкенд и фронтенд** (см. разделы «Запуск backend» и «Развёртывание»).
2. **Войдите как Диспетчер:** откройте `http://localhost:5173/login`, введите логин `dispatcher`, пароль `Passw0rd!`.
3. **Создайте заявку:** перейдите на страницу «Создать», заполните поля (Тема, Участок, Описание) и нажмите «Создать».
4. **Назначьте исполнителя:** в списке заявок найдите созданную заявку и нажмите кнопку «Назначить» (будет назначен инженер Пётр).
5. **Выйдите и войдите как Инженер:** нажмите «Выйти», затем войдите под `engineer` / `Passw0rd!`.
6. **Смените статус:** у заявки, назначенной на вас, нажмите кнопку «В работу». Статус изменится на `InProgress`.
7. **Проверьте сохранность:** перезапустите бэкенд (`Ctrl+C` и снова `dotnet run`). Обновите страницу в браузере — заявка и её статус должны остаться на месте (данные в PostgreSQL).

## Известные ограничения
См. файл [`docs/known-defects.md`](docs/known-defects.md).

## Документация
- [Матрица ролей](docs/role-matrix.md)
- [Пояснительная записка к курсовой](docs/kursovaya-zapiska.md)
- [Чек-лист предзащиты (ЛР13)](docs/predefense-check.md)
- [Отчет по ЛР13](docs/reports/lab-13.md)