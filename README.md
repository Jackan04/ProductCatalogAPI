# Product Catalog API

A work-in-progress e-commerce project built with C#, ASP.NET Core, Entity Framework Core, and PostgreSQL.

The goal of this project is to develop a fully functional web shop, starting with the backend API and later building a separate client to interact with it. The project is also an opportunity to deepen my understanding of backend development, API design, database management, and software architecture using .NET.

## Project Overview

The project initially started as a simple product catalog API using an in-memory list for storing sample data. This provided a starting point for practising HTTP requests and responses, routing, and CRUD operations in ASP.NET Core.

I later replaced the in-memory storage with a PostgreSQL database using Entity Framework Core. This involved refactoring the existing codebase to introduce database access through `DbContext`, updating the product service, and implementing migrations to manage the database schema.

The project is currently being expanded with e-commerce functionality, including order management, inventory handling, and authentication. Once the backend functionality is in place, the next step is to build a graphical client that allows users to browse products, manage a shopping cart, and place orders.

## Current Features

- List all products
- Filter products by category
- Retrieve a product by ID
- Create a product
- Update a product
- Delete a product

## Planned Features

- Order management
- Inventory management 
- Authentication and authorization
- Unit and integration testing
- Graphical client

## Error Handling

The API uses a centralized global exception handler to handle unexpected exceptions and provide consistent error responses.

This keeps exception handling separate from individual controllers, avoiding repetitive `try-catch` blocks and allowing controllers to focus on handling HTTP requests and responses.

## Tech Stack

- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- PostgreSQL
- Scalar (API documentation and testing)
- xUnit (testing)

## Getting Started

### Requirements

- .NET 10 SDK
- PostgreSQL

### Setup

1. Clone the repository and navigate to its directory.
2. Create a PostgreSQL database called `productcatalog`.
3. Check the connection string in `ProductCatalogAPI/appsettings.Development.json`.
4. Apply the database migrations:

```bash
dotnet ef database update
```

5. Start the API:

```bash
dotnet run
```

The API will be available at:

```text
http://localhost:5153
```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products?category=Electronics` | Filter products by category |
| GET | `/api/products/{id}` | Get a product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |

Use **[Scalar](https://localhost:5135/scalar)** for API documentation and manually testing the endpoints.