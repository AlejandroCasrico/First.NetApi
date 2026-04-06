# 🛒 Ecommerce API (.NET 8)

RESTful API developed with .NET 8 for an eCommerce system. This project implements secure authentication and authorization using JWT and ASP.NET Core Identity, along with best practices for scalable backend development.

## 🚀 Features

- 🔐 JWT Authentication
- 👤 ASP.NET Core Identity (Users & Roles)
- 🛡️ Role-based Authorization
- 📦 Product & Category Management
- 📄 Pagination for efficient data handling
- 🌱 Database Seeding (initial roles, users, and data)
- 🌍 CORS configuration
- 🔢 API Versioning
- 🧱 Clean and scalable architecture

## 🛠️ Tech Stack

- .NET 8
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Bearer Authentication

## 📌 Endpoints Overview

- Auth (Login / Register)
- Users
- Roles
- Products
- Categories

## ⚙️ Getting Started

1. Clone the repository
2. Configure connection string in `appsettings.json`
3. Run migrations:
   ```bash
   dotnet ef database update
