# Task Manager API — Vertical Slice Architecture with .NET 10

A production-style REST API built with **.NET 10**, demonstrating **Vertical Slice Architecture** (VSA) using a Task Management domain. Each feature is a self-contained "slice" that owns its endpoint, handler, command/query, and validation — organized by **use case**, not by technical layer.

Built with **MediatR** (CQRS), **Carter** (Minimal API modules), **FluentValidation**, **Entity Framework Core** (PostgreSQL), and **xUnit v3**.

![Build](https://github.com/danielcruzdev/dotnet-vertical-slice-architecture/actions/workflows/build.yml/badge.svg)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp)
![Architecture](https://img.shields.io/badge/Architecture-Vertical%20Slice-blue)
![License](https://img.shields.io/badge/License-MIT-green)

---

## Table of Contents

- [What is Vertical Slice Architecture?](#what-is-vertical-slice-architecture)
- [How It Works](#how-it-works)
- [Vertical Slice vs. Clean / Layered Architecture](#vertical-slice-vs-clean--layered-architecture)
- [Pros and Cons](#pros-and-cons)
- [When to Use It](#when-to-use-it)
- [Why Use It](#why-use-it)
- [Project Structure](#project-structure)
- [Tech Stack](#tech-stack)
- [API Endpoints](#api-endpoints)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [Key Design Decisions](#key-design-decisions)
- [References](#references)

---

## What is Vertical Slice Architecture?

**Vertical Slice Architecture** (VSA) is a software design approach popularized by [Jimmy Bogard](https://jimmybogard.com/) where code is organized around **features** (use cases) rather than **technical layers** (Controllers, Services, Repositories).

In a traditional layered architecture, a single feature's code is spread across multiple layers:

```
Traditional Layered Architecture          Vertical Slice Architecture
┌──────────────────────────┐              ┌──────────┐ ┌──────────┐ ┌──────────┐
│      Controllers         │              │ Create   │ │ Get      │ │ Complete │
├──────────────────────────┤              │ Task     │ │ Task     │ │ Task     │
│      Services            │   ──────►    │          │ │          │ │          │
├──────────────────────────┤              │ Endpoint │ │ Endpoint │ │ Endpoint │
│      Repositories        │              │ Handler  │ │ Handler  │ │ Handler  │
├──────────────────────────┤              │ Command  │ │ Query    │ │ Command  │
│      Data / Entities     │              │ Validator│ │ Response │ │ Response │
└──────────────────────────┘              └──────────┘ └──────────┘ └──────────┘
                                                Feature-based organization
```

Each **slice** is a vertical cut through all layers of the application, containing everything needed to fulfill a single use case — from the HTTP endpoint down to the database query. Slices are **independent**, **cohesive**, and **loosely coupled** from one another.

---

## How It Works

Each feature in this project follows a consistent pattern:

```
Features/
└── Tasks/
    └── CreateTask/              ← One complete vertical slice
        ├── CreateTask.cs        ← Command record + Response record (the "what")
        ├── CreateTaskHandler.cs ← Business logic (the "how")
        ├── CreateTaskEndpoint.cs← HTTP endpoint via Carter (the "where")
        └── CreateTaskValidator.cs← Input validation via FluentValidation (the "rules")
```

**Request flow through a slice:**

```
HTTP Request
    │
    ▼
┌─────────────────┐
│ Carter Endpoint |  ← Maps HTTP verb + route to a MediatR command/query
└────────┬────────┘
         │ ISender.Send(command)
         ▼
┌─────────────────┐
│  Validation     |  ← MediatR Pipeline Behavior runs FluentValidation
│  Behavior       │     automatically before the handler
└────────┬────────┘
         │ (passes if valid)
         ▼
┌─────────────────┐
│  Handler        │  ← Executes business logic, talks to DbContext
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  EF Core /      │  ← Database interaction
│  PostgreSQL     │
└─────────────────┘
         │
         ▼
    HTTP Response
```

**Key concepts:**
1. **Commands** mutate state (Create, Update, Delete, Complete)
2. **Queries** read state (Get, GetAll)
3. **Handlers** contain the actual business logic — no service layer
4. **Validators** define rules that run automatically via MediatR pipeline
5. **Endpoints** (Carter modules) map HTTP routes to MediatR requests

---

## Vertical Slice vs. Clean / Layered Architecture

| Aspect | Layered / Clean Architecture | Vertical Slice Architecture |
|--------|--------|---------|
| **Organization** | By technical layer (Controllers, Services, Repos) | By feature/use case |
| **Coupling** | Features coupled through shared service interfaces | Features are independent; shared code only when needed |
| **Abstractions** | Enforced (e.g., repository interfaces, service interfaces) | Minimal — handlers talk directly to DbContext |
| **Adding a feature** | Touch 4-6 files across different folders | Add 3-4 files in one focused folder |
| **Discoverability** | Must navigate across layers to understand a feature | Everything for a feature lives in one folder |
| **Reusability** | Shared services encourage code reuse | Intentional duplication; extract shared code only when patterns emerge |
| **Testing** | Tests scattered across layer boundaries | Tests mirror feature structure |
| **Best for** | Large teams, complex domains, long-lived systems | Feature-driven development, rapid iteration, microservices |

---

## Pros and Cons

### Advantages

- **High Cohesion** — All code for a feature lives together. When you open a feature folder, you see everything: request, response, validation, handler, endpoint.

- **Low Coupling** — Features don't depend on each other. Changing `CreateTask` has zero impact on `CompleteTask`. This makes refactoring safe.

- **Faster Development** — Adding a new feature means creating a self-contained folder with 3-4 files. No need to modify shared services or navigate across layers.

- **Easier Onboarding** — New developers can understand a feature by reading one folder, not tracing code across Controllers → Services → Repositories.

- **Scalability of Codebase** — As the project grows, each feature stays isolated. The codebase doesn't become a tangled web of dependencies.

- **Natural CQRS** — The separation between Commands (writes) and Queries (reads) emerges organically, making it easy to optimize reads and writes independently.

- **Simpler Tests** — Each handler is a pure function (input → output). Unit tests are straightforward and focused.

### Disadvantages

- **Code Duplication** — Similar logic across slices (e.g., fetching an entity by ID and throwing `NotFoundException`) may be repeated. This is intentional — premature abstraction is worse than controlled duplication.

- **Learning Curve** — Developers accustomed to layered architecture need to shift their mental model from "which layer does this belong to?" to "which feature does this belong to?"

- **Shared Infrastructure** — Cross-cutting concerns (validation pipeline, exception handling, logging) still need to live somewhere. This project puts them in `Common/`.

- **Not Ideal for Heavy Domain Logic** — If your domain has complex business rules with deep object graphs and invariants, Domain-Driven Design with a rich domain model may be a better fit.

- **Potential for Inconsistency** — Without conventions (like the pattern used in this project), different developers might structure slices differently.

---

## When to Use It

Vertical Slice Architecture is a great fit when:

| Scenario | Why VSA Works |
|----------|---------------|
| **APIs and Microservices** | Each endpoint maps naturally to a slice |
| **Feature-driven teams** | Teams own features, not layers |
| **Rapid prototyping / MVPs** | Add features fast without touching shared code |
| **CRUD-heavy applications** | Each operation is a clean, isolated slice |
| **Medium complexity domains** | Complex enough to benefit from organization, simple enough to avoid DDD overhead |
| **Greenfield projects** | Start simple, extract abstractions only when patterns emerge |

**Consider alternatives when:**
- Your domain has deep, complex business rules → DDD + Clean Architecture
- You have a tiny project with 3-4 endpoints → Minimal API without MediatR is simpler
- Your team is highly experienced with layered architecture and the codebase is already well-structured

---

## Why Use It

1. **Minimize the blast radius of changes** — When you modify a feature, you only touch files in that feature's folder. No cascading changes across layers.

2. **Align code with how teams think** — Product teams think in features ("create a task", "complete a task"), not in layers ("add a method to the service layer"). VSA mirrors this mental model.

3. **Ship faster** — New features are self-contained. Code reviews are focused on one folder. Merge conflicts between feature branches are rare because slices don't overlap.

4. **Defer architectural decisions** — Start with a simple handler that talks to the database. If complexity grows, extract services, domain events, or aggregate roots — but only when you need them.

5. **Make the right thing easy** — The consistent pattern (Command → Validator → Handler → Endpoint) provides guardrails without heavy ceremony.

---

## Project Structure

```
dotnet-vertical-slice-architecture/
├── src/
│   └── TaskManager.Api/
│       ├── Program.cs                          # App entry point, DI wiring
│       ├── Common/
│       │   ├── Behaviors/
│       │   │   └── ValidationBehavior.cs       # MediatR pipeline for FluentValidation
│       │   ├── Exceptions/
│       │   │   ├── NotFoundException.cs
│       │   │   └── ValidationException.cs
│       │   └── Middleware/
│       │       └── GlobalExceptionHandler.cs   # IExceptionHandler → ProblemDetails
│       ├── Data/
│       │   ├── AppDbContext.cs                  # EF Core DbContext
│       │   └── Entities/
│       │       ├── TaskItem.cs                  # Task entity + enums
│       │       └── Category.cs
│       └── Features/                           # ⭐ The heart of VSA
│           ├── Tasks/
│           │   ├── CreateTask/                  # POST /api/tasks
│           │   ├── GetTask/                     # GET /api/tasks/{id}
│           │   ├── GetAllTasks/                 # GET /api/tasks?filters
│           │   ├── UpdateTask/                  # PUT /api/tasks/{id}
│           │   ├── DeleteTask/                  # DELETE /api/tasks/{id}
│           │   └── CompleteTask/                # PATCH /api/tasks/{id}/complete
│           └── Categories/
│               ├── CreateCategory/              # POST /api/categories
│               ├── GetAllCategories/            # GET /api/categories
│               └── DeleteCategory/              # DELETE /api/categories/{id}
├── tests/
│   └── TaskManager.Api.Tests/
│       └── Features/                           # Tests mirror feature structure
│           ├── Tasks/
│           └── Categories/
├── docker-compose.yml                          # PostgreSQL container
├── TaskManager.sln
└── README.md
```

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| **.NET 10** | Runtime and SDK |
| **ASP.NET Core Minimal API** | Lightweight HTTP framework |
| **Carter** | Organizes Minimal API endpoints into feature modules |
| **MediatR** | Mediator / CQRS — decouples endpoints from handlers |
| **FluentValidation** | Declarative input validation with automatic pipeline integration |
| **Entity Framework Core** | ORM with code-first migrations |
| **PostgreSQL** | Relational database |
| **xUnit v3** | Unit testing framework |
| **FluentAssertions** | Readable test assertions |
| **NSubstitute** | Mocking library |
| **Scalar** | Modern OpenAPI documentation UI |
| **Docker Compose** | Local development infrastructure |

---

## API Endpoints

### Tasks

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| `POST` | `/api/tasks` | Create a new task | `201 Created` |
| `GET` | `/api/tasks/{id}` | Get a task by ID | `200 OK` / `404` |
| `GET` | `/api/tasks?status=&priority=&page=&pageSize=` | List tasks with filtering and pagination | `200 OK` |
| `PUT` | `/api/tasks/{id}` | Update a task | `200 OK` / `404` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content` / `404` |
| `PATCH` | `/api/tasks/{id}/complete` | Mark a task as completed | `200 OK` / `404` |

### Categories

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| `POST` | `/api/categories` | Create a new category | `201 Created` |
| `GET` | `/api/categories` | List all categories | `200 OK` |
| `DELETE` | `/api/categories/{id}` | Delete a category (fails if tasks exist) | `204 No Content` / `404` |

### Error Responses

All errors follow the [RFC 9457 Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html) standard:

```json
{
  "status": 400,
  "title": "Validation Error",
  "detail": "One or more validation errors occurred.",
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "errors": {
    "Title": ["Title is required."],
    "CategoryId": ["The specified category does not exist."]
  }
}
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/products/docker-desktop/) (for PostgreSQL)

### 1. Clone the repository

```bash
git clone https://github.com/danielcruzdev/dotnet-vertical-slice-architecture.git
cd dotnet-vertical-slice-architecture
```

### 2. Start PostgreSQL

```bash
docker compose up -d
```

This starts a PostgreSQL 17 container on port `5432` with:
- **Database:** `taskmanagerdb`
- **User:** `taskmanager`
- **Password:** `taskmanager123`

### 3. Run the API

```bash
dotnet run --project src/TaskManager.Api
```

The API starts at `http://localhost:5000` (or the port shown in the console).

### 4. Open Scalar API Reference

Navigate to **http://localhost:5000/scalar/v1** to explore and test the API interactively.

> **Note:** The database is automatically migrated on startup in Development mode.

### Quick test with curl

```bash
# Create a category
curl -X POST http://localhost:5000/api/categories \
  -H "Content-Type: application/json" \
  -d '{"name": "Work", "color": "#FF5733"}'

# Create a task (replace CATEGORY_ID with the ID from the previous response)
curl -X POST http://localhost:5000/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title": "Learn VSA", "description": "Study vertical slice architecture", "priority": 2, "categoryId": "CATEGORY_ID"}'

# Get all tasks
curl http://localhost:5000/api/tasks

# Complete a task (replace TASK_ID)
curl -X PATCH http://localhost:5000/api/tasks/TASK_ID/complete
```

---

## Running Tests

```bash
dotnet test
```

Tests follow the same feature structure:

```
tests/TaskManager.Api.Tests/Features/
├── Tasks/
│   ├── CreateTaskHandlerTests.cs     # 2 tests
│   ├── GetTaskHandlerTests.cs        # 2 tests (found + not found)
│   └── CompleteTaskHandlerTests.cs   # 2 tests (complete + not found)
└── Categories/
    └── CreateCategoryHandlerTests.cs # 3 tests
```

---

## Key Design Decisions

| Decision | Rationale |
|----------|-----------|
| **No Repository Pattern** | Handlers use `DbContext` directly. VSA avoids unnecessary abstractions — repositories add indirection without value in this context. |
| **Carter for Endpoints** | Carter modules group endpoint registrations by feature, reinforcing the vertical slice pattern naturally. |
| **One File per Concern** | Each slice has separate files for Command/Query, Handler, Endpoint, and Validator. Keeps files small and focused. |
| **MediatR Pipeline for Validation** | `ValidationBehavior<TRequest, TResponse>` runs all registered FluentValidation validators automatically before the handler executes. |
| **Global Exception Handler** | `IExceptionHandler` catches `ValidationException` and `NotFoundException`, returning standardized `ProblemDetails` responses. |
| **Enums as Strings in DB** | `TaskPriority` and `TaskItemStatus` are stored as strings for readability. |
| **No Authentication** | Intentionally excluded to focus on the architecture pattern. Can be added as a cross-cutting concern in `Program.cs`. |

---

## References

- [Jimmy Bogard — Vertical Slice Architecture](https://www.jimmybogard.com/vertical-slice-architecture/)
- [Derek Comartin — Is Vertical Slice Architecture Worth It?](https://codeopinion.com/is-vertical-slice-architecture-worth-it/)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [Carter Documentation](https://github.com/CarterCommunity/Carter)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)

---

## License

This project is open source and available under the [MIT License](LICENSE).
