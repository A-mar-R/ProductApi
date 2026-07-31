# Product API (.NET 8)

A RESTful Product Management API built with **.NET 8** using **Clean Architecture**, **Entity Framework Core**, and **SQL Server**. The project demonstrates industry-standard architecture, secure authentication, validation, pagination, API versioning, and unit testing.
<img width="1132" height="672" alt="image" src="https://github.com/user-attachments/assets/445350e9-95a5-4dcc-a5ce-8a1fd210acd5" />

---

# Features

- RESTful CRUD APIs
- Clean Architecture
- Repository Pattern
- Unit of Work
- Entity Framework Core
- SQL Server
- JWT Authentication
- Refresh Token Authentication
- Role-Based Authorization
- Password Hashing
- API Versioning
- Pagination
- FluentValidation
- Global Exception Handling Middleware
- AutoMapper
- Swagger / OpenAPI
- Serilog Logging
- CORS Policy
- Security Headers
- Unit Testing using xUnit and Moq
- Async/Await throughout the application

---

# Technology Stack

| Technology | Version |
|------------|---------|
| .NET | 8 |
| ASP.NET Core Web API | 8 |
| Entity Framework Core | 8 |
| SQL Server | SQL Server |
| AutoMapper | Latest |
| FluentValidation | Latest |
| JWT | Authentication |
| Serilog | Structured Logging |
| Swagger | OpenAPI |
| xUnit | Unit Testing |
| Moq | Mocking Framework |

---

# Project Structure

```
ProductApi
│
├── API
│   ├── Controllers
│   ├── Middleware
│   ├── Program.cs
│   └── appsettings.json
│
├── Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Mapping
│   ├── Pagination
│   ├── Services
│   └── Validators
│
├── Domain
│   └── Entities
│
├── Infrastructure
│   ├── Data
│   │   ├── Configurations
│   │   ├── Repositories
│   │   ├── UnitOfWork
│   │   └── ApplicationDbContext
│   │
│   ├── Identity
│   │   ├── JwtService
│   │   ├── AuthService
│   │   ├── PasswordHasherService
│   │   └── IdentitySeeder
│   │
│   └── Migrations
│
└── Application.Tests
    ├── Services
    └── Mapping
```

---

# Authentication Flow

## User Registration

```
Client
   │
   ▼
Register API
   │
   ▼
Validate Request
   │
   ▼
Hash Password
   │
   ▼
Save User
```

---

## Login

```
Client
   │
   ▼
Login API
   │
   ▼
Verify Username
   │
   ▼
Verify Password
   │
   ▼
Generate JWT
   │
   ▼
Generate Refresh Token
   │
   ▼
Store Refresh Token
   │
   ▼
Return Tokens
```

---

## Refresh Token

```
Expired Access Token
          │
          ▼
Refresh Token API
          │
          ▼
Validate Refresh Token
          │
          ▼
Revoke Old Token
          │
          ▼
Generate New JWT
          │
          ▼
Generate New Refresh Token
```

---

# API Endpoints

## Authentication
<img width="1492" height="348" alt="image" src="https://github.com/user-attachments/assets/e783c9e0-4a01-4d52-be41-301d001d912f" />

| Method | Endpoint |
|--------|----------|
| POST | `/api/v1/Auth/Register` |
| POST | `/api/v1/Auth/Login` |
| POST | `/api/v1/Auth/RefreshToken` |

---

## Products
<img width="1472" height="337" alt="image" src="https://github.com/user-attachments/assets/1141889a-dece-4fcc-9907-ededfbbe4a50" />

| Method | Endpoint | Authorization |
|--------|----------|---------------|
| GET | `/api/v1/Products` | Authenticated User |
| GET | `/api/v1/Products/{id}` | Authenticated User |
| POST | `/api/v1/Products` | Admin |
| PUT | `/api/v1/Products/{id}` | Admin |
| DELETE | `/api/v1/Products/{id}` | Admin |

---

## Items
<img width="1466" height="336" alt="image" src="https://github.com/user-attachments/assets/6594632c-b1d4-4dcd-b616-5a65eb949e03" />

