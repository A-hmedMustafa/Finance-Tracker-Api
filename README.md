# 💰 Finance Tracker API

A **RESTful API** for personal finance tracking — built with **ASP.NET Core Minimal APIs** and modern .NET practices.

> Developed by **Ahmed Mostafa**

---

## 📌 Overview

Finance Tracker is a backend API that lets users track their income and expenses, organize transactions by category, and generate monthly financial reports — all with per-user data isolation.

---

## ✨ Features

- 🔐 **Authentication** — Register, login, logout with JWT access tokens and refresh token rotation
- 🗂️ **Category Management** — Full CRUD for user-owned spending categories with case-insensitive deduplication
- 💸 **Transaction Tracking** — Log income and expense transactions linked to categories
- 📊 **Monthly Summary** — Total income, total expenses, and net balance for any month
- 📈 **Category Spending Report** — Breakdown of expenses per category for any given month, sorted by highest spend
- 🔒 **Per-User Data Isolation** — Every category and transaction is scoped to the authenticated user

---

## 🏗️ Project Structure

```
FinanceTracker.Api/
├── Domain/          # Entities: Transaction, Category, RefreshToken, ApplicationUser
├── Endpoints/       # Minimal API endpoint definitions (Auth, Categories, Transactions, Reports)
├── Contracts/       # Request and response record types
├── Infrastructure/  # AppDbContext, JWT token service, guards, error helpers
├── Configurations/  # EF Core entity configurations
└── Migrations/      # EF Core database migrations
```

---

## 🛠️ Tech Stack

| Category | Technology |
|---|---|
| **Framework** | ASP.NET Core Minimal APIs (.NET 10) |
| **Database** | SQL Server + Entity Framework Core |
| **Authentication** | ASP.NET Identity + JWT Bearer |
| **Refresh Tokens** | Hashed tokens stored in DB with rotation and revocation |
| **API Docs** | Scalar UI |
| **Containerization** | Docker + Docker Compose |

---

## 🔐 Authentication Flow

The API uses a **JWT + Refresh Token** strategy:

- **Login** → returns a short-lived access token + a long-lived refresh token
- **Refresh** → validates the hashed refresh token, revokes it, and issues a new pair
- **Logout** → revokes the refresh token immediately
- Refresh tokens are **hashed before storage** — raw tokens never persist in the database

---

## 📖 API Endpoints

### Auth — `/api/v1/Auth`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/register` | Create a new account |
| POST | `/login` | Login and receive tokens |
| POST | `/refresh` | Rotate refresh token |
| POST | `/logout` | Revoke refresh token |

### Categories — `/api/v1/categories`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/` | Get all user categories |
| GET | `/{id}` | Get category by ID |
| POST | `/` | Create a new category |
| PUT | `/{id}` | Update a category |
| DELETE | `/{id}` | Delete a category |

### Transactions — `/api/v1/transactions`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/new-transaction` | Log a new transaction |
| GET | `/category-summary` | Expense breakdown by category for a month |

### Reports — `/api/v1/reports`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/monthly-summery` | Total income, expenses, and net for a month |
| GET | `/category-summery` | Per-category expense totals for a month |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Run with Docker Compose

```bash
git clone https://github.com/A-hmedMustafa/Finance-Tracker-Api.git
cd Finance-Tracker-Api
docker-compose up --build
```

### Run locally

```bash
dotnet run
```

### Apply migrations

```bash
dotnet ef database update
```

---

## 📖 API Documentation

When running in development, the interactive API explorer is available at:

- **Scalar UI** → `https://localhost:{port}/scalar`

---

## 👤 Author

**Ahmed Mostafa**
- GitHub: [@A-hmedMustafa](https://github.com/A-hmedMustafa)
- LinkedIn: [Ahmed Mostafa](https://www.linkedin.com/in/ahmed-mostafa-63037b3b9/)
