# SimpleMicroservice

A simple ASP.NET Core Web API microservice with CRUD (Create, Read, Update, Delete) operations and contract tests using NUnit.

## Features
- RESTful API for managing items (in-memory storage)
- CRUD endpoints: Create, Read, Update, Delete
- Contract tests with NUnit

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Build and Run the API
```powershell
cd SimpleMicroservice
# Restore dependencies
 dotnet restore
# Build the project
 dotnet build
# Run the API
 dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000` by default.

### Run Contract Tests
```powershell
cd SimpleMicroservice.Tests
 dotnet test
```

## Project Structure
- `SimpleMicroservice/` - Main API project
- `SimpleMicroservice.Tests/` - NUnit contract tests


## Contract Tests
The contract tests (in `SimpleMicroservice.Tests`) verify that the API behaves as expected from a consumer's perspective. They check:

- Creating an item via `POST /items` returns 201 Created and the item is stored.
- Reading an item via `GET /items/{id}` returns the correct item and 200 OK.
- Updating an item via `PUT /items/{id}` updates the item and returns 204 No Content.
- Reading the updated item returns the new data.
- Deleting an item via `DELETE /items/{id}` removes the item and returns 204 No Content.
- Reading a deleted item returns 404 Not Found.

These tests ensure the API contract (status codes, request/response structure, and behavior) is consistent and reliable for clients.

---

Replace or extend the in-memory storage as needed for your use case.
