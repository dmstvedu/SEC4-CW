# Simple Schedule (ASP.NET Core 8 MVC)

Веб-застосунок для формування та управління тижневим розкладом занять, розроблений у межах курсової роботи з дисципліни «Тестування та забезпечення якості програмного забезпечення» у середовищі **.NET 8**.

## Технологічний стек

- **Веб-додаток:** C# 12, ASP.NET Core 8.0 MVC, Razor Views, Entity Framework Core 8, SQLite
- **Модульне тестування (Unit Tests):** xUnit, Moq (принцип Arrange–Act–Assert)
- **Автоматизоване UI-тестування (E2E Tests):** Selenium WebDriver + Chromium (позитивні та негативні сценарії)
- **Середовище запуску:** Docker та Docker Compose

## Структура проєкту

```text
├── src/
│   └── SimpleSchedule.Web/          # Веб-додаток ASP.NET Core MVC (CRUD для Slots і Tags)
├── tests/
│   ├── SimpleSchedule.UnitTests/    # Модульні тести сервісів і контролерів (xUnit + Moq)
│   └── SimpleSchedule.SeleniumTests/# Автоматизовані UI-тести браузера (Selenium WebDriver)
├── Dockerfile                       # Збірка та запуск веб-додатку
├── Dockerfile.tests                 # Образ .NET 8 SDK для виконання тестів у контейнері
├── docker-compose.yml               # Оркестрація web, unit-tests, selenium та e2e-tests
└── Makefile                         # Команди швидкого запуску
```

## Запуск додатку через Docker

Запуск веб-застосунку на порту `5080`:

```bash
docker-compose up --build -d web
```

Після запуску додаток доступний у браузері за адресою: http://localhost:5080

## Запуск тестів через Docker

### 1. Модульні тести (xUnit + Moq)

```bash
docker-compose --profile test run --rm unit-tests
```

### 2. Автоматизовані UI-тести (Selenium WebDriver + Chromium)

```bash
docker-compose --profile test up --build -d web selenium
docker-compose --profile test run --rm e2e-tests
```

Скріншоти основних екранів та сценаріїв валідації автоматично зберігаються у директорію `TestScreenshots/`.

### Зупинка контейнерів

```bash
docker-compose --profile test down
```
