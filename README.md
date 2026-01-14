# ExpenseTracker Finance API

A robust .NET 8 Web API for personal finance management, utilizing Clean Architecture principles. This API allows users to track expenses, incomes, and savings with secure JWT authentication.

## 🚀 Features

*   **Authentication:** specialized User registration and login with JWT (JSON Web Tokens).
*   **Transaction Management:** CRUD operations for Expenses, Incomes, and Savings.
*   **Clean Architecture:** Separation of concerns into API, Application, Domain, and Infrastructure layers.
*   **Database:** Uses SQLite for a lightweight, self-contained database.
*   **Documentation:** Integrated Swagger UI for testing endpoints.
*   **CORS Support:** Configured for frontend integration (e.g., React on localhost:3000).

## 🛠️ Tech Stack

*   **.NET 8**
*   **ASP.NET Core Web API**
*   **Entity Framework Core** (SQLite Provider)
*   **Swagger / OpenAPI**

## 📋 Prerequisites

Before running this project, ensure you have the following installed:

*   [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
*   [EF Core CLI Tool](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (Optional, for managing migrations):
    ```bash
    dotnet tool install --global dotnet-ef
    ```

## 🏃‍♂️ Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd ExpenseTracker
```

### 2. Configure Settings (Optional)

The project uses `appsettings.json` for configuration. The default database is `finance.db` (SQLite).
The JWT settings are typically loaded from configuration. Ensure your `appsettings.json` (or `appsettings.Development.json` for local dev) has the necessary keys:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=finance.db"
},
"JwtSettings": {
  "SecretKey": "YourSuperSecretKeyHere...",
  "Issuer": "FinanceAPI",
  "Audience": "FinanceAPIUser",
  "ExpiryMinutes": 120
}
```

### 3. Restore Dependencies

Navigate to the solution root and restore NuGet packages:

```bash
dotnet restore
```

### 4. Setup Database

Apply the Entity Framework migrations to create the SQLite database file:

```bash
cd FinanceAPI.API
dotnet ef database update --project ../FinanceAPI.Infrastructure --startup-project .
```
*Note: This creates a `finance.db` file in your API directory.*

### 5. Run the Application

```bash
dotnet run
```

The application will start, typically on `http://localhost:5000` or `https://localhost:5001`.

## 📖 internal Documentation

Once the application is running, open your browser and navigate to the Swagger UI to inspect and test the API endpoints:

```
https://localhost:7198/swagger/index.html
```
*(Check the console output for the exact port number if it differs).*

## 🏗️ Project Structure

*   **FinanceAPI.Domain**: Enterprise logic and entities (No external dependencies).
*   **FinanceAPI.Application**: Business logic, interfaces, and DTOs.
*   **FinanceAPI.Infrastructure**: Database implementation, repositories, and external services (Data Access).
*   **FinanceAPI.API**: Controllers and entry point (Presentation Layer).

## 🔒 Authentication

Most endpoints require a valid JWT token.
1.  Register a user via `POST /api/auth/register`.
2.  Login via `POST /api/auth/login` to receive a `token`.
3.  Use the token in the `Authorization` header for subsequent requests:
    `Authorization: Bearer <your-token>`
