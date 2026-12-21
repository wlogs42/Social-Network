# SocialNetwork

Full-stack application: ASP.NET Core Web API (Clean Architecture) + Angular.

## Stack

- **Backend:** .NET 11, ASP.NET Core, EF Core 11, SQL Server, JWT, BCrypt, MailKit
- **Frontend:** Angular 22 (standalone, zoneless, signals), Reactive Forms

## Structure

```
backend/
  SocialNetwork.Domain           entities and business rules
  SocialNetwork.Application      use cases, contracts, abstractions
  SocialNetwork.Infrastructure   EF Core persistence, JWT, hashing, email delivery
  SocialNetwork.API              controllers, auth setup, rate limiting, error handling
frontend/
  src/app/core                   API config, auth session, interceptor, guards, validators
  src/app/layout                 application shell and auth layout
  src/app/features/auth          sign in, sign up, email confirmation, password reset
  src/app/features/account       profile summary, password change, sessions
  src/app/features/users         users feature: data-access, pages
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
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 64)" --project SocialNetwork.API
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

## Authentication

- Short-lived JWT access token (15 min) kept in memory on the client, sent as `Authorization: Bearer`.
- Refresh token (14 days) in an `HttpOnly`, `SameSite=Strict` cookie scoped to `/api/auth`; stored hashed, rotated on every use. Reusing an old refresh token revokes the whole session family.
- Every request checks the user's security stamp, so password change, deactivation, role or email change invalidate issued access tokens immediately.
- Email confirmation is required before the first sign-in. Confirmation and reset links are single-use, hashed in the database and expire (24 h / 1 h).
- Account lockout after 5 failed attempts for 15 minutes, plus per-IP rate limiting on auth endpoints.
- Sign-up, password reset and resend confirmation never reveal whether an email is registered.

In development emails are written to the API log. To see them as real emails, run Mailpit and point the API at it:

```bash
docker run -d --name socialnetwork-mailpit -p 1025:1025 -p 8025:8025 axllent/mailpit
dotnet user-secrets set "Email:Smtp:Host" "localhost" --project SocialNetwork.API
dotnet user-secrets set "Email:Smtp:Port" "1025" --project SocialNetwork.API
dotnet user-secrets set "Email:Smtp:Security" "None" --project SocialNetwork.API
```

Inbox: http://localhost:8025. For real delivery configure SMTP (`Email:Smtp:Security` is `StartTls` by default):

```bash
dotnet user-secrets set "Email:Smtp:Host" "smtp.example.com" --project SocialNetwork.API
dotnet user-secrets set "Email:Smtp:Username" "<user>" --project SocialNetwork.API
dotnet user-secrets set "Email:Smtp:Password" "<password>" --project SocialNetwork.API
```

Outside development the API refuses to start without SMTP and a JWT signing key.

To grant admin rights:

```sql
UPDATE Users SET Role = 'Admin' WHERE Username = '<username>';
```

## API

| Method | Route                            | Access        | Description                          |
| ------ | -------------------------------- | ------------- | ------------------------------------ |
| POST   | `/api/auth/register`             | anonymous     | Sign up, sends confirmation email    |
| POST   | `/api/auth/login`                | anonymous     | Sign in by username or email         |
| POST   | `/api/auth/refresh`              | cookie        | Rotate refresh token, new access JWT |
| POST   | `/api/auth/logout`               | cookie        | End current session                  |
| POST   | `/api/auth/logout-all`           | authenticated | End all sessions                     |
| POST   | `/api/auth/confirm-email`        | anonymous     | Confirm email with token             |
| POST   | `/api/auth/resend-confirmation`  | anonymous     | Send a new confirmation link         |
| POST   | `/api/auth/forgot-password`      | anonymous     | Send password reset link             |
| POST   | `/api/auth/reset-password`       | anonymous     | Set new password with token          |
| POST   | `/api/auth/change-password`      | authenticated | Change password                      |
| GET    | `/api/auth/me`                   | authenticated | Current user                         |
| GET    | `/api/users`                     | authenticated | List users                           |
| GET    | `/api/users/{id}`                | authenticated | Get user                             |
| POST   | `/api/users`                     | admin         | Create user                          |
| PUT    | `/api/users/{id}`                | self / admin  | Update profile; status/role by admin |
| DELETE | `/api/users/{id}`                | self / admin  | Delete user                          |

Errors are returned as RFC 9457 Problem Details (`400`, `401`, `403`, `404`, `409`, `429`).
