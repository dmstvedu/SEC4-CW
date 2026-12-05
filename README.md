# Simple Schedule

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

### Зупинка контейнерів

```bash
docker-compose --profile test down
```
