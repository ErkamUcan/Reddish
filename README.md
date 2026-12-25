# Reddish — Backend API

A production-ready **ASP.NET Core 10** backend for a productivity and study tracking application, built with **Clean Architecture**. Reddish lets users track study sessions in real time, monitor focus streaks, manage goals, and view analytics — all through a secure, documented REST API.

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Main Features](#main-features)
3. [Tech Stack](#tech-stack)
4. [Clean Architecture](#clean-architecture)
5. [Project Structure](#project-structure)
6. [Authentication System](#authentication-system)
7. [Study Session Lifecycle](#study-session-lifecycle)
8. [Dashboard Analytics](#dashboard-analytics)
9. [Validation and Exception Handling](#validation-and-exception-handling)
10. [Logging and Monitoring](#logging-and-monitoring)
11. [Rate Limiting and Security](#rate-limiting-and-security)
12. [Docker Support](#docker-support)
13. [Environment Configuration](#environment-configuration)
14. [Running Locally](#running-locally)
15. [Running with Docker Compose](#running-with-docker-compose)
16. [Database Migrations](#database-migrations)
17. [API Endpoints](#api-endpoints)
18. [API Response Format](#api-response-format)
19. [Swagger and Health Check URLs](#swagger-and-health-check-urls)
20. [Frontend Integration Notes](#frontend-integration-notes)
21. [Testing](#testing)

---

## Project Overview

Reddish is a focused productivity backend. Users can:

- **Register and authenticate** with JWT access tokens and long-lived refresh tokens.
- **Organize study sessions** by category, with full pause/resume support.
- **Track sessions live** — start a timer, pause it, and stop it; the API handles all duration math.
- **Gain insight** through a dashboard that aggregates daily, weekly, and monthly focus time, streaks, and goal progress.
- **Configure preferences** such as Pomodoro durations, break lengths, and time-based goals.

---

## Main Features

| Area | Details |
|---|---|
| **Authentication** | JWT access tokens (2 h) + refresh tokens (30 d), BCrypt password hashing |
| **Study Sessions** | Create, start, pause, resume, stop, delete — with live duration tracking |
| **Session Modes** | Stopwatch and Pomodoro |
| **Categories** | User-owned categories, case-insensitive duplicate prevention |
| **Dashboard** | Streaks, daily/weekly/monthly goal progress, 7-day breakdown, top categories |
| **User Settings** | Pomodoro/break durations, goal targets, quotes toggle, sound toggle |
| **Motivational Quotes** | Random quote endpoint, seeded at startup |
| **Validation** | FluentValidation on all request DTOs |
| **Error Handling** | Typed exception hierarchy mapped to HTTP status codes |
| **Logging** | Serilog — rolling file (7-day) + console + timed request logging |
| **Health Checks** | PostgreSQL connectivity check at `/health` |
| **Rate Limiting** | 100 req/min global per IP; 5 req/min on auth endpoints |
| **Docker** | Multi-stage Dockerfile, docker-compose with PostgreSQL 16 |

---

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core 10 + Npgsql |
| Database | PostgreSQL 16 |
| Authentication | `Microsoft.AspNetCore.Authentication.JwtBearer` + `System.IdentityModel.Tokens.Jwt` |
| Password Hashing | `BCrypt.Net-Next` |
| Validation | `FluentValidation` 12 |
| Logging | `Serilog.AspNetCore` 10 (Console + File sinks) |
| Health Checks | `AspNetCore.HealthChecks.NpgSql` |
| API Docs | Swashbuckle / Swagger UI (native .NET 10 OpenAPI) |
| Rate Limiting | ASP.NET Core built-in `RateLimiter` |
| Containerisation | Docker + Docker Compose |

---

## Clean Architecture

The solution is divided into four projects that enforce a strict dependency rule — outer layers depend on inner layers; inner layers never depend on outer ones.

```
┌─────────────────────────────────────────────────────────┐
│  Reddish.Api          (Presentation)                    │
│  Controllers · Middleware · Program.cs · Dockerfile     │
├─────────────────────────────────────────────────────────┤
│  Reddish.Application  (Use Cases)                       │
│  DTOs · Interfaces · Validators · Services · Exceptions │
├─────────────────────────────────────────────────────────┤
│  Reddish.Infrastructure  (Data Access)                  │
│  EF Core · Repositories · Migrations · Seeders          │
├─────────────────────────────────────────────────────────┤
│  Reddish.Domain       (Core)                            │
│  Entities · Enums                                       │
└─────────────────────────────────────────────────────────┘
```

**Dependency direction:** `Api` → `Application` → `Domain` ← `Infrastructure`

The `Application` layer defines repository interfaces (`IUserRepository`, `IStudySessionRepository`, …); `Infrastructure` provides the concrete EF Core implementations. This means the entire business logic can be unit tested without touching a database.

---

## Project Structure

```
Reddish/
├── src/
│   ├── Reddish.Api/
│   │   ├── Controllers/          # AuthController, StudySessionController, DashboardController, …
│   │   ├── Middleware/           # ExceptionMiddleware, RequestLoggingMiddleware
│   │   └── Program.cs
│   │
│   ├── Reddish.Application/
│   │   ├── Common/               # AppException hierarchy, response wrappers
│   │   ├── DTOs/                 # Request / response models
│   │   ├── Interfaces/           # Repository and service interfaces
│   │   ├── Jobs/                 # Background jobs
│   │   ├── Services/             # AuthService, StudySessionService, DashboardService, …
│   │   └── Validators/           # FluentValidation validators
│   │
│   ├── Reddish.Domain/
│   │   ├── Entities/             # User, StudySession, Category, RefreshToken, UserSettings, Quote, …
│   │   └── Enums/                # SessionMode, SessionStatus, …
│   │
│   └── Reddish.Infrastructure/
│       ├── Migrations/           # EF Core migration history
│       ├── Persistence/          # AppDbContext, QuoteSeeder
│       ├── Repositories/         # EF Core repository implementations
│       └── Services/             # JwtTokenService, PasswordHashService
│
├── tests/
│   └── Reddish.Tests/
│
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
└── Reddish.slnx
```

---

## Authentication System

Reddish uses a **JWT + Refresh Token** pattern.

### Flow

```
POST /api/v1/auth/register  →  create account
POST /api/v1/auth/login     →  { accessToken, refreshToken }
        │
        ├── accessToken  →  short-lived (2 hours), sent as Bearer header
        └── refreshToken →  long-lived (30 days), stored by client, used to rotate tokens

POST /api/v1/auth/refresh   →  { new accessToken, new refreshToken }  (old refresh token revoked)
POST /api/v1/auth/logout    →  revoke refresh token
GET  /api/v1/auth/me        →  { id, email, fullName }  [requires Bearer token]
```

### Including the token in requests

```
Authorization: Bearer <accessToken>
```

### Refresh token rotation

Every call to `/api/v1/auth/refresh` revokes the submitted refresh token and issues a brand-new pair. Store both tokens on the client and replace them atomically on each refresh.

### Token claims

| Claim | Value |
|---|---|
| `sub` | User GUID |
| `email` | User email |
| `name` | User full name |
| `http://schemas.microsoft.com/ws/2008/06/identity/claims/role` | `"User"` (default) |

---

## Study Session Lifecycle

Sessions have a **status** field (`Active = 1`, `Paused = 2`, `Completed = 3`) and support two workflows.

### Workflow A — Live timer (Start / Pause / Resume / Stop)

```
POST /api/v1/studysession/start
        │  creates session with Status=Active
        │
        ├──►  POST /api/v1/studysession/{id}/pause    → Status=Paused, PausedAtUtc recorded
        │
        └──►  POST /api/v1/studysession/{id}/resume   → Status=Active, pause duration accumulated
                        │
                        └──►  POST /api/v1/studysession/{id}/stop
                                      │  Status=Completed
                                      │  DurationInMinutes = (total elapsed) − TotalPausedMinutes
                                      └──►  session saved to analytics
```

- Only one active session per user is permitted at a time.
- `GET /api/v1/studysession/active` returns the current in-progress session (if any).

### Workflow B — Log a completed session manually

```
POST /api/v1/studysession
     { categoryId, title, mode, startedAtUtc, endedAtUtc, notes }
```

Constraints:
- Session duration must be **> 0** and **≤ 720 minutes** (12 hours).
- `endedAtUtc` must be after `startedAtUtc`.
- `startedAtUtc` must not be in the future.

### Session modes

| Value | Name | Description |
|---|---|---|
| `1` | `Stopwatch` | Free-form timer |
| `2` | `Pomodoro` | Interval-based focus |

---

## Dashboard Analytics

`GET /api/v1/dashboard/summary` returns a single comprehensive object.

| Field | Description |
|---|---|
| `totalSessions` | All-time session count (includes a session in progress) |
| `totalFocusMinutes` | All-time total focus minutes |
| `todayFocusMinutes` | Focus minutes for today (UTC) |
| `thisWeekFocusMinutes` | Focus minutes this calendar week |
| `thisMonthFocusMinutes` | Focus minutes this calendar month |
| `dailyGoalMinutes` | User's configured daily target |
| `dailyGoalProgressPercentage` | `(todayFocusMinutes / dailyGoalMinutes) * 100`, capped at 100 |
| `dailyGoalCompleted` | `true` when daily goal is met |
| `weeklyGoalMinutes` / `weeklyGoalProgressPercentage` / `weeklyGoalCompleted` | Same for weekly goal |
| `monthlyGoalMinutes` / `monthlyGoalProgressPercentage` / `monthlyGoalCompleted` | Same for monthly goal |
| `currentStreak` | Consecutive days on which the streak target was reached |
| `longestStreak` | Historical best streak |
| `streakTargetMinutes` | Minutes needed per day to keep the streak (default 30) |
| `todayMinutesLeftForStreak` / `streakCompletedToday` | Today's progress towards the streak target |
| `last7Days` | Array of `{ day, minutes }` for the past 7 days |
| `categoryBreakdown` | Top 5 categories by total focus minutes `{ categoryName, totalMinutes }` |
| `recentSessions` | Last 5 sessions `{ title, durationInMinutes, startedAtUtc }` |

### Streak logic

A day counts towards the streak when the user's total focus time that day (UTC) reaches `streakTargetMinutes` (30 by default, configurable in settings). Until today's target is reached, the streak is counted up to yesterday; missing a full day resets it to zero. The longest streak is the longest run of qualifying days in the user's history.

---

## Validation and Exception Handling

### Validation (FluentValidation)

Every request DTO has a dedicated validator. Validation errors are returned as `400 Bad Request` with a structured error map:

```json
{
  "success": false,
  "message": "Validation failed",
  "errors": {
    "Email": ["Invalid email format."],
    "Password": ["Password must be at least 6 characters long."]
  }
}
```

Key validation rules:

| DTO | Rules |
|---|---|
| `RegisterRequest` | Name 2–100 chars; valid email; password 6–100 chars |
| `CreateCategoryRequest` | Name 2–50 chars |
| `CreateStudySessionRequest` | Title max 100 chars; notes max 1 000 chars; duration ≤ 720 min |
| `StartStudySessionRequest` | Title max 100 chars; notes max 1 000 chars |
| `UpdateSettingsRequest` | Daily goal 1–1 440 min; Pomodoro 1–180 min; weekly goal 1–10 080 min; monthly goal 1–44 640 min |

### Exception hierarchy

All domain errors extend `AppException` and carry an HTTP status code. The `ExceptionMiddleware` catches them and formats a consistent `ErrorResponse`.

| Exception | HTTP Status |
|---|---|
| `BadRequestException` | 400 |
| `UnauthorizedException` | 401 |
| `ForbiddenException` | 403 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| Unhandled `Exception` | 500 |

---

## Logging and Monitoring

### Serilog

Configured in `Program.cs` with two sinks:

- **Console** — structured output during development.
- **File** — rolling daily log files in `logs/log-.txt`, retained for **7 days**.

### Request logging

`RequestLoggingMiddleware` logs every HTTP request in the format:

```
[GET] /api/v1/dashboard/summary -> 200 -> 42ms
```

### Exception logging

`ExceptionMiddleware` logs all caught exceptions with their full stack trace via Serilog before returning the structured error response.

---

## Rate Limiting and Security

| Policy | Limit | Applied To |
|---|---|---|
| Global | 100 requests / minute per IP | All endpoints |
| `AuthPolicy` | 5 requests / minute per IP | `POST /register`, `POST /login`, `POST /refresh` |

Additional security measures:

- **HTTPS redirection** enabled.
- **CORS** restricted to `http://localhost:5173` and `http://localhost:3000` (set in `Program.cs`).
- **BCrypt** password hashing.
- **Ownership validation** — every resource operation verifies the authenticated user owns the record.
- **Duplicate prevention** — creating a category with a name the user already has is rejected (case-insensitive).
- **Single active session** — prevents multiple concurrent sessions per user.

---

## Docker Support

### Dockerfile (multi-stage)

```dockerfile
# Stage 1: build with the full SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
...
# Stage 2: lean runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
EXPOSE 8080
ENTRYPOINT ["dotnet", "Reddish.api.dll"]
```

### docker-compose.yml services

| Service | Image | Host Port | Container Port |
|---|---|---|---|
| `reddish-api` | built from `Dockerfile` | `5094` | `8080` |
| `reddish-db` | `postgres:16` | `5433` | `5432` |

The compose file reads JWT settings, database credentials and the PostgreSQL connection string from a `.env` file and passes them as environment variables, so the image stays configuration-agnostic.

---

## Environment Configuration

### appsettings.json (structure)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=reddish_db;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Issuer": "ReddishApi",
    "Audience": "ReddishClient",
    "Key": "<at-least-32-characters>"
  }
}
```

### Environment variables (override in production / Docker)

| Variable | Description |
|---|---|
| `ConnectionStrings__DefaultConnection` | Full PostgreSQL connection string |
| `Jwt__Issuer` | JWT issuer claim |
| `Jwt__Audience` | JWT audience claim |
| `Jwt__Key` | HMAC-SHA256 signing key, at least 32 characters — **must be changed in production** |

> **Security note:** The default JWT key in `appsettings.json` is for development only. Always override it via environment variable or secrets management before deploying.

---

## Running Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 16 running locally (or use Docker just for the DB — see below)

### Steps

```bash
# 1. Clone the repository
git clone https://github.com/ErkamUcan/Reddish.git
cd Reddish

# 2. Set the connection string (PowerShell)
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=reddish_db;Username=postgres;Password=postgres"

# 3. Restore dependencies
dotnet restore

# 4. Run the API (migrations and seeding run automatically on startup)
dotnet run --project src/Reddish.Api
```

The API will be available at the URLs printed in the console (`http://localhost:5094` by default).

### Run only the database with Docker

```bash
docker run -d \
  --name reddish-postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=reddish_db \
  -p 5432:5432 \
  postgres:16
```

---

## Running with Docker Compose

Create your `.env` file from the template first:

```bash
cp .env.example .env
```

Then edit `.env`:

- Set `JWT_KEY` to your own random value of **at least 32 characters**. With a shorter key, register and login fail with a 500 error.
- Set `POSTGRES_PASSWORD`, and use the same password in `CONNECTION_STRING`.

```bash
# Build and start everything (API + PostgreSQL)
docker-compose up --build

# Detached mode
docker-compose up --build -d

# Stop containers
docker-compose down

# Stop and remove the database volume
docker-compose down -v
```

Once running:

| URL | Purpose |
|---|---|
| `http://localhost:5094/swagger` | Swagger UI |
| `http://localhost:5094/health` | Health check |
| `localhost:5433` | PostgreSQL (credentials from your `.env`) |

Migrations run automatically on startup because the compose file sets `ASPNETCORE_ENVIRONMENT=Development`. Quote seeding runs on startup in every environment.

---

## Database Migrations

Pending migrations are applied automatically **only in the Development environment**. In production, apply them yourself before starting the API.

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> \
  --project src/Reddish.Infrastructure \
  --startup-project src/Reddish.Api

# Apply pending migrations
dotnet ef database update \
  --project src/Reddish.Infrastructure \
  --startup-project src/Reddish.Api

# Roll back to a specific migration
dotnet ef database update <MigrationName> \
  --project src/Reddish.Infrastructure \
  --startup-project src/Reddish.Api

# List all migrations
dotnet ef migrations list \
  --project src/Reddish.Infrastructure \
  --startup-project src/Reddish.Api
```

### Migration history

| Migration | Change |
|---|---|
| `InitialCreate` | Base schema (User, Category, StudySession, UserSettings) |
| `AddUserRole` | `Role` field on User |
| `MakeStudySessionCategoryRequired` | `CategoryId` made non-nullable |
| `AddRefreshTokens` | `RefreshToken` table |
| `UpdateUserSettingsFields` | Expanded settings fields |
| `AddQuotesSimple` | `Quote` table |
| `AddStudySessionStatusAndPauseFields` | `Status`, `PausedAtUtc`, `TotalPausedMinutes` on session |
| `AddStudySessionNotes` | `Notes` field on session |
| `AddWeeklyGoalMinutesToSettings` | `WeeklyGoalMinutes` setting |
| `AddMonthlyGoalMinutesToSettings` | `MonthlyGoalMinutes` setting |

---

## API Endpoints

### Auth — `/api/v1/auth`

| Method | Path | Auth | Rate Limited | Description |
|---|---|---|---|---|
| `POST` | `/register` | No | Yes (5/min) | Create account |
| `POST` | `/login` | No | Yes (5/min) | Get token pair |
| `GET` | `/me` | Bearer | No | Current user info |
| `POST` | `/refresh` | No | Yes (5/min) | Rotate tokens |
| `POST` | `/logout` | No | No | Revoke refresh token |

### Categories — `/api/v1/category`

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/` | Bearer | Create category |
| `GET` | `/` | Bearer | List all categories |
| `GET` | `/{id}` | Bearer | Get category by ID |
| `PUT` | `/{id}` | Bearer | Update category |
| `DELETE` | `/{id}` | Bearer | Delete category |

### Study Sessions — `/api/v1/studysession`

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/` | Bearer | Log a completed session |
| `GET` | `/` | Bearer | Paginated session list (filterable) |
| `GET` | `/{id}` | Bearer | Get session by ID |
| `PUT` | `/{id}` | Bearer | Update session |
| `DELETE` | `/{id}` | Bearer | Delete session |
| `POST` | `/start` | Bearer | Start a live session |
| `POST` | `/{id}/stop` | Bearer | Stop the active session |
| `GET` | `/active` | Bearer | Get current active session |
| `POST` | `/{id}/pause` | Bearer | Pause active session |
| `POST` | `/{id}/resume` | Bearer | Resume paused session |

**Query parameters for `GET /api/v1/studysession`:**

| Parameter | Type | Default | Description |
|---|---|---|---|
| `categoryId` | GUID | — | Filter by category |
| `from` | DateTime | — | Start date filter |
| `to` | DateTime | — | End date filter |
| `page` | int | 1 | Page number |
| `pageSize` | int | 10 | Results per page |

### Dashboard — `/api/v1/dashboard`

| Method | Path | Auth | Description |
|---|---|---|---|
| `GET` | `/summary` | Bearer | Full analytics summary |

### Settings — `/api/v1/settings`

| Method | Path | Auth | Description |
|---|---|---|---|
| `GET` | `/` | Bearer | Get user settings |
| `PUT` | `/` | Bearer | Update settings |

### Quotes — `/api/v1/quotes`

| Method | Path | Auth | Description |
|---|---|---|---|
| `GET` | `/random` | No | Get random motivational quote |

---

## API Response Format

Responses with a body use the shapes below. Logout and the category and study session `DELETE` endpoints return `204 No Content`.

### Success — `ApiResponse<T>`

```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "accessToken": "eyJhbGci...",
    "refreshToken": "d3f4a1b2...",
    "email": "user@example.com",
    "fullName": "Jane Doe"
  }
}
```

### Validation error — `ErrorResponse` (400)

```json
{
  "success": false,
  "message": "Validation failed",
  "errors": {
    "Title": ["Title is required."],
    "Notes": ["Notes must not exceed 1000 characters."]
  }
}
```

### Domain / server error — `ErrorResponse`

```json
{
  "success": false,
  "message": "User already has an active study session",
  "errors": null
}
```

### Paginated list — `ApiResponse<PagedResponse<T>>`

```json
{
  "success": true,
  "message": "Study sessions retrieved successfully",
  "data": {
    "items": [ "..." ],
    "page": 1,
    "pageSize": 10,
    "totalCount": 47,
    "totalPages": 5,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```

---

## Swagger and Health Check URLs

| Environment | Swagger UI | Health Check | OpenAPI JSON |
|---|---|---|---|
| Local (Development) | `http://localhost:5094/swagger` | `http://localhost:5094/health` | `http://localhost:5094/openapi/v1.json` |
| Docker Compose | `http://localhost:5094/swagger` | `http://localhost:5094/health` | `http://localhost:5094/openapi/v1.json` |

### Health check response

The endpoint returns plain text: `Healthy` with status 200, or `Unhealthy` with status 503 when PostgreSQL is unreachable.

---

## Frontend Integration Notes

These notes target React / Vue / Next.js consumers of the API.

### Token storage

Store both `accessToken` and `refreshToken` (e.g. `localStorage` or `httpOnly` cookies). The access token expires after **2 hours**; the refresh token after **30 days**.

### Automatic token refresh

Intercept `401 Unauthorized` responses, call `POST /api/v1/auth/refresh` with the stored `refreshToken`, replace both tokens atomically, and retry the original request. Implement this in a single Axios/fetch interceptor to avoid race conditions.

### CORS allowed origins

The backend currently allows `http://localhost:5173` (Vite) and `http://localhost:3000` (CRA / Next.js). Add your production domain to the `FrontendPolicy` CORS policy in `Program.cs` before deploying.

### Reconstructing elapsed time on the client

`GET /api/v1/studysession/active` returns `startedAtUtc`, `pausedAtUtc`, `totalPausedMinutes`, and `status`. Use these to compute elapsed time without relying on local timer state:

```
elapsedSeconds =
  (now − startedAtUtc) − (totalPausedMinutes * 60)
  − (status === "Paused" ? (now − pausedAtUtc) : 0)
```

### Dashboard polling

`GET /api/v1/dashboard/summary` is safe to call on window focus or after a session completes to refresh streaks and goal progress.

### Settings initialisation

`GET /api/v1/settings` auto-creates default settings on first call — no separate POST is needed to initialise a new user's settings.

### Motivational quotes

`GET /api/v1/quotes/random` requires no authentication and can be called on any public/splash screen.

### Pagination

Use `page` and `pageSize` query parameters with `GET /api/v1/studysession`. The `PagedResponse` includes `totalPages`, `hasNextPage`, and `hasPreviousPage` to drive pagination UI directly.

---

## Testing

### Test project

Tests live in `tests/Reddish.Tests/`.

### Run all tests

```bash
dotnet test
```

### Run with detailed output

```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run a specific project

```bash
dotnet test tests/Reddish.Tests/Reddish.Tests.csproj
```

---

Reddish is an independent project built from the ground up with a genuine focus on learning. Rather than letting autonomous AI agents generate the codebase hands-off, I wrote the backend myself and worked extensively through AI chats to review, format, and refine my own code—getting real, hands-on experience with how each layer fits together.

While this repository houses that backend foundation, the true signature of Reddish lies in its UI and UX. I have poured dedicated artistic effort into its visual identity—including custom visuals carefully directed and refined alongside AI tools rather than generated blindly. Development is actively ongoing, picking up right where I left off, with a single glimpse of that visual side shared below.

> **P.S.** Yes, I just said no autonomous agents. Then the README needed fixing. One agent was let in for that final cleanup (plus a few small config fixes), found out how out of date my docs were, and was politely shown the door. The backend is still my own work; the agent only did the paperwork. 🐾

![Reddish home screen: a red panda sitting on a flowery hillside at sunset, above cards for focus timer, weekly progress, study streak and quick journal](docs/images/reddish-ui-preview.webp)

*This is a sample concept design showing the intended look and feel, not a screenshot of a finished frontend.*
