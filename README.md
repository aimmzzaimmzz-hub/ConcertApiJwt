# ConcertApiJwt

`ConcertApiJwt` is a **RESTful API** for managing concerts, venues, and bookings. It provides a **secure and scalable backend**, utilizing **JSON Web Tokens (JWT)** for authentication to ensure that data access is restricted to authorized users.

This project is built with **ASP.NET Core 8**, following clean architecture principles for a **maintainable and testable application**.

---

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Configuration](#configuration)
- [Authentication](#authentication)
- [API Endpoints](#api-endpoints)
  - [User Registration](#user-registration)
  - [Band Management](#band-management)
  - [Concert Management](#concert-management)
  - [Location Management](#location-management)
- [Usage Examples](#usage-examples)

---

## Features

- **JWT Authentication**: Secure endpoints using JSON Web Tokens.
- **Role-Based Access Control**: Different access levels (e.g., Admin).
- **User Registration**: Sign up and login endpoints for users.
- **Band Management**: CRUD operations for bands.
- **Concert Management**: CRUD operations for concerts.
- **Location Management**: CRUD operations for concert venues.
- **Booking System**: Planned functionality for users to book tickets.

---

## Technology Stack

- **Framework**: ASP.NET Core 8
- **Architecture**: Clean Architecture, CQRS with MediatR
- **Data Access**: Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **Testing**: xUnit, SpecFlow

---

## Getting Started

Follow these instructions to set up the project locally.

### Prerequisites

- .NET 8 SDK
- IDE (Visual Studio 2022 or VS Code)
- SQL Server (or another compatible database)

### Installation

1. **Clone the repository**

```bash
git clone https://github.com/aimmzzaimmzz-hub/ConcertApiJwt.git
cd ConcertApiJwt
```

2. **Restore dependencies**

```bash
dotnet restore
```

3. **Apply database migrations**

Update the connection string in `appsettings.Development.json` and run:

```bash
dotnet ef database update
```

### Configuration

The main configuration is in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ConcertApi;Trusted_Connection=True;"
  },
  "JwtSettings": {
    "Secret": "YOUR_SUPER_SECRET_JWT_KEY",
    "Issuer": "ConcertApi",
    "Audience": "ConcertApiUsers"
  }
}
```

- **ConnectionStrings.DefaultConnection** → Your database connection
- **JwtSettings.Secret** → Long secret key for JWT
- **Issuer / Audience** → JWT validation parameters

---

## Authentication

- This API uses **JWT Bearer tokens**.
- Include the token in the `Authorization` header for **protected endpoints**:

```
Authorization: Bearer <your_jwt_token>
```

- Some endpoints, like **Location Management**, require an **Admin** role.

---

## API Endpoints

### User Registration

| Method | Endpoint         | Description          | Access |
|--------|----------------|--------------------|--------|
| POST   | `/api/Auth/register` | Register a new user | Public |
| POST   | `/api/Auth/login`    | Login and get JWT   | Public |

**Example Request Body (Register)**

```json
{
  "name": "Test User",
  "email": "testuser@test.com",
  "password": "Test123!",
  "role": "User"
}
```

---

### Band Management

| Method | Endpoint         | Description          | Access |
|--------|----------------|--------------------|--------|
| POST   | `/api/Bands`    | Create a new band   | Admin  |
| GET    | `/api/Bands`    | Get all bands       | Admin/User |
| PUT    | `/api/Bands/{id}` | Update a band      | Admin  |
| DELETE | `/api/Bands/{id}` | Delete a band      | Admin  |

**Example Request Body (Create Band)**

```json
{
  "name": "Linkin Park",
  "genre": "Rock"
}
```

---

### Concert Management

| Method | Endpoint         | Description          | Access |
|--------|----------------|--------------------|--------|
| POST   | `/api/Concerts` | Create a new concert | Admin |
| GET    | `/api/Concerts` | Get all concerts    | Admin/User |
| PUT    | `/api/Concerts/{id}` | Update concert | Admin |
| DELETE | `/api/Concerts/{id}` | Delete concert | Admin |

**Example Request Body (Create Concert)**

```json
{
  "title": "Rock Fest 2026",
  "date": "2026-05-15T19:00:00",
  "ticketPrice": 50,
  "bandId": 1001,
  "locationId": 5001
}
```

---

### Location Management

| Method | Endpoint               | Description                  | Access |
|--------|------------------------|------------------------------|--------|
| POST   | `/api/Locations`       | Creates a new location        | Admin  |
| PUT    | `/api/Locations/{id}`  | Updates an existing location  | Admin  |
| DELETE| `/api/Locations/{id}`   | Deletes an existing location  | Admin  |

**Example Request Body (Create Location)**

```json
{
  "name": "The Grand Arena",
  "address": "123 Music Lane",
  "city": "Metropolis",
  "capacity": 15000
}
```

---

## Usage Examples

### Example: Create Location (Admin)

```bash
curl -X POST "https://localhost:5001/api/Locations" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer <your_admin_jwt_token>" \
     -d '{
           "name": "The Grand Arena",
           "address": "123 Music Lane",
           "city": "Metropolis",
           "capacity": 15000
         }'
```

### Example: Register User

```bash
curl -X POST "https://localhost:5001/api/Auth/register" \
     -H "Content-Type: application/json" \
     -d '{
           "name": "Test User",
           "email": "testuser@test.com",
           "password": "Test123!",
           "role": "User"
         }'
```

### Example: Create Band (Admin)

```bash
curl -X POST "https://localhost:5001/api/Bands" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer <your_admin_jwt_token>" \
     -d '{
           "name": "Linkin Park",
           "genre": "Rock"
         }'
```

### Example: Create Concert (Admin)

```bash
curl -X POST "https://localhost:5001/api/Concerts" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer <your_admin_jwt_token>" \
     -d '{
           "title": "Rock Fest 2026",
           "date": "2026-05-15T19:00:00",
           "ticketPrice": 50,
           "bandId": 1001,
           "locationId": 5001
         }'
