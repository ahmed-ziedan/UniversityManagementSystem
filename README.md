# University Management System

A role-based university management system built with ASP.NET Core MVC, Entity Framework Core, and ASP.NET Identity.

Three roles share one system, each with a different view:

- **Admin** — manages departments, courses, doctors and students; views system-wide stats; cancels enrollments.
- **Doctor** — takes attendance and enters grades for their own courses.
- **Student** — enrolls in / drops courses and views their own results.

## Screenshots

| Admin Dashboard | Students List |
|---|---|
| ![Admin Dashboard](docs/screenshots/admin-dashboard.png) | ![Students List](docs/screenshots/students-list.png) |

| Take Attendance | Enter Grades |
|---|---|
| ![Take Attendance](docs/screenshots/take-attendance.png) | ![Enter Grades](docs/screenshots/enter-grades.png) |

| Student Results |
|---|
| ![Student Results](docs/screenshots/student-results.png) |

## Tech Stack

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core + SQL Server
- ASP.NET Identity (role-based authentication: Admin / Doctor / Student)

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, a full instance, or a Docker container)

### 1. Set the connection string

Open `appsettings.json` and point `DefaultConnection` at a SQL Server instance you have access to, for example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=UniversityManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 2. Install the EF Core CLI tool (first time only)

```
dotnet tool install --global dotnet-ef
```

### 3. Create the database and seed demo data

```
dotnet ef database update
```

This applies all migrations and seeds the database with demo departments, courses, doctors, students, enrollments, grades and attendance records automatically on first run.

### 4. Run the project

```
dotnet run
```

Open the URL shown in the terminal (e.g. `https://localhost:xxxx`) and log in with one of the demo accounts below.

## Demo Accounts

| Role | Email | Password |
|---|---|---|
| Admin | `admin@university.local` | `Admin@123` |
| Doctor | `doctor@university.local` | `Doctor@123` |
| Student | `student@university.local` | `Student@123` |

All seeded doctor accounts share the password `Doctor@123`, and all seeded student accounts share `Student@123`. See `Data/SeedData.cs` for the full list of seeded emails.

The demo data includes 4 departments, 5 doctors, 10 courses and 30 students, all enrolled in their department's courses with grades and attendance already populated — so every screen has real data to look at right away.

## Notes

- Seeding is idempotent: it only adds records that don't already exist, so it's safe to run on every startup and safe to add more entries to the seed lists later without wiping the database.
- Passwords for admin/doctor/student created through the seed data are for local demo purposes only — don't reuse them in a production deployment.
