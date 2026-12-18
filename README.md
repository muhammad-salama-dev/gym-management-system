# 🏋️ Gym Management System

A web application for running a gym day to day, built with **ASP.NET Core MVC (.NET 9)** and a **3-layer architecture**.

## Features

- **Members:** profiles with photos and health records
- **Trainers:** profiles and specialties
- **Membership plans:** create, edit, activate and deactivate plans; member subscriptions
- **Sessions:** scheduling with live status (upcoming, ongoing, completed) and capacity
- **Booking & attendance:** book members into sessions, mark attendance, export attendance to **Excel**
- **Dashboard:** member, trainer and session statistics
- **Security:** ASP.NET Identity with role-based access

## Tech Stack

C# · ASP.NET Core MVC (.NET 9) · Entity Framework Core · SQL Server · ASP.NET Identity · AutoMapper · ClosedXML · Bootstrap

## Project Structure

```
GymManagementSystemDAL   Entities, DbContext, repositories, migrations, seed data
GymManagementSystemBLL   Services, view models, mapping, business rules
GymManagementSystemPL    MVC controllers, views, static files
```

## Getting Started

Requires the .NET 9 SDK and SQL Server.

1. Update the connection string in `GymManagementSystemPL/appsettings.json` if needed.
2. Run:

   ```bash
   dotnet run --project GymManagementSystemPL
   ```

---
Built by **Muhammad Salama**, .NET Developer.