| Method | Endpoint |
|--------|----------|
| GET | `/api/v1/Items` |
| GET | `/api/v1/Items/{id}` |
| POST | `/api/v1/Items` |
| PUT | `/api/v1/Items/{id}` |
| DELETE | `/api/v1/Items/{id}` |

---

# Pagination

Collection endpoints support pagination.
<img width="1436" height="411" alt="image" src="https://github.com/user-attachments/assets/7f64f87f-2a36-40b6-9a07-9944f55fc12b" />
<img width="1417" height="467" alt="image" src="https://github.com/user-attachments/assets/8cfbfbe0-05ed-48a7-911a-45fa283da214" />

Example:

```
GET /api/v1/Products?pageNumber=1&pageSize=10
```

Example Response

```json
{
  "data": [],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 50,
  "totalPages": 5
}
```

---

# Validation

Request validation is implemented using **FluentValidation**.
<img width="1427" height="286" alt="image" src="https://github.com/user-attachments/assets/73cb2f6c-21a9-42d4-975f-06c4974a5ed1" />
<img width="1417" height="277" alt="image" src="https://github.com/user-attachments/assets/69f4baa6-e21b-4fd7-ae0d-e5d33b03ea51" />

Examples include:

- Required fields
- Maximum length validation
- Quantity validation
- Business rule validation

---

# Exception Handling

Global exception handling middleware provides consistent error responses.

Example:

```json
{
    "statusCode":500,
    "message":"Internal Server Error"
}
```

---

# Security
<img width="1047" height="128" alt="image" src="https://github.com/user-attachments/assets/334ce88d-fbf6-428e-87ba-1ac9c167931b" />
<img width="1420" height="208" alt="image" src="https://github.com/user-attachments/assets/c6f88801-e584-45a7-8233-0bae434ee971" />
<img width="643" height="280" alt="image" src="https://github.com/user-attachments/assets/2939660e-4d55-4d8f-9c72-f8cc3f5302a5" />
<img width="916" height="342" alt="image" src="https://github.com/user-attachments/assets/7081fbd4-8e1b-452a-9ac9-12d4071b537d" />

- JWT Authentication
- Refresh Token Rotation
- Password Hashing
- Role-Based Authorization
- HTTPS Redirection
- CORS Policy
- Security Headers
- Request Validation

---

# Performance Optimizations

- Entity Framework `AsNoTracking()` for read-only queries
- Pagination for collection endpoints
- Async/Await implementation
- Repository Pattern
- Unit of Work

---

# Logging

Structured logging is implemented using **Serilog**.

Logs are written to:

```
Logs/
```

---

# Database
<img width="246" height="231" alt="image" src="https://github.com/user-attachments/assets/259b41ab-d25c-4115-9f2d-007692444b91" />

Database Provider

- SQL Server

Tables

- Products
- Items
- Users
- RefreshTokens

Entity Framework Core Migrations are used for database management.

---

# Environment Setup

## Clone Repository

```bash
git clone https://github.com/<your-username>/ProductApi.git
```

---

## Configure Database

Update the SQL Server connection string in:

```
API/appsettings.json
```

---

## Apply Migrations

Using Package Manager Console:

```powershell
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef database update
```

---

## Run the Application

```bash
dotnet run
```

Swagger UI:

```
https://localhost:5001/swagger
```

---

# Testing

The solution includes an **Application.Tests** project.
<img width="1005" height="483" alt="image" src="https://github.com/user-attachments/assets/e2d8e521-a582-43a0-8456-d21c8c6be69f" />

Testing framework:

- xUnit
- Moq

Current tests include service and AutoMapper validation.

Run tests:

```bash
dotnet test
```

---

# Design Patterns

- Clean Architecture
- Repository Pattern
- Unit of Work
- Dependency Injection
- DTO Pattern

---

# Future Enhancements

- Response Compression
- Docker Compose
- Integration Tests
- CI/CD Pipeline
- Redis Caching
- Rate Limiting

---

# Author

**Amar Jadhav**

.NET Developer
