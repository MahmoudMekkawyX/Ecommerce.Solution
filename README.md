# 📖 Project Overview  
**Ecommerce.Solution** is an e-commerce application built with **ASP.NET Core Web API** following the **Onion Architecture** pattern.  
This architecture enforces a clear separation of concerns, making the solution highly maintainable, testable, and scalable.  

The project demonstrates how to design an online store with layered responsibilities: domain models, services, persistence, and presentation.  

---

# 🧅 Onion Architecture Layers  

| Layer | Folder(s) | Purpose |
|-------|-----------|---------|
| **Domain Layer (Core of the Onion)** | `ECommerce.Domain`, `ECommerce.Domain.Shared` | Contains business entities (`Product`, `ProductBrand`, `ProductType`, `BaseEntity`) and domain rules. This is the heart of the application, independent of external frameworks. |
| **Application Layer** | `ECommerce.Services`, `ECommerce.Abstruction` | Defines interfaces and implements business logic/services. Coordinates between domain and infrastructure. |
| **Infrastructure Layer** | `Infrastructure/ECommerce.Persistence` | Handles data access with EF Core (`StoreDbContext`, `ProductConfigurations`, `Migrations`). Implements repositories and persistence logic. |
| **Presentation Layer (API)** | `Ecommerce.Web`, `ECommerce.Presentation` | Provides RESTful API endpoints and controllers. Responsible for exposing services to clients. |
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

- ASP.NET Core Web API (.NET 9)
- Entity Framework Core  
- SQL Server  
- C#  

---

# 🚀 How to Run

1. Clone the repository and open `Ecommerce.Soluation.sln` in Visual Studio (the file name is spelled that way in the repo)
2. Update the connection string in `Ecommerce.Web/appsettings.json` to point at your SQL Server instance
3. Apply migrations (`Update-Database` in Package Manager Console, or `dotnet ef database update`)
4. Set `Ecommerce.Web` as the startup project and run

---

## 👨‍💻 Author  
Developed by **Mahmoud Essam Mekkawy**  
