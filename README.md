# AIUB Course API Project

ASP.NET Core Web API project for course management, built as an AIUB course project.

## Features
- Course CRUD API (create, read, update, delete)
- DTOs for course create/update/response
- AutoMapper mapping
- Entity Framework Core with SQL Server
- Repository/service layer
- EF Core migrations with seeded courses

## Tech Stack
- ASP.NET Core (.NET 10)
- Entity Framework Core
- SQL Server
- AutoMapper

## Run Locally
1. Update `ApiProject/appsettings.json` connection string if needed.
2. Run migrations: `dotnet ef database update --project ApiProject`
3. Run: `dotnet run --project ApiProject`

## API
- `GET /api/Course` - list courses
- `GET /api/Course/{id}` - get one course
- `POST /api/Course` - create course
- `PUT /api/Course/{id}` - update course
- `DELETE /api/Course/{id}` - delete course
