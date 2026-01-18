# 🍷 LiquorAppAPI

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![SQLite](https://img.shields.io/badge/SQLite-3.x-003B57?logo=sqlite)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4?logo=dotnet)
![AutoMapper](https://img.shields.io/badge/AutoMapper-13.0-purple)
![License](https://img.shields.io/badge/License-MIT-green)

A professional **Liquor Store Management System** built with **C#, ASP.NET Core 8, EF Core, SQLite, and AutoMapper**.

---

## 📖 Professional Summary

- **Architected** full-stack application using **Clean Architecture** with 4 distinct layers (Domain, Application, Infrastructure, API)
- **Developed** RESTful API with **17 endpoints** supporting full CRUD operations for inventory, customer, and order management
- **Implemented** Entity Framework Core Code-First approach with SQLite, including migrations and relational database design
- **Applied** Repository pattern with centralized interface, Dependency Injection throughout all layers, and AutoMapper for DTO transformations
- **Built** decoupled MVC frontend consuming API via `HttpClient`, demonstrating proper separation of concerns
- **Documented** API with Swagger/OpenAPI and included comprehensive README with architecture diagrams and test plan

---

## 🏗️ Architecture Overview

The project follows **Clean Architecture** (Onion Architecture) to ensure separation of concerns, maintainability, and testability.

### 📐 Layer Responsibilities

- **Domain**: Core entities, enums, and repository interfaces. Zero external dependencies
- **Application**: Business logic, DTOs, service interfaces, and AutoMapper profiles
- **Infrastructure**: Data persistence (EF Core), SQLite configuration, and repository implementations
- **API**: ASP.NET Core Web API controllers with Swagger documentation
- **Web**: MVC-based user interface consuming the API via HTTP

### 🗺️ Visual Architecture

```mermaid
graph TD
    subgraph "Presentation Layer"
        Web["LiquorApp.Web (MVC)"]
        API["LiquorApp.Api (Controllers)"]
    end

    subgraph "Application Layer"
        App["LiquorApp.Application (Services, DTOs)"]
    end

    subgraph "Domain Layer"
        Dom["LiquorApp.Domain (Entities, Interfaces)"]
    end

    subgraph "Infrastructure Layer"
        Inf["LiquorApp.Infrastructure (EF Core, Repos)"]
    end

    Web -->|HTTP Requests| API
    API --> App
    App --> Dom
    Inf --> Dom
    Inf -.->|Implements| App
```

---

## 🛠️ Tech Stack

- **Framework**: .NET 8.0
- **Database**: SQLite 3.x
- **ORM**: Entity Framework Core 8.0
- **Object Mapping**: AutoMapper 13.0
- **API Documentation**: Swagger/OpenAPI (Swashbuckle)
- **UI**: ASP.NET Core MVC
- **Serialization**: Newtonsoft.Json

---

## 📂 Project Structure

```text
LiquorApp/
├── LiquorApp.Api/                    # REST API Layer
│   ├── Controllers/                  # API Endpoints
│   │   ├── CustomerController.cs
│   │   ├── InventoryController.cs
│   │   └── OrderController.cs
│   └── Program.cs                    # DI Configuration, Swagger
│
├── LiquorApp.Application/            # Business Logic Layer
│   ├── Services/                     # Domain & API Client Services
│   │   ├── CustomerService.cs        # Domain service
│   │   ├── CustomerApiService.cs     # HTTP client service
│   │   └── ...
│   ├── DTOs/                         # Data Transfer Objects
│   ├── Interfaces/                   # Service contracts
│   └── Mappings/
│       └── MappingProfile.cs         # AutoMapper configuration
│
├── LiquorApp.Domain/                 # Core Domain Layer
│   ├── Entities/
│   │   ├── Customer.cs
│   │   ├── Product.cs
│   │   └── Order.cs
│   └── Interfaces/
│       └── ILiquorRepository.cs      # Repository contract
│
├── LiquorApp.Infrastructure/         # Data Access Layer
│   └── Persistence/
│       ├── LiquorDbContext.cs        # EF Core DbContext
│       └── Repositories/
│           └── LiquorRepository.cs   # Implements ILiquorRepository
│
├── LiquorApp.Web/                    # MVC Frontend
│   ├── Controllers/                  # MVC Controllers
│   └── Views/                        # Razor Views
│
└── LiquorApp.sln                     # Solution File
```

---

## 🚀 Request Flow (Sequence Diagram)

Example: Fetching a customer by ID

```mermaid
sequenceDiagram
    participant User as Client
    participant API as CustomerController (API)
    participant Svc as CustomerService
    participant Repo as LiquorRepository
    participant DB as SQLite Database

    User->>API: GET /api/Customer/5
    API->>Svc: GetByIdAsync(5)
    Svc->>Repo: GetCustomerByIdAsync(5)
    Repo->>DB: SELECT * FROM Customers WHERE Id = 5
    DB-->>Repo: Customer Entity
    Repo-->>Svc: Customer Entity
    Svc-->>API: Customer Entity
    Note over API: AutoMapper transforms<br/>Customer → CustomerDto
    API-->>User: 200 OK (CustomerDto)
```

**Key Insight**: Mapping happens in the **Controller** layer, ensuring the API never exposes raw entities.

---

## 📊 Entity Relationship Diagram

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : places
    PRODUCT ||--o{ ORDER : includes
    
    CUSTOMER {
        int Id PK
        string Name
        string LastName
        string SecondLastName
        decimal TotalPurchaseHistory
        decimal LastYearPurchaseAmount
        decimal Last6MonthsPurchaseAmount
    }
    
    PRODUCT {
        int Id PK
        decimal Price
        int StockQuantity
        int WarehouseId
        DateTime ArrivalDate
        DateTime ExpirationDate
        LiquorType LiquorType
    }
    
    ORDER {
        int Id PK
        int CustomerId FK
        int ProductId FK
        DateTime OrderDate
        decimal Total
        OrderStatus Status
    }
```

---

## 📡 API Endpoints

### 👥 Customer Management (5 endpoints)

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| `GET` | `/api/Customer` | List all customers | `200 OK` |
| `GET` | `/api/Customer/{id}` | Get customer by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/Customer` | Create new customer | `201 Created` |
| `PUT` | `/api/Customer/{id}` | Update customer | `204 No Content` |
| `DELETE` | `/api/Customer/{id}` | Delete customer | `204 No Content` |

### 🍾 Inventory Management (6 endpoints)

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| `GET` | `/api/Inventory` | List all products | `200 OK` |
| `GET` | `/api/Inventory/{id}` | Get product by ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/Inventory/search?term={term}` | Search products | `200 OK` |
| `POST` | `/api/Inventory` | Add product | `201 Created` |
| `PUT` | `/api/Inventory/{id}` | Update product | `204 No Content` |
| `DELETE` | `/api/Inventory/{id}` | Remove product | `204 No Content` |

**Note**: Product prices are automatically set based on `LiquorType` enum.

### 📦 Order Management (6 endpoints)

| Method | Endpoint | Description | Response |
|--------|----------|-------------|----------|
| `GET` | `/api/Order` | List all orders | `200 OK` |
| `GET` | `/api/Order/{id}` | Get order by ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/Order/search?term={term}` | Search orders | `200 OK` |
| `POST` | `/api/Order` | Create order | `201 Created` |
| `PUT` | `/api/Order/{id}` | Update order status | `204 No Content` |
| `DELETE` | `/api/Order/{id}` | Cancel order | `204 No Content` |

**Business Logic on POST:**
- Automatically sets `OrderDate` to current timestamp
- Sets `Status` to `InProcess`
- Calculates 13% tax
- Applies tiered discounts (3%-6% based on total)

**Total Endpoints: 17** ✅

---

## ⚡ Quick Start

```bash
# Clone the repository
git clone https://github.com/yourusername/LiquorAppAPI.git
cd LiquorAppAPI

# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update --project LiquorApp.Infrastructure --startup-project LiquorApp.Api

# Run the API (Terminal 1)
dotnet run --project LiquorApp.Api

# Run the Web UI (Terminal 2)
dotnet run --project LiquorApp.Web
```

**Access Points:**
- 📡 **API**: `http://localhost:5117`
- 📚 **Swagger**: `http://localhost:5117/swagger`
- 🌐 **Web UI**: `http://localhost:5001`

---

## 🔧 Installation & Setup

### 1️⃣ Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [EF Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 2️⃣ Database Configuration

The project uses **SQLite** for lightweight, file-based persistence. Connection string is in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=LiquorApp.db"
  }
}
```

**Create the database:**
```bash
dotnet ef migrations add InitialCreate --project LiquorApp.Infrastructure --startup-project LiquorApp.Api
dotnet ef database update --project LiquorApp.Infrastructure --startup-project LiquorApp.Api
```

### 3️⃣ Running the Projects

**Option A: Run both projects simultaneously** (recommended)
```bash
# In VS Code or Visual Studio, configure both projects to start
# Or use two terminal windows as shown in Quick Start
```

**Option B: API Only**
```bash
dotnet run --project LiquorApp.Api
# Access Swagger at http://localhost:5117/swagger
```

---

## 💡 Implementation Details

### Repository Pattern

Centralized repository interface for all data operations:

```csharp
public interface ILiquorRepository
{
    // Customers
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task AddCustomerAsync(Customer customer);
    Task UpdateCustomerAsync(Customer customer);
    Task DeleteCustomerAsync(int id);
    
    // Similar methods for Products and Orders...
}
```

### Service Layer Separation

Two distinct service types maintain separation of concerns:

**Domain Services** (Business Logic):
```csharp
public class CustomerService : ICustomerService
{
    private readonly ILiquorRepository _repository;
    
    public async Task<Customer?> GetByIdAsync(int id) 
        => await _repository.GetCustomerByIdAsync(id);
}
```

**API Client Services** (HTTP Communication):
```csharp
public class CustomerApiService : ICustomerApiService
{
    private readonly HttpClient _httpClient;
    
    public async Task<Customer?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/Customer/{id}");
        // Deserialize and return
    }
}
```

### Dependency Injection Configuration

**API Layer** (`LiquorApp.Api/Program.cs`):
```csharp
// Database
builder.Services.AddDbContext<LiquorDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Services
builder.Services.AddScoped<ILiquorRepository, LiquorRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
```

**Web Layer** (`LiquorApp.Web/Program.cs`):
```csharp
// HTTP Clients for API communication
builder.Services.AddHttpClient<ICustomerApiService, CustomerApiService>();
builder.Services.AddHttpClient<IProductApiService, ProductApiService>();
builder.Services.AddHttpClient<IOrderApiService, OrderApiService>();
```

### AutoMapper Configuration

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<Order, OrderDto>().ReverseMap();
    }
}
```

### DTO Mapping in Controllers

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
{
    var entity = await _customerService.GetByIdAsync(id);
    if (entity == null) return NotFound();
    
    // Explicit mapping in Controller ensures API never exposes raw entities
    return Ok(_mapper.Map<CustomerDto>(entity));
}
```

### Business Logic Example

Order discount calculation (applied automatically on POST):

```csharp
public void ApplyDiscount()
{
    decimal discount = 0;
    if (Total >= 400000) discount = 0.06m;      // 6% for orders ≥ 400k
    else if (Total >= 300000) discount = 0.05m; // 5% for orders ≥ 300k
    else if (Total >= 200000) discount = 0.03m; // 3% for orders ≥ 200k
    
    this.Total -= this.Total * discount;
}
```

---

## 🧪 Testing

See [`TestPlan.md`](./TestPlan.md) for comprehensive API testing documentation.

**Quick verification:**
```bash
# Test GET all customers
curl http://localhost:5117/api/Customer

# Test GET customer by ID
curl http://localhost:5117/api/Customer/1

# Test POST new customer
curl -X POST http://localhost:5117/api/Customer \
  -H "Content-Type: application/json" \
  -d '{"name":"John","lastName":"Doe","secondLastName":"Smith"}'
```

All 17 endpoints have been verified. See test plan for detailed results.

---

## 🐙 GitHub Repository Setup

### .gitignore

```text
# Build artifacts
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# Database files
*.db
*.db-shm
*.db-wal

# IDE
.vs/
.vscode/
*.user
*.suo

# Configuration
appsettings.Development.json
```

### Repository Commands

```bash
# Initialize repository
git init

# Add files
git add .
git commit -m "feat: initial clean architecture implementation"

# Create branches
git branch -M main
git checkout -b dev

# Connect to GitHub
git remote add origin https://github.com/yourusername/LiquorAppAPI.git
git push -u origin main
git push -u origin dev

# Create release tag
git tag -a v1.0.0 -m "Release version 1.0.0 - Clean Architecture implementation"
git push origin v1.0.0
```

---

## ⚙️ CI/CD Workflow (GitHub Actions)

Create `.github/workflows/dotnet.yml`:

```yaml
name: .NET Build & Test

on:
  push:
    branches: [ main, dev ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Test
      run: dotnet test --no-build --verbosity normal --configuration Release
```

> **Note**: Test step will be activated once unit tests are implemented (see Roadmap).

---

## 🔮 Roadmap

### High Priority
- [ ] **Add Unit Tests** (xUnit + Moq) - Critical for production readiness
- [ ] **Add Integration Tests** for API endpoints
- [ ] **Implement JWT Authentication** with role-based authorization

### Medium Priority
- [ ] **Refactor to Generic Repository** (`Repository<T>`)
- [ ] **Add Structured Logging** (Serilog with file sink)
- [ ] **Implement CQRS Pattern** for read/write separation

### Future Enhancements
- [ ] **Dockerize Application** (multi-stage Dockerfile)
- [ ] **Add Redis Caching** for frequently accessed data
- [ ] **Implement API Versioning**
- [ ] **Add Global Exception Handling** middleware
- [ ] **Performance Optimization** (query profiling, async improvements)

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Manfred Brenes Rivera**  
Backend Developer | .NET Specialist  
📧 [mabrenes17@gmail.com](mailto:mabrenes17@gmail.com)  
🔗 [LinkedIn](https://linkedin.com/in/manfred-brenes-4bba8724b)  
📍 San José, Costa Rica

*Developed as a portfolio project to demonstrate Clean Architecture, SOLID principles, and modern .NET development practices.*

---

## 🙏 Acknowledgments

- **Clean Architecture** principles by Robert C. Martin
- **EF Core** documentation and community
- **AutoMapper** for simplifying object-to-object mapping
- **Swagger/OpenAPI** for excellent API documentation

---

**⭐ If you found this project helpful, please consider giving it a star!**