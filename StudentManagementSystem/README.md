# 🎓 Student Management System

The **Student Management System** is a robust RESTful API developed using **ASP.NET Core Web API** in **.NET 8**, adhering strictly to the principles of **Clean Architecture**.

This application is engineered as a company technical assessment to showcase scalable system architecture, high maintainability, strict separation of concerns, enterprise dependency injection patterns, and industry-standard coding practices.

---

# 📌 Project Architecture

The solution is partitioned into distinct layers following Clean Architecture guidelines to achieve decoupling and domain-centric design.

### StudentManagement.API

The presentation layer and HTTP entry point of the application. It manages web concerns and client communication:

- **Controllers**: Exposes RESTful HTTP endpoints for client applications.
- **Program.cs**: Application bootstrapping, service registration, and middleware pipeline configuration.
- **Dependency Injection**: Configures application dependencies and lifecycle scopes.
- **Middleware**: Handles HTTP request filtering, exception handling, and response processing.
- **Swagger**: Provides interactive OpenAPI documentation and API testing interfaces.
- **API Endpoints**: Defines route templates, action signatures, and HTTP status codes.

### StudentManagement.Application

The core business logic layer. It defines application use cases and business workflows while remaining independent of external UI or data frameworks:

- **Business Logic**: Implements core domain operations and workflow execution.
- **DTOs**: Data Transfer Objects for decoupled data exchange between layers and endpoints.
- **Interfaces**: Abstractions for repositories, infrastructure services, and unit of work patterns.
- **Services**: Business service contracts and domain processing engines.
- **Validation**: Enforces input validation rules and business constraints.
- **Application Layer**: Orchestrates domain objects to fulfill application use cases.

### StudentManagement.Domain

The heart of the application containing enterprise logic, domain models, and business invariants with zero external dependencies:

- **Entities**: Core domain models representing business concepts and states.
- **Domain Models**: Rich domain abstractions and value objects.
- **Enums**: Strongly typed business definitions and status constants.
- **Business Rules**: Centralized domain invariants and validation logic.

### StudentManagement.Infrastructure

The data access and external integration layer. It implements abstractions defined in the Application layer:

- **Entity Framework Core**: Object-Relational Mapping (ORM) setup for data persistence.
- **DbContext**: Data context managing database sessions and entity mappings.
- **Repository Implementations**: Data access logic enforcing persistence abstraction.
- **Database Access**: SQL Server connectivity and schema migration tracking.
- **Dependency Implementations**: Concrete implementation of application infrastructure interfaces.

### StudentManagement.Test

The quality assurance layer providing automated test coverage:

- **Unit Tests**: Isolated testing of business logic, domain rules, and controllers.
- **Test Cases**: Automated scenarios validating edge cases and input variants.
- **Mocking**: Dependency isolation using mocking frameworks for true unit testing.
- **Service Testing**: Verification of application service behaviors and mapping logic.

---

# 🚀 Technologies Used

| Category | Technology | Description |
| :--- | :--- | :--- |
| **Framework** | .NET 8 | Modern, cross-platform runtime and SDK |
| **Web API** | ASP.NET Core Web API | High-performance framework for RESTful services |
| **ORM** | Entity Framework Core 8 | Object-Relational Mapper for database management |
| **Database** | Microsoft SQL Server | Relational Database Management System (RDBMS) |
| **Architecture** | Clean Architecture | Layered architecture enforcing separation of concerns |
| **Design Pattern** | Dependency Injection | Inversion of Control (IoC) for loose coupling |
| **Documentation** | Swagger / OpenAPI | Interactive API documentation and testing UI |
| **Language Query** | LINQ | Strongly typed data querying across collections & database |
| **Object Mapper** | AutoMapper | Convention-based object-to-object mapping |
| **Testing** | xUnit | Modern unit testing framework for .NET |
| **Version Control** | Git | Distributed version control system |
| **API Architecture**| REST API | Architectural style for web service development |

---

# 📋 Prerequisites

Ensure the following tools and runtimes are installed on your machine before running the application:

- **Visual Studio 2022** (v17.8+ with ASP.NET & Web Development workload) or **Visual Studio Code**
- **.NET 8 SDK**
- **SQL Server** (Express, LocalDB, or Enterprise Edition)
- **SQL Server Management Studio (SSMS)** *(Optional, for database inspection)*
- **Git**

