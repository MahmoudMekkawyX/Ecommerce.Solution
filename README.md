# 📖 Project Overview  
**Ecommerce.Solution** is an e-commerce REST API built with **ASP.NET Core Web API** following the **Onion Architecture** pattern.  
This architecture enforces a clear separation of concerns, making the solution highly maintainable, testable, and scalable.  

The project covers the whole catalog, basket and order flow of an online store: a product catalog with brands and types, a basket a shopper builds before signing in, checkout that turns the basket into an order, and JWT authentication for the endpoints that change data.

---

# 🧅 Onion Architecture Layers  

| Layer | Folder(s) | Purpose |
|-------|-----------|---------|
| **Domain Layer (Core of the Onion)** | `ECommerce.Domain`, `ECommerce.Domain.Shared` | Business entities (`Product`, `ProductBrand`, `ProductType`, `CustomerBasket`, `BasketItem`, `Order`, `OrderItem`, `DeliveryMethod`, `AppUser`) and the `BaseEntity` they inherit from. No framework references. |
| **Application Layer** | `ECommerce.Services`, `ECommerce.Abstruction` | `ECommerce.Abstruction` holds the interfaces (repositories, unit of work, services, token service). `ECommerce.Services` implements the business logic and the entity/DTO mapping. |
| **Infrastructure Layer** | `Infrastructure/ECommerce.Persistence` | EF Core: `StoreDbContext`, entity configurations, migrations, the repository implementations, the unit of work and the seed data. |
| **Presentation Layer (API)** | `Ecommerce.Web`, `ECommerce.Presentation` | `ECommerce.Presentation` holds the controllers and the exception middleware; `Ecommerce.Web` is the host: DI, JWT, CORS, OpenAPI, startup seeding. |
| **Shared Layer** | `ECommerce.Shared` | DTOs, the `Result<T>` type the services return, paging and the shared error shape. |

Dependencies only ever point inwards: `Shared` ← `Domain` ← `Abstruction` ← `Services` ← `Persistence` ← `Presentation` ← `Web`.

---

# ✨ What is implemented

**Catalog**
- Paged product list with search, brand filter, type filter and sorting (`priceAsc`, `priceDesc`, `nameAsc`, `nameDesc`, `newest`).
- Full CRUD for products, brands and types.
- A brand or type that still has products cannot be deleted (409 instead of a cascade that would take products with it).
- Duplicate product, brand and type names are rejected.

**Basket**
- A basket is keyed by an id the client generates, so a shopper can fill one before creating an account.
- `POST /api/basket` creates the basket or replaces its items.

**Orders**
- Checkout takes the basket, re-reads every price from the catalog (a stale basket cannot lock in an old price), stores a snapshot of each product name, picture and price on the order, and empties the basket.
- Orders belong to the signed-in user; the email in the JWT decides whose orders are returned.
- Delivery methods with their own price; the order total is subtotal + delivery.

**Authentication**
- Register and login return a JWT (PBKDF2-SHA256 password hashing, salt per user).
- `[Authorize]` protects every write endpoint and the order endpoints; reads of the catalog stay open.

**Error handling**
- Every failure answers with the same body: `{ statusCode, message, details, errors[] }`.
- Validation failures, not-found, conflicts and unauthorized all map to their status code.
- An unhandled exception is logged and answered with the same shape (no stack trace outside Development).

---

# 🚀 Technologies Used  

- ASP.NET Core Web API (.NET 9)
- Entity Framework Core 9 (SQL Server)
- JWT bearer authentication
- C#

---

# 🚀 How to Run

### Option 1 — SQL Server (the normal way)

1. Clone the repository and open `Ecommerce.Soluation.sln` in Visual Studio (the file name is spelled that way in the repo).
2. Update the connection string in `Ecommerce.Web/appsettings.json` to point at your SQL Server instance.
3. Apply the migrations (`Update-Database` in Package Manager Console, or `dotnet ef database update`).
4. Set `Ecommerce.Web` as the startup project and run.

On startup in Development the API applies any pending migration and seeds the catalog if the tables are empty.

### Option 2 — no database server at all

Set `Database:UseInMemory` to `true` in `appsettings.json` (or set the environment variable `Database__UseInMemory=true`). The API then runs on the EF Core in-memory provider, creates the schema itself and seeds the same data. Handy for a quick look or a demo; nothing is persisted between runs.

```bash
dotnet run --project Ecommerce.Web --no-launch-profile
```

The HTTP profile listens on `http://localhost:5177`. The OpenAPI document is served at `/openapi/v1.json` in Development.

---

# 🔐 Seed data

The first start fills the database with 10 products, 5 brands, 4 types and two delivery methods, plus one account to try the protected endpoints with:

```
email:    demo@ecommerce.local
password: Passw0rd!
```

```bash
curl -X POST http://localhost:5177/api/account/login \
  -H "Content-Type: application/json" \
  -d '{"email":"demo@ecommerce.local","password":"Passw0rd!"}'
```

Send the returned token as `Authorization: Bearer <token>`.

---

# 🧭 Endpoints

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/products` | – | Paged catalog. Query: `pageIndex`, `pageSize`, `search`, `brandId`, `typeId`, `sort` |
| GET | `/api/products/{id}` | – | One product with its brand and type |
| POST | `/api/products` | ✅ | Create a product |
| PUT | `/api/products/{id}` | ✅ | Update a product |
| DELETE | `/api/products/{id}` | ✅ | Delete a product |
| GET | `/api/brands` | – | All brands |
| GET | `/api/brands/{id}` | – | One brand |
| POST | `/api/brands` | ✅ | Create a brand |
| PUT | `/api/brands/{id}` | ✅ | Update a brand |
| DELETE | `/api/brands/{id}` | ✅ | Delete a brand (409 if it still has products) |
| GET | `/api/types` | – | All types |
| GET | `/api/types/{id}` | – | One type |
| POST | `/api/types` | ✅ | Create a type |
| PUT | `/api/types/{id}` | ✅ | Update a type |
| DELETE | `/api/types/{id}` | ✅ | Delete a type (409 if it still has products) |
| GET | `/api/basket?id={id}` | – | Read a basket |
| POST | `/api/basket` | – | Create or replace a basket |
| DELETE | `/api/basket?id={id}` | – | Delete a basket |
| GET | `/api/orders/delivery-methods` | – | Delivery methods and their prices |
| POST | `/api/orders` | ✅ | Check out a basket into an order |
| GET | `/api/orders` | ✅ | The signed-in user's orders |
| GET | `/api/orders/{id}` | ✅ | One order of the signed-in user |
| POST | `/api/account/register` | – | Create an account, returns a token |
| POST | `/api/account/login` | – | Sign in, returns a token |
| GET | `/api/account/me` | ✅ | The signed-in user |

`Ecommerce.Web/Ecommerce.Web.http` has a request for each of these.

---

## 👨‍💻 Author  
Developed by **Mahmoud Essam Mekkawy**  
