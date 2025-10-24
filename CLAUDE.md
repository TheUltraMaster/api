# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a **Blazor Server** application built with **.NET 9.0** for agricultural management, specifically focused on tomato cultivation monitoring and disease prediction. The application uses **MudBlazor** for UI components and **MySQL** with Entity Framework Core for data persistence.

## Development Commands

### Build and Run
```bash
dotnet build                    # Build the project
dotnet run                      # Run the application (default: https://localhost:5001)
dotnet watch run               # Run with hot reload for development
```

### Database Operations
```bash
dotnet ef database update      # Apply migrations to database
dotnet ef migrations add <name> # Create new migration
dotnet ef database drop        # Drop the database (use with caution)
```

### Environment Setup
- Ensure `.env` file contains the `conexion` variable with MySQL connection string
- Database connection is loaded via `dotenv.net.DotEnv.Load()` in Program.cs

## Architecture Overview

### Database-First Approach
The application uses Entity Framework Core with a database-first approach. The `ProyectoContext` contains all entity configurations and relationships for:

- **User Management**: `Usuario`, `Agronomo` (agronomist users)
- **Cultivation Tracking**: `Cultivo`, `VariedadTomate`, `Etapa` (cultivation stages)
- **Disease Management**: `Enfermedad`, `Prediccion`, `Hoja` (leaf images)
- **Treatment System**: `Tratamiento`, `TratamientosCultivo`, `Reporte`
- **Many-to-Many Relations**: `UsuariosCultivo`, `TratamientosCultivo`

### Key Services
- **BCrypt Service**: Password hashing (`IBCryptService`, `BCryptService`)
- **Minio Service**: Object storage for images (`IMinioSerivice`, `MinioSerivice`)
- **MudBlazor**: UI component library integration

### Project Structure
```
Components/
├── Layout/          # Application layout components
├── Pages/           # Razor pages (Home, Counter, Weather, Error)
├── App.razor        # Root component
└── Routes.razor     # Client-side routing

Data/
└── ProyectoContext.cs  # EF Core database context

Models/              # Entity Framework models (auto-generated from database)
├── Usuario.cs
├── Cultivo.cs
├── Enfermedad.cs
└── [other model files]
```

### Configuration
- **Connection String**: Loaded from `.env` file via `Environment.GetEnvironmentVariable("conexion")`
- **Database**: MySQL with Entity Framework Core
- **Authentication**: Custom BCrypt-based password hashing
- **File Storage**: Minio integration for image storage

## Key Relationships
- Users can be Agronomists who manage multiple Cultivos
- Cultivos have specific tomato varieties and growth stages
- Disease predictions are made on crops with associated leaf images
- Treatments can be applied to crops with progress reports
- Geographic tracking via latitude/longitude coordinates on crops