---

# 📥 Clone Repository

Clone the project repository to your local directory:

```bash
git clone <repository-url>
cd StudentManagementSystem
```

> **Note:** Replace `<repository-url>` with the actual GitHub repository URL.

---

# ⚙️ Configuration

Configure the database connection string in the presentation layer settings file:

`StudentManagement.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Connection String Parameter Explanation

- `Server=.`: Specifies the SQL Server instance location (`.` or `localhost` denotes the local machine).
- `Database=StudentManagementDB`: Sets the target database name.
- `Trusted_Connection=True`: Enables Windows Authentication for database access.
- `TrustServerCertificate=True`: Bypasses SSL certificate validation for local development environments.

---

# 🗄️ Database Setup

Follow these steps to initialize and update the SQL Server database:

1. Open **Package Manager Console** in Visual Studio OR a system **Terminal** at the solution root.

2. Restore solution packages:

```bash
dotnet restore
```
*Fetches and installs all required NuGet packages for all projects.*

3. Build the solution:

```bash
dotnet build
```
*Compiles source code and validates project reference dependencies.*

4. Apply Entity Framework Core migrations to create the database:

```bash
dotnet ef database update --project src/StudentManagement.Infrastructure --startup-project src/StudentManagement.API
```
*Executes pending database migrations against the configured SQL Server instance.*

If database migrations have not been generated, create an initial migration first:

```bash
dotnet ef migrations add InitialCreate --project src/StudentManagement.Infrastructure --startup-project src/StudentManagement.API
dotnet ef database update --project src/StudentManagement.Infrastructure --startup-project src/StudentManagement.API
```

### Command Explanation

- `dotnet restore`: Resolves and downloads external NuGet packages defined across project files.
- `dotnet build`: Compiles all projects in the solution and checks for syntax and build errors.
- `dotnet ef migrations add`: Generates C# code capturing structural entity changes into a migration step.
- `dotnet ef database update`: Applies compiled migration steps directly to the SQL Server database schema.

---

# ▶️ Running the Application

Start the Web API application from the command line:

```bash
dotnet run --project src/StudentManagement.API
```

Upon successful startup, the terminal will indicate listening URLs (e.g., `http://localhost:5182` or `https://localhost:7182`).

---

# 📄 Swagger Documentation

The solution incorporates **Swagger UI** (OpenAPI) for live testing and dynamic interface exploration.

