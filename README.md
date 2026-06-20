# LogiTrack

A logistics order management REST API built as a capstone project for the **Microsoft Backend Certificate** program.

> **For educational/test purposes only.**

---

## Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10 / ASP.NET Core |
| Database | MySQL 8.4 via Pomelo EF Core |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Validation | FluentValidation 11 |
| Caching | IMemoryCache (30 s TTL) |
| Logging | Serilog → Console |
| Testing | NUnit 4 + EF Core SQLite in-memory |
| Containers | Docker / Docker Compose |
| CI/CD | GitHub Actions |

---

## Projects

| Project | Purpose |
|---|---|
| `LogiTrack` | API host — controllers, middleware, filters, startup |
| `LogiTrack.Core` | Domain models, interfaces, validators, services, constants |
| `LogiTrack.Infrastructure` | EF Core context, repositories, Identity/JWT services |
| `LogiTrack.Tests` | NUnit unit and integration tests |

### Architecture

```
LogiTrack (API)
├── Configuration/   AppConfig, DependencyConfig
├── Controllers/     AuthController, InventoryController, OrdersController
├── Filters/         ResponseTimingFilter
└── Middleware/      ExceptionHandlingMiddleware

LogiTrack.Core
├── Constants/       Roles, PolicyNames, CacheKeys, UserRole (enum)
├── Interfaces/      IInventoryService, IOrderService, IAuthService, ITokenService
│   └── Repositories/  IInventoryRepository, IOrderRepository
├── Models/          InventoryItem, Order, ApplicationUser
├── Requests/        RegisterRequest, LoginRequest
├── Services/        InventoryService, OrderService
└── Validators/      FluentValidation validators

LogiTrack.Infrastructure
├── Data/
│   ├── LogiTrackContext.cs
│   └── Configurations/   EF Fluent API entity configs
├── Repositories/    InventoryRepository, OrderRepository
└── Services/        AuthService, TokenService
```

---

## Environment Variables

Sensitive configuration is kept out of source control using a `.env` file.

```bash
# 1. Copy the example file
cp .env.example .env

# 2. Edit .env with your values
```

`.env.example` is committed to git as a template. `.env` is gitignored and must never be committed.

| Variable | Used by | Description |
|---|---|---|
| `MYSQL_ROOT_PASSWORD` | Docker Compose, API | MySQL root password |
| `MYSQL_DATABASE` | Docker Compose, API | Database name |
| `JWT_KEY` | API | JWT signing secret (min 32 chars) |
| `JWT_ISSUER` | API | JWT issuer claim |
| `JWT_AUDIENCE` | API | JWT audience claim |
| `JWT_EXPIRES_MINUTES` | API | Token lifetime in minutes |

Docker Compose reads `.env` automatically and injects the variables into both services. The API receives them as ASP.NET Core environment variable overrides (e.g. `ConnectionStrings__DefaultConnection`).

---

## Getting Started

### Option A — Docker (recommended)

```bash
# 1. Set up environment variables
cp .env.example .env
# Edit .env with your passwords / secrets

# 2. Build and start MySQL + API
docker compose up --build

# 3. API is available at http://localhost:8080/swagger
```

To stop and remove containers:

```bash
docker compose down
```

### Option B — Local (no Docker)

Requires a running MySQL 8.4 instance.

**1. Set connection string** in `LogiTrack/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=LogiTrack;User=root;Password=YOUR_PASSWORD;"
}
```

**2. Run migrations:**

```bash
dotnet ef migrations add InitialCreate --project LogiTrack.Infrastructure --startup-project LogiTrack
dotnet ef database update --project LogiTrack.Infrastructure --startup-project LogiTrack
```

**3. Run the API:**

```bash
dotnet run --project LogiTrack
```

Swagger UI: `https://localhost:{port}/swagger`

---

## Running Tests

Tests use an in-memory SQLite database — no MySQL or `.env` required.

```bash
dotnet test
```

---

## CI/CD

The GitHub Actions workflow at `.github/workflows/ci-cd.yml` runs on every push and pull request to `main`:

| Job | Runs when | What it does |
|---|---|---|
| `build-and-test` | every push / PR | build → test → upload TRX results |
| `docker-build` | tests pass | build Docker image with layer cache |
| `deploy-staging` | push to `main` | deploy to staging (mocked) |
| `deploy-production` | staging passes | deploy to production (mocked, manual approval gate) |

To enable the production approval gate: **GitHub → Settings → Environments → production → Required reviewers**.

---

## API Endpoints

| Method | Route | Auth |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/inventory` | Authenticated |
| POST | `/api/inventory` | Manager |
| DELETE | `/api/inventory/{id}` | Manager |
| GET | `/api/orders` | Authenticated |
| GET | `/api/orders/{id}` | Authenticated |
| POST | `/api/orders` | Manager |
| DELETE | `/api/orders/{id}` | Manager |
