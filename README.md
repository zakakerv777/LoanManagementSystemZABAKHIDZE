# Loan Management System

REST API built with ASP.NET Core Web API.

## Technologies

- ASP.NET Core Web API
- Entity Framework Core
- InMemory Database
- Swagger

## Endpoints

POST /api/Customers

POST /api/Loans/CreateApplication

GET /api/Loans/{id}

POST /api/Payments

GET /api/Customers/loans?customerId={id}

## Run Project

1. Clone repository

git clone <repository-url>

2. Open solution in Visual Studio

3. Restore packages

dotnet restore

4. Run project

dotnet run

5. Open Swagger

https://localhost:xxxx/swagger
