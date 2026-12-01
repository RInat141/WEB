# Архитектура

<img width="932" height="251" alt="2131" src="https://github.com/user-attachments/assets/e1b597aa-b80c-4427-9574-9a4edb28bbb5" />

**архитектура web-ИС семестра**

Клиент(fronted) **Vue 3 + Vite** — `localhost:5173`.
Сервер(backend) **ASP.NET Core** — `localhost:5000`.
База **PostgreSQL** — обычно `:5432`.

Прямой стрелки от браузера к PostgreSQL нет — иначе клиент получил бы
доступ к данным и обошёл серверные правила. Вся валидация выполняется
на ASP.NET Core.


## Схема из трёх узлов

flowchart LR
    A["Браузер<br/>Vue 3 + Vite<br/>localhost:5173"]
    B["ASP.NET Core Web API<br/>localhost:5000"]
    C[("PostgreSQL<br/>localhost:5432")]
    
    A -- "POST /api/tickets<br/>{title, siteId, description}" --> B
    B -- "SQL через EF Core" --> C

    архитектура web-ИС семестра

*архитектура web-ИС семестра*


## Кто за что отвечает

| Узел | Порт | Что делает | Чего не делает |
|------|------|------------|----------------|
| Vue 3 + Vite | 5173 | Рисует интерфейс (формы создания заявок, список оборудования) | Не хранит данные и не общается с БД напрямую |
| ASP.NET Core | 5000 | Проверяет поля, права доступа (JWT), статусы заявок | Не рисует HTML и не хранит данные |
| PostgreSQL | 5432 | Хранит заявки, пользователей, справочник оборудования | Не принимает подключения из браузера |

## Пример запроса целиком (критерий 1)

| Часть | Значение |
|-------|----------|
| Метод | `POST` |
| Путь | `http://localhost:5000/api/tickets` |
| Тело | `{ "title": "Сервер не отвечает по SSH", "siteId": 1, "description": "Пинг есть, но порт 22 закрыт" }` |
| Код ответа | `201 Created`, в теле `id`, `number`, `status: "New"` |


### 3. `docs/data-model.md`
```markdown
# Модель данных

## ER-диаграмма

```mermaid
erDiagram
    USER ||--o{ TICKET : "создает (created_by)"
    USER ||--o{ TICKET : "исполняет (assignee)"
    SITE ||--o{ TICKET : "относится к оборудованию"

    USER {
        int id PK
        string username
        string full_name
        string role
    }
    SITE {
        int id PK
        string name
        string kind
        string serial
    }
    TICKET {
        int id PK
        string number
        string title
        string status
        int site_id FK
        int created_by_user_id FK
        int assignee_user_id FK
    }