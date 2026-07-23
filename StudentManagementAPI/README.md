# Student Management API

## Overview

Student Management API is a RESTful Web API built using ASP.NET Core 8. It provides CRUD operations for managing students and implements JWT Authentication, Layered Architecture, Global Exception Handling, Serilog Logging, and Swagger documentation.

---

## Technologies Used

- ASP.NET Core 8 Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Serilog
- Swagger (OpenAPI)
- Repository Pattern
- Service Layer
- Dependency Injection

---

## Project Structure

```
StudentManagementAPI
│
├── Authentication
├── Controllers
├── Data
├── DTOs
├── Middleware
├── Models
├── Repositories
├── Services
├── Logs
├── appsettings.json
└── Program.cs
```

---

## Features

- Get all students
- Get student by Id
- Add new student
- Update student
- Delete student
- JWT Authentication
- Global Exception Handling
- Serilog Logging
- Swagger Documentation

---

## Database

Database Name

```
StudentDB
```

Student Table

| Column | Type |
|---------|------|
| Id | int |
| Name | nvarchar(100) |
| Email | nvarchar(100) |
| Age | int |
| Course | nvarchar(100) |
| CreatedDate | datetime |

---

## How to Run

### Clone Repository

```bash
git clone <repository-url>
```

### Configure Database

Update the connection string in **appsettings.json**

```
Server=localhost;
Database=StudentDB;
Trusted_Connection=True;
TrustServerCertificate=True;
```

### Run

Open the solution in Visual Studio.

Press **F5**.

Swagger will open automatically.

---

## Authentication

Login Endpoint

```
POST /api/Auth/login
```

Sample Request

```json
{
  "username": "admin",
  "password": "password123"
}
```

Copy the generated JWT token.

Click **Authorize** in Swagger.

Paste

```
Bearer <JWT Token>
```

Now all Student APIs can be accessed.

---

## API Endpoints

| Method | Endpoint |
|---------|----------|
| POST | /api/Auth/login |
| GET | /api/Student |
| GET | /api/Student/{id} |
| POST | /api/Student |
| PUT | /api/Student/{id} |
| DELETE | /api/Student/{id} |

---

## Logging

Logs are generated using Serilog.

```
Logs/
```

---

## Author

Shweta Holkar