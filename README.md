📖 Project Overview
Ecommerce.Soluation is a full-stack e-commerce application built with ASP.NET Core following the Onion Architecture pattern.
This architecture enforces a clear separation of concerns, making the solution highly maintainable, testable, and scalable.

The project demonstrates how to design an online store with layered responsibilities: domain models, services, persistence, and presentation.



✨ Key Features
Domain Models: Products, Brands, Types with inheritance from BaseEntity.

Persistence: EF Core with migrations and configurations for product module.

Services Layer: Encapsulates business logic and domain services.

Presentation Layer: ASP.NET Core Web API controllers and startup configuration.

Onion Architecture: Strict dependency rule — outer layers depend on inner layers, never the reverse.
