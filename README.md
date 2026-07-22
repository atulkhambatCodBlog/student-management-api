# Student Management System — ASP.NET Core Web API

A layered (Controller → Service → Repository) Web API for managing students, built for the Zest India IT full-stack assignment.

## Tech
- .NET 8, ASP.NET Core Web API
- EF Core + SQL Server
- JWT Bearer authentication
- Serilog (console + rolling file logs)
- Global exception handling middleware
- Swagger / OpenAPI
- xUnit + Moq unit tests

## Project structure
```
StudentManagementSystem/
├── src/
│   ├── StudentManagementSystem.API/            # Controllers, Program.cs, middleware
│   ├── StudentManagementSystem.Core/           # Entities, DTOs, interfaces, exceptions
│   └── StudentManagementSystem.Infrastructure/ # EF Core DbContext, repository, service impl
└── tests/
    └── StudentManagementSystem.Tests/          # Unit tests
```

## Setup

### 1. Prerequisites
- .NET 8 SDK
- SQL Server (local, Express, or Docker)

### 2. Configure the database
Edit `src/StudentManagementSystem.API/appsettings.json` → `ConnectionStrings:DefaultConnection` to point at your SQL Server instance.

For local secrets, prefer user-secrets instead of committing real values:
```bash
cd src/StudentManagementSystem.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "JwtSettings:Secret" "<a long random string, 32+ chars>"
```

### 3. Restore and build
```bash
cd StudentManagementSystem
dotnet restore
dotnet build
```

### 4. Create the database (EF Core migrations)
```bash
cd src/StudentManagementSystem.API
dotnet tool install --global dotnet-ef   # if not already installed
dotnet ef migrations add InitialCreate --project ../StudentManagementSystem.Infrastructure --startup-project .
dotnet ef database update --project ../StudentManagementSystem.Infrastructure --startup-project .
```

### 5. Run the API
```bash
dotnet run --project src/StudentManagementSystem.API
```
Swagger UI opens at `https://localhost:<port>/swagger`.

### 6. Authenticate
`POST /api/auth/login`
```json
{ "username": "admin", "password": "Admin@123" }
```
Copy the returned token, then click **Authorize** in Swagger and enter `Bearer <token>`.

> These are demo credentials hardcoded in `AuthController` for assignment purposes. In production, replace with a `Users` table, hashed passwords (e.g. BCrypt/Identity), and a proper login flow.

### 7. Student endpoints (all require the Bearer token)
| Method | Route              | Description        |
|--------|--------------------|---------------------|
| GET    | /api/students       | Get all students   |
| GET    | /api/students/{id}  | Get student by id  |
| POST   | /api/students       | Add new student    |
| PUT    | /api/students/{id}  | Update student     |
| DELETE | /api/students/{id}  | Delete student      |

`POST`/`PUT` body:
```json
{ "name": "Atul Sharma", "email": "atul@example.com", "age": 22, "course": "B.Tech CSE" }
```

## Running tests
```bash
dotnet test
```

## Notes / design decisions
- **Layered architecture**: Controllers only orchestrate; business logic sits in `StudentService`; data access is isolated behind `IStudentRepository` so the persistence layer can be swapped or mocked.
- **Global exception handling**: `ExceptionMiddleware` catches unhandled exceptions, maps known exceptions (e.g. `NotFoundException`) to proper HTTP status codes, and returns a consistent JSON error shape.
- **Logging**: Serilog logs to console and a daily rolling file under `Logs/`, plus structured request logging via `UseSerilogRequestLogging()`.
- **Security**: All student endpoints are `[Authorize]`-protected; JWT settings (secret/issuer/audience/expiry) are read from configuration, not hardcoded in code.

## Possible extensions (bonus)
- Dockerfile for containerized deployment
- React/Angular front-end consuming these endpoints
- Real `Users` table with hashed passwords + refresh tokens
"# student-management-api" 
