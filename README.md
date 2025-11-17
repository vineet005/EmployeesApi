# Employees API (ASP.NET Core Web API + Entity Framework Core + SQL Server)

A complete, production-ready .NET Web API built using clean architecture principles:  
**Controller → Service → Repository → Entity**.  
Implements full CRUD operations for managing employees with proper validation,  
global error handling middleware, clean response formats, and full Swagger documentation.

--------------------

This project demonstrates:  
.NET API development  
EF Core (Code-First Migrations)  
SQL Server integration  
Validations using DataAnnotations  
Layered architecture  
Clean error handling  
Professional API documentation  

--------------------

Employee CRUD Operations:
| Method | Endpoint            | Description |
|--------|----------------------|-------------|
| POST   | /employees         | Create employee (validates name, email, salary, unique email) |
| GET    | /employees         | List all employees |
| GET    | /employees/{id}    | Get employee by ID |

--------------------

Built-in Validations:
- Name required  
- Email required & valid  
- Email must be **unique**  
- Salary must be ≥ 0  
- Body cannot be empty  
- Malformed JSON returns 400

- --------------------

HTTP Status Codes Used Properly
- 201 Created  
- 200 OK
- 400 Bad Request  
- 404 Not Found  
- 409 Conflict
- 500 Internal Server Error

- --------------------

Global Error Handling Middleware  
Handles:  
- Duplicate-key SQL errors  
- Invalid JSON body  
- Unhandled exceptions  
- Missing request body  

--------------------

Tech Stack:
- .NET 8 / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / SQL Express / LocalDB
- Swagger & OpenAPI
- C# 12
- Layered Clean Architecture

--------------------

Project Structure:
EmployeesApi/
├── Controllers/
│ └── EmployeesController.cs
├── Services/
│ ├── IEmployeeService.cs
│ └── EmployeeService.cs
├── Repositories/
│ ├── IEmployeeRepository.cs
│ └── EmployeeRepository.cs
├── Models/
│ └── Employee.cs
├── Dtos/
│ ├── CreateEmployeeDto.cs
│ └── EmployeeResponseDto.cs
├── Middleware/
│ └── ErrorHandlingMiddleware.cs
├── Data/
│ └── AppDbContext.cs
├── Migrations/
├── Program.cs
└── appsettings.json

--------------------

Setup Instructions:
Clone the Repository:
git clone https://github.com/<your-username>/EmployeesApi.git
cd EmployeesApi

--------------------

Database Setup:
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EmployeesDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

--------------------

For LocalDB:
Server=(localdb)\\MSSQLLocalDB;

--------------------

Apply EF Core Migrations:
Install EF CLI (only first time):
dotnet tool install --global dotnet-ef

--------------------

Apply migrations:
dotnet ef database update
This will create database: EmployeesDb
and table: Employees

--------------------

Run the API:
dotnet run

--------------------

Swagger UI available at:
http://localhost:<port>/swagger

--------------------

API Documentation:
🔹 POST /employees
Request Body
{
  "name": "Arpit Singh",
  "email": "arpit@example.com",
  "department": "Operations",
  "salary": 50000
}

Success — 201 Created
{
  "id": 1,
  "name": "Arpit Singh",
  "email": "arpit@example.com",
  "department": "Operations",
  "salary": 50000
}

Validation Error — 400 Bad Request
{
  "error": "Validation failed",
  "details": [
    { "field": "Email", "errors": ["Email is not a valid email address"] }
  ]
}

Duplicate Email — 409 Conflict
{
  "error": "Email already in use"
}

--------------------

GET /employees
Success — 200 OK
[
  {
    "id": 1,
    "name": "Arpit Singh",
    "email": "arpit@example.com",
    "department": "Operations",
    "salary": 50000
  }
]

--------------------

GET /employees/{id}
Success — 200 OK
{
  "id": 1,
  "name": "Arpit Singh",
  "email": "arpit@example.com",
  "department": "Operations",
  "salary": 50000
}

Not Found — 404 Not Found
{
  "error": "Employee not found"
}

Global Error Handling:
The API contains a centralized middleware to handle framework-level exceptions.

--------------------

Handles:
SQL unique constraint violations → 409
Malformed JSON → 400
Empty body → 400
Unexpected server errors → 500
Example: malformed JSON:
{
  "error": "Request body is missing or malformed JSON"
}

--------------------

Build Release:
dotnet publish -c Release -o publish

--------------------

Project Highlights:
Clean layered architecture
Strong validation & error handling
Swagger documentation
SQL Server + EF Core
Safe error responses
Perfect for interview submission

--------------------

Author:
Vineet Thakran
