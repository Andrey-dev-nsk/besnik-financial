# Besnik Financial — Corporate Card & Spend Management Platform

Fullstack-платформа для выпуска корпоративных карт VISA, контроля месячных лимитов сотрудников и автоматического начисления 1.5% кэшбэка.

## Стек технологий
- **Backend:** C# / ASP.NET Core Web API (.NET 11), Entity Framework Core, JWT Authentication
- **Database:** PostgreSQL 16 (ACID-транзакции, банковское округление `decimal`)
- **Frontend:** Vue 3, Vue Router, Nuxt UI, Tailwind CSS v4
- **Infrastructure:** Docker, Docker Compose, Nginx (Reverse Proxy)

## Быстрый запуск (Docker)
Запуск всего стека (PostgreSQL + C# API + Vue/Nginx) одной командой:

```bash
docker compose up -d --build
```

После сборки приложение доступно по адресу: **http://localhost:8080**

### Доступ в панель администратора (`/admin`)
- **Логин:** `admin`
- **Пароль:** `AdminPassword123!`

## Ключевой функционал
- **Выпуск карт VISA:** генерация 16-значных номеров с проверкой контрольной суммы по алгоритму Луна при одобрении заявки.
- **Процессинг платежей:** списание средств в рамках месячного лимита и автоматическое начисление 1.5% кэшбэка.
- **Управление безопасностью:** мгновенная заморозка/разморозка карт (`Active` / `Frozen`) и защита админских эндпоинтов по JWT-токену.
