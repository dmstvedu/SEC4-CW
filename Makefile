COMPOSE ?= docker-compose

.PHONY: up down logs test-unit test-e2e test-all clean

up:
	$(COMPOSE) up --build -d web

down:
	$(COMPOSE) --profile test down

logs:
	$(COMPOSE) logs -f web

test-unit:
	$(COMPOSE) --profile test run --rm unit-tests

test-e2e:
	$(COMPOSE) --profile test up --build -d web selenium
	$(COMPOSE) --profile test run --rm e2e-tests
	$(COMPOSE) --profile test stop selenium

test-all: test-unit test-e2e

clean:
	$(COMPOSE) --profile test down -v
