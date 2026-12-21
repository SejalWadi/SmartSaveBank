# 🏦 SmartSave Bank

### A Digital Banking Application Built with Microservices Architecture

SmartSave Bank is a modern digital banking application designed to provide secure and convenient banking services. Customers can manage their bank accounts, perform transactions, create savings goals, and apply for loans through a user-friendly interface.

The application follows a **Microservices Architecture** using ASP.NET Core Web API, Angular, SQL Server, and JWT authentication.

---

## 🚀 Features

### 👤 Customer Features
- User registration and secure login.
- JWT-based authentication.
- Create and manage bank accounts.
- View account balance and account details.
- Deposit and withdraw money.
- Transfer money between accounts.
- View transaction history.
- Create and manage savings goals.
- Automatic savings functionality.
- Apply for loans.
- Calculate monthly EMI.
- Receive banking notifications.

### 🛡️ Admin Features
- Admin authentication.
- View registered customers.
- View customer bank accounts.
- Manage loan applications.
- Approve or reject loan requests.

### 🔐 Security
- JWT Authentication.
- Role-Based Authorization.
- Password hashing.
- Separate service-level authorization.
- Secure service-to-service communication.

---

## 🛠️ Technology Stack

| Component | Technology |
|---|---|
| Frontend | Angular 22 |
| Backend | ASP.NET Core Web API |
| Programming Language | C# |
| Framework | .NET 10 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT |
| API Gateway | YARP Reverse Proxy |
| API Documentation | OpenAPI + Scalar |
| IDE | Visual Studio 2026 |
| Version Control | Git & GitHub |

---

## 🏗️ Microservices Architecture

The project consists of six independent microservices, one shared library, and an API Gateway.

| Project | Port | Responsibility |
|---|---:|---|
| SmartSave.Shared | - | Shared JWT configuration and service tokens |
| Auth.Api | 6081 | Registration, login and authentication |
| Accounts.Api | 6082 | Bank accounts and balances |
| Transactions.Api | 6083 | Deposits, withdrawals and transfers |
| SavingsGoals.Api | 6084 | Savings goals and auto-save |
| Loans.Api | 6085 | Loan applications and approvals |
| Notifications.Api | 6086 | Customer notifications |
| Gateway | 6080 | API routing and authentication |

### Architecture Overview

```text
              Angular Frontend
                 Port 4200
                     |
                     v
              YARP API Gateway
                 Port 6080
                     |
       +-------------+-------------+
       |             |             |
    Auth.Api     Accounts.Api  Transactions.Api
       |             |             |
       +-------------+-------------+
                     |
       +-------------+-------------+
       |             |             |
  SavingsGoals    Loans.Api   Notifications.Api
       |             |             |
       +-------------+-------------+
                     |
              SQL Server
          Six Independent Databases
```

Each microservice manages its own database and communicates with other services through HTTP APIs.

---

## 📂 Project Structure

```text
SmartSaveBank/
│
├── SmartSave.sln
│
├── SmartSave.Shared/
│
├── Auth.Api/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   └── Services/
│
├── Accounts.Api/
│   ├── Controllers/
│   ├── Models/
│   └── Data/
│
├── Transactions.Api/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   └── Clients/
│
├── SavingsGoals.Api/
│
├── Loans.Api/
│
├── Notifications.Api/
│
├── Gateway/
│
└── smartsave-ui/
    └── Angular Frontend
```

---

## ⚙️ Installation and Setup

### Prerequisites

Install the following tools:

- Visual Studio 2026
- .NET 10 SDK
- Node.js (LTS)
- Angular CLI
- Microsoft SQL Server
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/SejalWadi/SmartSaveBank.git
cd SmartSaveBank
```

### 2. Configure the Database

Configure the SQL Server connection string in the `appsettings.json` file of each backend service.

Update the connection string according to your SQL Server instance.

Example for SQL Server LocalDB:

```json
"ConnectionStrings": {
  "Db": "Server=(localdb)\\MSSQLLocalDB;Database=SmartSaveAuthDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Each service should have its own database.

### 3. Configure JWT

Use the same JWT configuration across all backend services and the Gateway.

```json
"Jwt": {
  "Key": "YOUR_DEVELOPMENT_SECRET_KEY",
  "Issuer": "SmartSave.Auth",
  "Audience": "SmartSave"
}
```

Keep production secrets outside source control.

### 4. Run Backend Services

Open separate terminals and execute:

```bash
dotnet run --project Auth.Api
```

```bash
dotnet run --project Accounts.Api
```

```bash
dotnet run --project Transactions.Api
```

```bash
dotnet run --project SavingsGoals.Api
```

```bash
dotnet run --project Loans.Api
```

```bash
dotnet run --project Notifications.Api
```

```bash
dotnet run --project Gateway
```

### 5. Run Angular Frontend

Open another terminal:

```bash
cd smartsave-ui
npm install
npm start
```

Open the application:

```text
http://localhost:4200
```

---

## 📖 API Documentation

Scalar API documentation is available at:

| Service | Documentation URL |
|---|---|
| Auth | http://localhost:6081/scalar/v1 |
| Accounts | http://localhost:6082/scalar/v1 |
| Transactions | http://localhost:6083/scalar/v1 |
| Savings Goals | http://localhost:6084/scalar/v1 |
| Loans | http://localhost:6085/scalar/v1 |
| Notifications | http://localhost:6086/scalar/v1 |

---

## 💡 Key Concepts Implemented

- Microservices Architecture
- RESTful API Development
- JWT Authentication and Authorization
- Role-Based Access Control
- Entity Framework Core
- Database Per Service Pattern
- API Gateway using YARP
- Service-to-Service Communication
- Angular Standalone Components
- Angular Signals
- Route Guards and HTTP Interceptors
- Reactive Forms

---

## 🔮 Future Enhancements

- Payment gateway integration.
- Email and SMS notifications.
- Advanced analytics dashboard.
- Improved transaction security.
- Docker-based deployment.
- Cloud hosting and CI/CD integration.

---

## 👩‍💻 Developer

**Sejal Wadibhasme**

B.Tech – Information Technology

GitHub: [@SejalWadi](https://github.com/SejalWadi)

---

## 📄 License

This project is developed for educational and learning purposes.

---

⭐ If you find this project interesting, consider giving it a star!
