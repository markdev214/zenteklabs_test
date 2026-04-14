# AssessmentProductAPI

A .NET 8 Web API that provides secure product management endpoints with JWT authentication, Entity Framework Core persistence, and Swagger/OpenAPI documentation.

The API allows authenticated users to:

* Create products
* Retrieve all products
* Filter products by colour

The project also includes:

* JWT authentication
* EF Core migrations
* seed data (admin user + products)
* exception handling middleware
* request logging middleware
* unit tests using nUnit + Moq
* Swagger/OpenAPI documentation

---

# Features

### Authentication

* JWT Bearer Authentication
* Secure endpoints using `[Authorize]`
* Login endpoint generates access token

### Product Management

Authenticated users can:

* Create a product
* Retrieve all products
* Retrieve products filtered by colour

### Database

* SQL Server
* Entity Framework Core
* Code-first migrations
* Seed data for:

```
Admin user
10 initial products
```

### Logging & Error Handling

Custom middleware for:

* global exception handling
* request logging

### API Documentation

Swagger UI provides:

* interactive API testing
* request/response schemas
* authentication via Authorize button

---

# Technology Stack

| Technology            | Purpose            |
| --------------------- | ------------------ |
| .NET 8                | Web API framework  |
| ASP.NET Core          | API infrastructure |
| Entity Framework Core | ORM                |
| SQL Server            | Database           |
| JWT                   | Authentication     |
| Swagger / OpenAPI     | API documentation  |
| nUnit                 | Unit testing       |
| Moq                   | Mocking framework  |
| FluentAssertions      | Assertion library  |

---

# Project Structure

```
AssessmentProductAPI
│
├── Controllers
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   └── HealthController.cs
│
├── Models
│   ├── Product.cs
│   └── AppUser.cs
│
├── ViewModels
│   ├── ProductCreateRequest.cs
│   └── LoginRequest.cs
│
├── Services
│   ├── IProductService.cs
│   ├── ProductService.cs
│   ├── IUserService.cs
│   ├── UserService.cs
│   └── TokenService.cs
│
├── DatabaseContext
│   └── AppDbContext.cs
│
├── Seed
│   ├── ProductSeedConfiguration.cs
│   └── AppUserSeedConfiguration.cs
│
├── Middlewares
│   ├── ExceptionHandlingMiddleware.cs
│   └── RequestLoggingMiddleware.cs
│
└── Program.cs
```

Test project:

```
AssessmentProductAPI.Tests
│
├── Controllers
├── Services
└── Helpers
```

---

# API Endpoints

## Health Check

### GET

```
/api/health
```

Response:

```
200 OK
{
  "status": "Healthy"
}
```

---

# Authentication

### Login

```
POST /api/Auth/login
```

Request

```json
{
  "username": "admin",
  "password": "123456"
}
```

Response

```json
{
  "token": "JWT_TOKEN_HERE"
}
```

Use the token in requests:

```
Authorization: Bearer {token}
```

---

# Products API

All endpoints require authentication.

---

### Create Product

```
POST /api/Products
```

Request

```json
{
  "name": "Laptop",
  "colour": "Black",
  "price": 1500
}
```

Response

```
201 Created
```

---

### Get All Products

```
GET /api/Products
```

Response

```json
[
  {
    "id": "guid",
    "name": "Laptop",
    "colour": "Black",
    "price": 1500
  }
]
```

---

### Get Products by Colour

```
GET /api/Products/by-colour/{colour}
```

Example

```
GET /api/Products/by-colour/red
```

---

# Running the Project

### 1 Install dependencies

```
dotnet restore
```

---

### 2 Update database

Run EF migrations:

```
dotnet ef database update
```

This will create:

```
Products table
AppUsers table
Seed data
```

---

### 3 Run the API

```
dotnet run
```

Swagger UI will be available at:

```
https://localhost:7174/swagger
```

---

# Using Swagger Authentication

1. Call login endpoint

```
POST /api/Auth/login
```

2. Copy returned token

3. Click **Authorize** in Swagger

4. Enter

```
Bearer {your token}
```

All secured endpoints will now work.

---

# Unit Testing

Tests are implemented using:

```
nUnit
Moq
FluentAssertions
EF InMemory
```

Run tests:

```
dotnet test
```

Test coverage includes:

* ProductService
* UserService
* ProductsController
* AuthController

---

# Distributed / Microservices Architecture

In a real production environment, the **Products Service** would be part of a distributed microservices system.

The services communicate using **events through a message broker** (e.g., Kafka, RabbitMQ, Azure Service Bus).

Example architecture:

```
                   ┌─────────────────┐
                   │     API Gateway │
                   └─────────┬───────┘
                             │
                ┌────────────┼────────────┐
                │            │            │
                ▼            ▼            ▼

        ┌──────────────┐ ┌─────────────┐ ┌──────────────┐
        │ Products     │ │ Orders      │ │ Payments     │
        │ Service      │ │ Service     │ │ Service      │
        └──────┬───────┘ └──────┬──────┘ └──────┬───────┘
               │                │               │
               ▼                ▼               ▼

            ┌────────────────────────────────────┐
            │         Message Broker             │
            │   (Kafka / RabbitMQ / ServiceBus)  │
            └────────────────────────────────────┘
               ▲               ▲               ▲
               │               │               │
        ProductCreated    OrderCreated    PaymentProcessed
            Event             Event             Event

               │
               ▼

        ┌──────────────┐
        │ Notification │
        │ Service      │
        └──────────────┘
```

---

# Event-Driven Flow Example

### Product Created

1. Product Service creates a product
2. Publishes event:

```
ProductCreatedEvent
```

Example payload

```
{
  "productId": "guid",
  "name": "Laptop",
  "price": 1500
}
```

3. Other services can subscribe

Examples:

| Service              | Action                 |
| -------------------- | ---------------------- |
| Orders Service       | update product catalog |
| Inventory Service    | track stock            |
| Notification Service | notify systems         |

---

# Possible Future Improvements

* Product update & delete endpoints
* pagination and sorting
* product categories
* caching with Redis
* distributed tracing (OpenTelemetry)
* integration tests
* Docker support
* CI/CD pipeline
* message broker integration
* event publishing for product creation

---

# Conclusion

This project demonstrates a clean and production-ready implementation of a secure .NET 8 Web API with:

* JWT authentication
* EF Core persistence
* Swagger documentation
* logging & exception handling
* unit testing
* architecture designed for microservices expansion.

---
