# Student Management API

**Developer:** Youssef Wagih  
**Track:** IDA 2  

An ASP.NET Core 10.0 Web API for managing students and departments. This project implements clean architecture patterns, secure role-based identity management, custom database-backed JWT Refresh Tokens, async request cancellation handling, and structured logging.

---

## Core Features and Architecture

### 1. Design Patterns
*   **Repository and Unit of Work:** Decouples the data access layer (Entity Framework Core) from the business logic, promoting testability and ensuring transactional integrity using a single SaveChangesAsync call through the Unit of Work.
*   **Generic Repository (`IGenericRepo<T>`):** Minimizes duplicate data access code by providing generic CRUD operations while supporting eager loading of navigation properties via includes.
*   **Data Transfer Objects (DTOs):** Maps internal database models to dedicated DTOs to hide domain entities from the public API contract.
*   **Object Mapping:** Uses Mapster for memory-efficient mapping between database entities and DTOs.

### 2. Security and Identity
*   **ASP.NET Core Identity:** Standardized user management supporting password hashing, user registration, and role management.
*   **Role-Based Access Control (RBAC):** Restricts endpoints using role assertions (`Admin` and `Student`). Security roles are seeded on application startup.
*   **JWT Bearer Authentication:** Secures API routes using JSON Web Tokens signed with symmetric security keys.
*   **Database-Backed Refresh Tokens:** Implements a token renewal flow. Access tokens are short-lived and renewed using a database-tracked Refresh Token stored on the ApplicationUser model.
*   **Token Revocation:** Invalidate active refresh tokens on logout to terminate user sessions.

### 3. Custom Input Validation
Leverages custom verification attributes to validate incoming request data:
*   `[UniqueEmail]`: Checks student creation/updating to verify the email address is not already registered in the database.
*   `[UniqueDepartmentName]`: Ensures department names are unique.
*   `[DateInPast]`: Validates that birthdates are not in the future.
*   `[DateMatchAge]`: Cross-checks a student's Date of Birth with their declared Age to enforce data consistency.

### 4. Operations and Logging
*   **Cancellation Tokens:** Propagates `CancellationToken` from controller actions to EF Core queries to terminate database operations if a client disconnects.
*   **Global Exception Handling:** Uses a custom Exception Filter (`ExceptionHandleFilter`) and middleware (`ExceptionHandleMiddleware`) to format errors as standard JSON responses.
*   **Structured Logging:** Uses Serilog configured to write logs into rolling daily files (`logs/app.log`).
*   **CORS Policy:** Configured with an AllowAll policy to allow integration with front-end applications.

---

## Technology Stack
*   **Framework:** .NET 10.0 (ASP.NET Core Web API)
*   **Database:** Entity Framework Core 10.0 (SQL Server)
*   **Identity System:** ASP.NET Core Identity EntityFrameworkCore
*   **Object Mapping:** Mapster
*   **Authentication:** Microsoft.AspNetCore.Authentication.JwtBearer
*   **Logging:** Serilog
*   **Documentation:** Swagger UI / OpenAPI

---

## Database Schema
The database runs on SQL Server. Below is the entity relationship diagram:

```mermaid
erDiagram
    ApplicationUser {
        string Id PK
        string UserName
        string Email
        string RefreshToken
        datetime RefreshTokenExpiryTime
    }
    Department {
        int ID PK
        string Name
        string Location
        string PhoneNumber
        string Manager
    }
    Student {
        int ID PK
        int SSN
        string Name
        int Age
        string Address
        string Image
        string Level
        string Email
        datetime DateOfBirth
        int DepartmentID FK
    }
    Department ||--o{ Student : "contains"
```

---

## API Endpoints

### Authentication (`api/Account`)
| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| **POST** | `/api/Account/register/student` | Anonymous | Register a new Student account |
| **POST** | `/api/Account/register/admin` | Anonymous | Register a new Admin account |
| **POST** | `/api/Account/login` | Anonymous | Authenticate and retrieve JWT Access Token and Refresh Token |
| **POST** | `/api/Account/refresh-token` | Anonymous | Renew expired JWT Access Token using a valid Refresh Token |
| **POST** | `/api/Account/logout` | Authorized | Invalidates user's Refresh Token in the database |
| **GET**  | `/api/Account/claims` | Authorized | Inspect claims present inside the user's JWT |
| **GET**  | `/api/Account/admin/only` | Admin Role | Endpoint restricted to Admin users |
| **GET**  | `/api/Account/student/only` | Student Role | Endpoint restricted to Student users |

### Students (`api/Student`)
| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| **GET** | `/api/Student/all` | Anonymous | Retrieve all students |
| **GET** | `/api/Student/{id}` | Anonymous | Get details of a student by ID |
| **POST** | `/api/Student` | Anonymous | Create a student (validates custom attributes) |
| **PUT** | `/api/Student` | Anonymous | Update existing student properties |
| **DELETE** | `/api/Student/{id}` | Anonymous | Delete a student by ID |
| **GET** | `/api/Student/test-cancellation` | Anonymous | Tests query cancellation using `CancellationToken` |

### Departments (`api/Department`)
| Method | Endpoint | Authorization | Description |
| :--- | :--- | :--- | :--- |
| **GET** | `/api/Department/all` | Anonymous | Get all departments with their respective student collection |
| **GET** | `/api/Department/alldepts` | Anonymous | Get all departments without loading student details |
| **GET** | `/api/Department/{id}` | Anonymous | Get a single department by ID |
| **POST** | `/api/Department` | Anonymous | Create a new department (checks name uniqueness) |
| **PUT** | `/api/Department` | Anonymous | Update department information |
| **DELETE** | `/api/Department/{id}` | Anonymous | Delete a department by ID |

---

## Setup and Running

### Prerequisites
*   .NET 10.0 SDK
*   SQL Server / LocalDB

### Setup Steps
1. Clone the project to your local environment.
2. Update the Database Connection String inside `appsettings.json` to point to your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=StudentManagementDB;Persist Security Info=True;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;Trust Server Certificate=True"
   }
   ```
3. Restore package dependencies:
   ```bash
   dotnet restore
   ```
4. Apply EF Core Migrations to create the database schema:
   ```bash
   dotnet ef database update --project StudentManagementAPI
   ```
5. Run the application:
   ```bash
   dotnet run --project StudentManagementAPI
   ```
6. Access Swagger UI docs at:
   [http://localhost:5008/swagger](http://localhost:5008/swagger)