**Swagger Dashboard URL:**  
[http://localhost:5182/swagger/index.html](http://localhost:5182/swagger/index.html)

### Key Capabilities of Swagger UI

- **View Endpoints**: Inspect all available RESTful routes and HTTP verbs.
- **Test APIs**: Send live requests directly from the browser window.
- **View Request Models**: Check required payload schemas, data types, and validations.
- **View Response Models**: Review expected response bodies and HTTP status codes.
- **Execute API Calls**: Run operations against the database in real-time.

---

# 📂 Folder Structure

```text
StudentManagementSystem
│
├── src
│   ├── StudentManagement.API
│   │   ├── Controllers
│   │   ├── Middleware
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── StudentManagement.Application
│   │   ├── DTOs
│   │   ├── Interfaces
│   │   ├── Services
│   │   └── Validations
│   │
│   ├── StudentManagement.Domain
│   │   ├── Entities
│   │   ├── Enums
│   │   └── Exceptions
│   │
│   └── StudentManagement.Infrastructure
│       ├── Data
│       ├── Migrations
│       └── Repositories
│
├── StudentManagement.Test
│   ├── Controllers
│   └── Services
│
├── StudentManagementSystem.slnx
└── README.md
```

### Folder Breakdown

- **src/StudentManagement.API**: Presentation project containing HTTP routes, controller logic, configuration settings, and middleware setup.
- **src/StudentManagement.Application**: Business application layer hosting contracts, DTO mappings, validation logic, and use-case handlers.
- **src/StudentManagement.Domain**: Core enterprise domain layer with zero external dependencies, defining domain entities, enums, and rules.
- **src/StudentManagement.Infrastructure**: Technical infrastructure layer handling database persistence, EF Core DbContext, and repository implementations.
- **StudentManagement.Test**: Unit testing suite containing test classes and mocks for validating application code correctness.
- **README.md**: Central documentation file detailing repository setup, architecture, and operation guidelines.

---

# ✨ Features

✔ **Student CRUD Operations**: Full capability to create, read, update, and delete student records.  
✔ **Layered Architecture**: Strict Clean Architecture implementation promoting high maintainability.  
✔ **Repository Pattern**: Abstraction over database operations to decouple business logic from EF Core.  
✔ **Dependency Injection**: Native ASP.NET Core IoC container usage across all solution layers.  
✔ **Entity Framework Core**: Modern ORM implementation for database operations and schema management.  
✔ **SQL Server Integration**: Production-ready database integration using SQL Server.  
✔ **Swagger API Documentation**: Interactive API documentation for seamless testing and integration.  
✔ **Validation**: Input payload verification and domain invariant rule checks.  
✔ **Unit Testing**: Automated unit tests targeting core logic using xUnit and mocking libraries.  
✔ **Clean Code Principles**: Adherence to SOLID principles, readable code structures, and separation of concerns.  

---

# 🧪 Running Unit Tests

To execute the test suite across all test projects:

```bash
dotnet test
```

Running this command compiles all projects, runs all automated xUnit test cases, and outputs test execution results including pass/fail status and execution timings to the terminal.

---

# 📌 API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/api/students` | Retrieve a list of all students |
| **GET** | `/api/students/{id}` | Retrieve details of a specific student by ID |
| **POST** | `/api/students` | Create a new student record |
| **PUT** | `/api/students/{id}` | Update an existing student record |
| **DELETE** | `/api/students/{id}` | Delete a student record by ID |

> **Note:** Actual endpoint routes and query parameters may vary based on controller specifications.

---

# 🔍 Troubleshooting

### SQL Server Connection Failed
- **Cause**: SQL Server service is stopped or the connection string server name is incorrect.
- **Solution**: Ensure SQL Server service (MSSQLSERVER or SQLEXPRESS) is running in Windows Services. Verify `Server` parameter in `appsettings.json`.

### Database Not Created
- **Cause**: EF Core migrations were not executed against the database.
- **Solution**: Run `dotnet ef database update` from the command line to apply pending migrations and generate the database schema.

### Migration Errors
- **Cause**: EF Core CLI tools are missing or migration state is out of sync.
- **Solution**: Install EF Core tools globally using `dotnet tool install --global dotnet-ef` and re-run migration commands.

### Missing .NET SDK
- **Cause**: Required .NET 8 SDK is not installed on the host machine.
- **Solution**: Download and install the official .NET 8 SDK from the [.NET Download Portal](https://dotnet.microsoft.com/download).

### Port Already in Use
- **Cause**: Port `5182` or `7182` is currently occupied by another process.
- **Solution**: Change the application port settings in `StudentManagement.API/Properties/launchSettings.json`.

### Package Restore Failed
- **Cause**: Network connectivity issue or missing NuGet package source configuration.
- **Solution**: Verify internet access and execute `dotnet restore --force` to clear caches and re-fetch dependencies.

---

# 🚀 Future Improvements

- **JWT Authentication**: Secure API routes using JSON Web Tokens.
- **Role-Based Authorization**: Implement RBAC for Admin, Teacher, and Student access levels.
- **Docker Support**: Containerize application using Docker and Docker Compose.
- **Serilog Logging**: Structured file and console logging integration.
- **Caching**: Implement distributed caching using Redis for high-frequency queries.
- **Pagination**: Efficient data querying for large student result sets.
- **Filtering**: Dynamic attribute filtering on list endpoints.
- **Sorting**: Multi-column dynamic result sorting.
- **Global Exception Handling**: Centralized exception handling middleware producing standardized ProblemDetails responses.
- **CI/CD Pipeline**: GitHub Actions workflows for automated build, test, and deployment.
- **Azure Deployment**: Hosting deployment on Azure App Service and Azure SQL Database.
- **Health Checks**: ASP.NET Core Health Checks monitoring database and API readiness.

---

# 🤝 Contributing

Contributions, issues, and feature requests are welcome. Follow these steps to contribute:

1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request for code review.

---

# 👨💻 Author

- **Name**: [Your Name]
- **Email**: [your.email@example.com]
- **GitHub**: [https://github.com/your-username](https://github.com/your-username)

---

# 📄 License

This project was developed exclusively as a **company technical assessment** and is intended for technical evaluation purposes.
