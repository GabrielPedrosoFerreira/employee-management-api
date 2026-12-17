# Employee Management API

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927)

REST API for employee management built with **.NET 10** and **ASP.NET Core**. It implements full CRUD (Create, Read, Update, Delete) operations with a service layer, standardized responses, soft deactivation and interactive documentation via Swagger/OpenAPI.

**Keywords:** C# · .NET 10 · ASP.NET Core · RESTful Application Programming Interface (REST API) · Entity Framework Core (EF Core) · SQL Server · Swagger/OpenAPI · Dependency Injection · Layered Architecture

## Tech stack

| Technology            | Version | Purpose                                 |
| --------------------- | ------- | --------------------------------------- |
| .NET / ASP.NET Core   | 10      | Main framework                          |
| Entity Framework Core | 10      | Object-relational mapper (ORM)          |
| SQL Server            | -       | Relational database                     |
| Swagger / OpenAPI     | -       | Interactive API documentation           |

## Architecture

The project uses a simple layered architecture with clear separation of responsibilities:

```text
.
├── Controllers/
│   └── EmployeesController.cs     # Presentation layer: exposes the HTTP endpoints
├── Services/
│   ├── IEmployeeService.cs        # Service contract
│   └── EmployeeService.cs         # Business logic implementation
├── Models/
│   ├── Employee.cs                # Main entity / DTO
│   └── ServiceResponse.cs         # Generic API response wrapper
├── Enums/
│   ├── Department.cs              # Departments
│   └── WorkShift.cs               # Work shifts
├── DataContext/
│   └── ApplicationDbContext.cs    # Entity Framework Core context
├── Migrations/                    # EF Core migrations
└── Program.cs                     # Application setup and startup
```

## Data model

### Employee

| Field      | Type       | Description                                  |
| ---------- | ---------- | -------------------------------------------- |
| Id         | int        | Unique identifier (primary key)              |
| FirstName  | string     | Employee first name                          |
| LastName   | string     | Employee last name                           |
| Department | Department | Department the employee belongs to           |
| Shift      | WorkShift  | Work shift                                   |
| IsActive   | bool       | Active (`true`) / inactive (`false`)         |
| CreatedAt  | DateTime   | Date and time the record was created         |
| UpdatedAt  | DateTime   | Date and time of the last update             |

### ServiceResponse\<T\>

Every API response is wrapped in this generic envelope:

```json
{
  "data": { },
  "message": "string",
  "success": true
}
```

| Field   | Type   | Description                                 |
| ------- | ------ | ------------------------------------------- |
| Data    | T?     | Data returned by the operation              |
| Message | string | Descriptive message (errors, warnings, etc.) |
| Success | bool   | Whether the operation succeeded             |

## Enums

### Department

| Value | Name            | Description                               |
| ----- | --------------- | ----------------------------------------- |
| 1     | HumanResources  | People management                         |
| 2     | Finance         | Financial management                      |
| 3     | Purchasing      | Procurement                               |
| 4     | CustomerService | Customer relationships                    |
| 5     | Facilities      | Cleaning and maintenance                  |

### WorkShift

| Value | Name      | Hours          |
| ----- | --------- | -------------- |
| 1     | Morning   | 6 AM to 2 PM   |
| 2     | Afternoon | 2 PM to 10 PM  |
| 3     | Night     | 10 PM to 6 AM  |

## Endpoints

Base URL: `/api/employees`

| Method   | Route              | Description                                       | Returns                            |
| -------- | ------------------ | ------------------------------------------------- | ---------------------------------- |
| `GET`    | `/`                | Lists all registered employees                    | `ServiceResponse<List<Employee>>`  |
| `GET`    | `/{id}`            | Gets an employee by ID                            | `ServiceResponse<Employee>`        |
| `POST`   | `/`                | Registers a new employee                          | `ServiceResponse<List<Employee>>`  |
| `PUT`    | `/`                | Updates an existing employee                      | `ServiceResponse<List<Employee>>`  |
| `PUT`    | `/{id}/deactivate` | Deactivates an employee (sets `IsActive = false`) | `ServiceResponse<List<Employee>>`  |
| `DELETE` | `/{id}`            | Deletes an employee by ID                         | `ServiceResponse<List<Employee>>`  |

### Example request: create an employee

```http
POST /api/employees
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Smith",
  "department": "Finance",
  "shift": "Morning",
  "isActive": true
}
```

### Example response

```json
{
  "data": [
    {
      "id": 1,
      "firstName": "John",
      "lastName": "Smith",
      "department": "Finance",
      "shift": "Morning",
      "isActive": true,
      "createdAt": "2026-03-17T10:00:00",
      "updatedAt": "2026-03-17T10:00:00"
    }
  ],
  "message": "",
  "success": true
}
```

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB works out of the box)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Steps

1. Clone the repository:

   ```bash
   git clone https://github.com/GabrielPedrosoFerreira/employee-management-api.git
   cd employee-management-api
   ```

2. The default connection string in `appsettings.json` points to SQL Server LocalDB with Windows authentication. To use another server, override it locally with User Secrets instead of editing `appsettings.json`:

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>"
   ```

3. Apply the migrations to create the database:

   ```bash
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open the interactive Swagger documentation:

   ```text
   http://localhost:5000/swagger
   ```

   > In the development environment, the root route `/` redirects to Swagger.

## Dependency injection

The service is registered with a **scoped** lifetime in `Program.cs`, so a new instance is created per HTTP request:

```csharp
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```
