# DailyMesh.Kanban

![Status](https://img.shields.io/badge/status-in%20development-orange)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![C#](https://img.shields.io/badge/C%23-14.0-239120)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1)
![Architecture](https://img.shields.io/badge/Architecture-Vertical%20Slice-blue)
![Docker](https://img.shields.io/badge/Docker-supported-2496ED)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

> Organize your tasks. Visualize your progress.

**DailyMesh.Kanban** — микросервис управления персональными Kanban-досками, являющийся частью экосистемы DailyMesh.

Предназначен для организации повседневных задач, планирования личных проектов и визуализации рабочего процесса.

Проект создан на основе [DailyMesh Microservice Template](https://github.com/Amadeeeus/DailyMesh-Microservice-Template).

## Планируемые возможности

- Создание и управление Kanban-досками.
- Настраиваемые колонки.
- Создание и редактирование карточек задач.
- Перемещение и изменение порядка карточек.
- Приоритеты и сроки выполнения.
- Архивация задач.

## Технологический стек

- .NET 10 / C# 14
- ASP.NET Core / FastEndpoints
- Vertical Slice Architecture
- PostgreSQL / Entity Framework Core
- FluentValidation
- Serilog / OpenTelemetry
- Swagger / Health Checks
- xUnit / Moq
- Docker / Docker Compose
- GitHub Actions / GHCR

## Запуск

**Требования:** .NET 10 SDK, Docker и Docker Compose.

Создайте файл `.env` на основе `.env.example`.

Запуск инфраструктуры и приложения:

```bash
docker compose --profile full up -d --build
```

Сборка и тестирование:

```bash
dotnet build
dotnet test
```

## Статус проекта

Проект находится на ранней стадии разработки. Функциональность, архитектура и API будут развиваться по мере реализации бизнес-требований.

## DailyMesh Ecosystem

- [DailyMesh Microservice Template](https://github.com/Amadeeeus/DailyMesh-Microservice-Template)
- [DailyMesh.Templates — NuGet](https://www.nuget.org/packages/DailyMesh.Templates)

## Лицензия

[MIT License](LICENSE) © 2026 Pavel Kravchenko.

---

**DailyMesh — Make everyday life more organized.**