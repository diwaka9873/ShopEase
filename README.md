# 🛒 ShopEase — E-Commerce Web API

A full-featured **ASP.NET Core 8** E-Commerce Web API built with Clean Architecture, JWT Authentication, Entity Framework Core, and SQLite.

![.NET 8](https://img.shields.io/badge/.NET-8.0-purple?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF_Core-8.0-blue?logo=dotnet)
![SQLite](https://img.shields.io/badge/Database-SQLite-lightblue?logo=sqlite)
![JWT](https://img.shields.io/badge/Auth-JWT-orange?logo=jsonwebtokens)
![Swagger](https://img.shields.io/badge/Docs-Swagger-green?logo=swagger)

---

## ✨ Features

| Feature | Description |
|---|---|
| 🔐 **Authentication** | Register/Login with JWT Bearer Tokens |
| 👤 **Role-Based Access** | Admin & Customer roles |
| 📦 **Product Catalog** | CRUD with Search, Filter, Sort & Pagination |
| 🏷️ **Categories** | Product categorization with one-to-many relationship |
| 🛒 **Shopping Cart** | Add, update, remove items with stock validation |
| 📋 **Order Management** | Place orders from cart, view history, admin status updates |
| 📄 **Swagger/OpenAPI** | Self-documenting API with JWT support |
| 🌱 **Seed Data** | Pre-loaded 15 products, 5 categories, and 2 users |

---

## 🏗️ Architecture

```
ShopEase/
├── src/
│   ├── ShopEase.API/              → Web API Layer (Controllers, Middleware)
│   ├── ShopEase.Core/             → Domain Layer (Entities, DTOs, Interfaces)
│   └── ShopEase.Infrastructure/   → Data Layer (EF Core, Repositories, Services)
```

### Design Patterns
- **Clean/Layered Architecture** — Separation of concerns
- **Repository Pattern** — Decoupled data access
- **Dependency Injection** — Loose coupling & testability
- **DTO Pattern** — Secure API communication
- **AutoMapper** — Entity ↔ DTO mapping
- **Middleware** — Global exception handling

---

## 🔧 Tech Stack

- **ASP.NET Core 8** — Web API Framework
- **Entity Framework Core 8** — ORM (Code-First)
- **SQLite** — Lightweight database (zero config)
- **ASP.NET Core Identity** — User management
- **JWT Bearer Tokens** — Stateless authentication
- **AutoMapper** — Object mapping
- **Swagger/OpenAPI** — API documentation

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the Project

```bash
# Clone the repository
git clone https://github.com/YOUR_USERNAME/ShopEase.git
cd ShopEase

# Build the solution
dotnet build

# Run the API
cd src/ShopEase.API
dotnet run
```

Open your browser and navigate to: **http://localhost:5200**

> The database is automatically created and seeded with sample data on first run.

---

## 🔑 Test Credentials

| Role | Email | Password |
|---|---|---|
| **Admin** | admin@shopease.com | Admin@123 |
| **Customer** | customer@shopease.com | Customer@123 |

---

## 📡 API Endpoints

### 🔐 Authentication
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register new user |
| POST | `/api/Auth/login` | Login & get JWT |

### 📦 Products
| Method | Endpoint | Auth |
|---|---|---|
| GET | `/api/Products` | Public |
| GET | `/api/Products/{id}` | Public |
| POST | `/api/Products` | Admin |
| PUT | `/api/Products/{id}` | Admin |
| DELETE | `/api/Products/{id}` | Admin |

### 🏷️ Categories
| Method | Endpoint | Auth |
|---|---|---|
| GET | `/api/Categories` | Public |
| GET | `/api/Categories/{id}` | Public |
| POST | `/api/Categories` | Admin |
| PUT | `/api/Categories/{id}` | Admin |
| DELETE | `/api/Categories/{id}` | Admin |

### 🛒 Cart
| Method | Endpoint | Auth |
|---|---|---|
| GET | `/api/Cart` | User |
| POST | `/api/Cart` | User |
| PUT | `/api/Cart/{id}` | User |
| DELETE | `/api/Cart/{id}` | User |
| DELETE | `/api/Cart/clear` | User |

### 📋 Orders
| Method | Endpoint | Auth |
|---|---|---|
| GET | `/api/Orders` | User |
| GET | `/api/Orders/all` | Admin |
| GET | `/api/Orders/{id}` | User |
| POST | `/api/Orders` | User |
| PUT | `/api/Orders/{id}/status` | Admin |

---

## 📊 Database Schema

```
Category (1) ──── (N) Product
AppUser  (1) ──── (N) CartItem ──── (1) Product
AppUser  (1) ──── (N) Order   ──── (N) OrderItem ──── (1) Product
```

---

## 📝 License

This project is open source and available under the [MIT License](LICENSE).
