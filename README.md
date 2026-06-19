# PRN232 LAB 2 - Advanced REST API & Security

ASP.NET Core 8 RESTful API for a Learning Management System (LMS), extended from Lab 1.

## Architecture

- `PRN232.LMS.API`: controllers, model binding, API versioning, middleware, JWT configuration, Swagger
- `PRN232.LMS.Services`: business rules, FluentValidation, authentication, token rotation, request/response/business models
- `PRN232.LMS.Repositories`: EF Core entities, SQL Server context, generic repository

Controllers and repositories do not contain business rules. Entities are mapped to response models before being returned.

## Lab 2 requirement checklist

| Requirement | Implementation |
| --- | --- |
| 3-layer architecture | API, Services, Repositories projects |
| Database | Lab 1 tables plus `User` and `RefreshToken` |
| Model separation | Entity, Business, Request, Response models |
| Content negotiation | JSON/XML formatters and HTTP 406 for unsupported `Accept` |
| Model binding | Explicit route, query, body, and `X-Request-Id` header binding |
| Validation | DataAnnotations, FluentValidation, and FPTU student-code custom validation |
| Advanced routing | Constraints, named route, nested course/student routes |
| API versioning | `/api/v1/...` and `/api/v2/students` |
| Middleware | Global exception handling and request logging with elapsed time/status |
| Security | PasswordHasher, JWT, role authorization, hashed refresh tokens with rotation |
| Deployment/docs | Docker Compose and Swagger JWT Authorize button |

## Run with Docker Compose

Optional: copy `.env.example` to `.env` and replace `JWT_SECRET` with a private value of at least 32 characters. If it is omitted, Compose injects a development-only fallback value.

```powershell
docker compose up -d --build
docker compose ps
```

Services:

- Swagger: `http://localhost:8082/swagger`
- API: `http://localhost:8082`
- SQL Server: `localhost,14333`
- Database: `PRN232Lab2Lms`

Port 8082 is the default host API port. Override it when needed:

```powershell
$env:API_PORT = "8090"
docker compose up -d
```

Stop containers without deleting the database volume:

```powershell
docker compose down
```

## Run locally

Start only SQL Server, then run the API with its launch profile. The JWT secret is supplied as an environment variable by `launchSettings.json` for local development.

```powershell
docker compose up -d sqlserver
dotnet run --project PRN232.LMS.API --launch-profile http
```

Local Swagger: `http://localhost:5083/swagger`

## Seed accounts

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `123456` | `Admin` |
| `student` | `123456` | `Student` |

Passwords are hashed with ASP.NET Core `PasswordHasher`; plaintext passwords are never stored.

## Authentication

Login:

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "123456"
}
```

Refresh token:

```http
POST /api/auth/refresh-token
Content-Type: application/json

{
  "refreshToken": "token returned by login"
}
```

Refresh tokens are stored as SHA-256 hashes and rotated after each successful refresh. Reusing a rotated token returns HTTP 401.

Use the Swagger **Authorize** button or send:

```http
Authorization: Bearer <access-token>
```

- POST and PUT resource endpoints require an authenticated user.
- DELETE resource endpoints require the `Admin` role.
- GET resource endpoints are public.

## Main routes

Version 1:

- `/api/v1/semesters`
- `/api/v1/courses`
- `/api/v1/subjects`
- `/api/v1/students`
- `/api/v1/enrollments`
- `/api/v1/courses/{courseId}/students`
- `/api/v1/courses/{courseId}/enrollments`

Version 2 demonstration:

- `/api/v2/students`
- `/api/v2/students/{id}`

Required unversioned nested route:

- `/api/courses/{courseId}/students`

Every list route continues to support Lab 1 features:

- `search`
- `sort`, including descending fields such as `sort=fullName,-dateOfBirth`
- `page` and `size`
- `fields`, such as `fields=studentId,studentCode,fullName`
- `expand`, such as `expand=enrollments,courses`

Example:

```http
GET /api/v1/students?search=nguyen&sort=studentCode&page=1&size=10&fields=studentId,studentCode,fullName&expand=enrollments
```

## Content negotiation

```http
GET /api/v1/students/1
Accept: application/json
```

```http
GET /api/v1/students/1
Accept: application/xml
```

JSON and XML also work with collection `fields` and `expand`. Unsupported formats such as `Accept: text/csv` return HTTP 406.

## Student validation example

```json
{
  "studentCode": "SE19886",
  "fullName": "Nguyen Van An",
  "email": "an.nguyen@fpt.edu.vn",
  "phone": "0901234567",
  "dateOfBirth": "2000-01-01"
}
```

Student codes must follow the FPTU rule (`SE19886`, `CE18793`, etc.) and students must be at least 16 years old.

## Build verification

```powershell
dotnet restore PRN232.LAB2.sln
dotnet build PRN232.LAB2.sln --no-restore
docker compose config --quiet
```

The database is created and seeded automatically on first API startup with 5 semesters, 20 courses, 10 subjects, 50 students, 500 enrollments, and 2 users.
