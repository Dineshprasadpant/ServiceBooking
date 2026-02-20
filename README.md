# ServiceBooking.API

## Overview

ServiceBooking.API is a RESTful Web API built using ASP.NET Core (.NET 10).  
The application provides functionality for user authentication, service management, availability scheduling, booking management, payments, and administrative operations.

This project demonstrates backend development using modern .NET technologies, including secure authentication, role-based authorization, and database integration with Entity Framework Core.

---

## Technology Stack

- .NET 10 (net10.0)
- ASP.NET Core Web API
- Entity Framework Core 10 (SQL Server)
- JWT Bearer Authentication
- BCrypt.Net-Next (Password Hashing)
- Swashbuckle (Swagger )

---

## Features

### Authentication
- User registration
- User login
- JWT token generation
- Role-based authorization (Admin, Provider, User)

### Services & Categories
- Create and retrieve service categories
- Create and retrieve services
- Search services

### Availability
- Providers can define availability slots

### Bookings
- Create booking
- View bookings
- Update booking status

### Payments
- Create payment records

### Administration
- View all bookings
- View registered providers

### Health Check
- API health endpoint

---

## API Documentation

Swagger UI:
https://localhost:7119/swagger

OpenAPI JSON:
https://localhost:7119/swagger/v1/swagger.json

---

## Main Endpoints

### Authentication
- POST /Auth/register
- POST /Auth/login

### Admin
- GET /api/admin/bookings
- GET /api/admin/providers

### Availability
- POST /api/availability

### Bookings
- POST /api/bookings
- GET /api/bookings
- PATCH /api/bookings/{id}/status

### Categories
- GET /api/categories
- GET /api/categories/{categoryName}
- POST /api/categories

### Services
- GET /api/services
- GET /api/services/{id}
- GET /api/services/search
- POST /api/services

### Payments
- POST /api/payments

### Test Endpoints
- GET /api/test/public
- GET /api/test/secure
- GET /api/test/provider

### Health
- GET /api/health

---

## Data Transfer Objects (DTOs)

- RegisterDto  
- LoginDto  
- ServiceDto  
- CategoryDto  
- BookingDto  
- BookingStatusDto  
- AvailabilityDto  
- PaymentDto  
- ProblemDetails  

---

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server

### Clone the Repository

```bash
git clone  https://github.com/Dineshprasadpant/ServiceBooking.git
cd ServiceBooking