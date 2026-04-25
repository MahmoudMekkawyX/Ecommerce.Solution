# 📖 Project Overview  
**Ecommerce.Soluation** is a full-stack e-commerce application built with **ASP.NET Core Web API** following the **Onion Architecture** pattern.  
This architecture enforces a clear separation of concerns, making the solution highly maintainable, testable, and scalable.  

The project demonstrates how to design an online store with layered responsibilities: domain models, services, persistence, and presentation.  

---

# 🧅 Onion Architecture Layers  

| Layer | Folder(s) | Purpose |
|-------|-----------|---------|
| **Domain Layer (Core of the Onion)** | `ECommerce.Domain`, `ECommerce.Domain.Shared` | Contains business entities (`Product`, `ProductBrand`, `ProductType`, `BaseEntity`) and domain rules. This is the heart of the application, independent of external frameworks. |
| **Application Layer** | `ECommerce.Services`, `ECommerce.Abstruction` | Defines interfaces and implements business logic/services. Coordinates between domain and infrastructure. |
| **Infrastructure Layer** | `Infrastructure/ECommerce.Persistence` | Handles data access with EF Core (`StoreDbContext`, `ProductConfigurations`, `Migrations`). Implements repositories and persistence logic. |
| **Presentation Layer (API)** | `Ecommerce.Web`, `ECommerce.Presentation` | Provides RESTful API endpoints and controllers (`WeatherForecastController`, `Program.cs`). Responsible for exposing services to clients. |
| **Shared Layer** | `ECommerce.Shared` | Cross-cutting concerns such as DTOs, helpers, and utilities. |

---

# ✨ Key Features  

- **Domain Models**: Products, Brands, Types with inheritance from `BaseEntity`.  
- **Persistence**: EF Core with migrations and configurations for product module.  
- **Services Layer**: Encapsulates business logic and domain services.  
- **Presentation Layer (API)**: ASP.NET Core Web API controllers and startup configuration.  
- **Onion Architecture**: Strict dependency rule — outer layers depend on inner layers, never the reverse.  

---

# 🚀 Technologies Used  

- ASP.NET Core Web API  
- Entity Framework Core  
- SQL Server  
- C#  

---

# ⚙️ Setup Instructions  

1. Clone the repository:  
   ```bash
   git clone https://github.com/YourUsername/Ecommerce.Soluation.git
