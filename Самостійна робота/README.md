# Library REST API

REST API обгортка над бібліотечною системою (ЛР 02–04).  
Стек: **ASP.NET Core 8**, деплой на **Render.com** через Docker.

---

## Endpoints

| Method | Path                  | Опис                        |
|--------|-----------------------|-----------------------------|
| GET    | `/health`             | Перевірка працездатності    |
| GET    | `/books`              | Список усіх книг            |
| POST   | `/books`              | Додати книгу                |
| POST   | `/books/borrow`       | Позичити книгу              |
| POST   | `/books/return`       | Повернути книгу             |
| GET    | `/books/find`         | Пошук за автором/роками     |
| GET    | `/books/statistics`   | Статистика бібліотеки       |
| GET    | `/swagger`            | Swagger UI (документація)   |

---

## Локальний запуск

```bash
cd LibraryApi
dotnet run
# API доступний на http://localhost:5000
```

---

## curl-приклади

### /health
```bash
curl https://YOUR-APP.onrender.com/health
```
```json
{
  "status": "healthy",
  "service": "Library REST API",
  "version": "1.0.0",
  "time": "2025-01-01T12:00:00Z"
}
```

### GET /books — всі книги
```bash
curl https://YOUR-APP.onrender.com/books
```

### POST /books — додати книгу
```bash
curl -X POST https://YOUR-APP.onrender.com/books \
     -H "Content-Type: application/json" \
     -d '{"title":"Гаррі Поттер","author":"Дж. К. Ролінг","year":1997}'
```

### POST /books/borrow — позичити
```bash
curl -X POST https://YOUR-APP.onrender.com/books/borrow \
     -H "Content-Type: application/json" \
     -d '{"title":"1984"}'
```

### POST /books/return — повернути
```bash
curl -X POST https://YOUR-APP.onrender.com/books/return \
     -H "Content-Type: application/json" \
     -d '{"title":"1984"}'
```

### GET /books/find — пошук
```bash
# за автором
curl "https://YOUR-APP.onrender.com/books/find?author=Шевченко"

# за роками
curl "https://YOUR-APP.onrender.com/books/find?fromYear=1900&toYear=1950"
```

### GET /books/statistics
```bash
curl https://YOUR-APP.onrender.com/books/statistics
```
```json
{
  "total": 6,
  "available": 5,
  "borrowed": 1,
  "averageYear": 1940.5,
  "oldestBookTitle": "Кобзар"
}
```

---

## Деплой на Render.com (покрокова інструкція)

1. Завантажити код на GitHub.
2. Зайти на [render.com](https://render.com) → **New → Web Service**.
3. Підключити GitHub репозиторій.
4. Render автоматично виявить `render.yaml` або вибрати **Docker** як Runtime.
5. Натиснути **Deploy** — через ~3 хвилини застосунок буде доступний за публічним URL.
6. Перевірити: `https://YOUR-APP.onrender.com/health`

### CI/CD (GitHub Actions)
- При кожному `git push` на `main` → автоматичний запуск тестів → деплой.
- Додати секрет `RENDER_DEPLOY_HOOK_URL` у **GitHub → Settings → Secrets → Actions**.
- Deploy Hook отримати: **Render Dashboard → Service → Settings → Deploy Hook**.

---

## Структура проєкту

```
LibraryApi/
├── Library.cs                        # Модуль з ЛР 02–04 (без змін)
├── Program.cs                        # Точка входу, DI, Swagger
├── LibraryApi.csproj
├── Controllers/
│   └── BooksController.cs            # REST endpoints
├── Models/
│   └── Dtos.cs                       # Request/Response моделі
├── Dockerfile                        # Docker-образ
├── render.yaml                       # Конфіг Render.com
└── .github/
    └── workflows/
        └── deploy.yml                # CI/CD pipeline
```
