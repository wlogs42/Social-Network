# SocialNetwork

Full-stack application: ASP.NET Core Web API (Clean Architecture) + Angular.

## Stack

- **Backend:** .NET 11, ASP.NET Core, EF Core 11, SQL Server, BCrypt
- **Frontend:** Angular 22 (standalone, zoneless, signals), Reactive Forms

## Structure

```
backend/
  SocialNetwork.Domain           entities and business rules
  SocialNetwork.Application      use cases, contracts, abstractions
  SocialNetwork.Infrastructure   EF Core persistence, password hashing
  SocialNetwork.API              controllers, error handling, composition root
frontend/
  src/app/core                   app-wide services (API config, error mapping)
  src/app/layout                 application shell
  src/app/features/users         users feature: data-access, models, pages
```

Dependencies point inward: `API → Infrastructure → Application → Domain`.

## Getting started

### Prerequisites

- .NET SDK 11
- Node.js and npm
- Docker (for SQL Server)
- EF Core CLI: `dotnet tool install -g dotnet-ef`

### 1. Database

```bash
docker run -d --name sqlserver -p 1433:1433 \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='<your-password>' \
  mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Backend

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=SocialNetworkDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True;" \
  --project SocialNetwork.API
dotnet ef database update -p SocialNetwork.Infrastructure -s SocialNetwork.API
dotnet run --project SocialNetwork.API --launch-profile http
```

API: http://localhost:5214 · Swagger: http://localhost:5214/swagger

### 3. Frontend

```bash
cd frontend
npm install
npm start
```

App: http://localhost:4200. Requests to `/api` are proxied to the backend (`frontend/proxy.conf.json`).

## API

| Method | Route                       | Description     |
| ------ | --------------------------- | --------------- |
| GET    | `/api/users`                | List users      |
| GET    | `/api/users/{id}`           | Get user        |
| POST   | `/api/users`                | Create user     |
| PUT    | `/api/users/{id}`           | Update profile  |
| PUT    | `/api/users/{id}/password`  | Change password |
| DELETE | `/api/users/{id}`           | Delete user     |

Errors are returned as RFC 9457 Problem Details (`400`, `404`, `409`).
