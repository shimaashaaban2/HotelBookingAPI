# Hotel Booking API

A simple Hotel Booking Management System built with ASP.NET Core Web API.

## Live Demo

🌐 API Swagger Documentation:
http://hotelbookingapi.runasp.net/swagger/index.html

## Features

- Hotel Management (CRUD Operations)
- Room Management
- Booking Management
- Customer Management
- RESTful API Architecture
- Entity Framework Core Integration
- SQL Server Database Support
- Swagger API Documentation

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core 
- SQL Server
- Swagger / OpenAPI

## Getting Started

### Prerequisites

- .NET 8 SDK 
- SQL Server
- Visual Studio 2022

### Installation

1. Clone the repository:

```bash
git clone https://github.com/shimaashaaban2/HotelBookingAPI.git
```

2. Navigate to the project folder:

```bash
cd HotelBookingAPI
```

3. Update the connection string in `appsettings.json`.

4. Apply database migrations:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open Swagger UI:

```text
https://localhost:<port>/swagger
```

## API Endpoints

| Method | Endpoint | Description |
|----------|----------|----------|
| GET | /api/hotels | Get all hotels |
| GET | /api/hotels/{id} | Get hotel by ID |
| POST | /api/hotels | Create a hotel |
| PUT | /api/hotels/{id} | Update a hotel |
| DELETE | /api/hotels/{id} | Delete a hotel |

## Project Structure

```text
HotelBookingAPI
│
├── Controllers
├── Models
├── Data
├── Services
├── Repositories
├── DTOs
├── Migrations
└── Program.cs
```

## Future Improvements

- JWT Authentication & Authorization
- Role-Based Access Control
- Email Notifications
- Payment Integration
- Unit Testing



Developed by Shimaa Shaaban


