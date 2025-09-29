# Taskify - Project & Task Management System

A comprehensive project and task management system built with .NET 9, similar to Jira or Azure DevOps, featuring Clean Architecture and modern development practices.

## Features

- **User Management**: Super Admin → Admins → Members hierarchy
- **Project Management**: Create projects with details and document management
- **Task Management**: Different task types (Sprint, Feature, Bug, Task, Enhancement) with labels
- **Team Management**: Project members with Team Lead assignments
- **Interactive Dashboard**: Key metrics and analytics
- **Authentication**: .NET Identity with MFA support

## Architecture

This solution follows Clean Architecture principles with:

### Projects Structure
- **Taskify.SharedKernel**: Common interfaces, base classes, Result pattern
- **Taskify.Domain**: Core business entities and domain models
- **Taskify.Application**: CQRS/MediatR with Feature Slices
- **Taskify.Infrastructure**: EF Core, PostgreSQL, repositories
- **Taskify.Api**: ASP.NET Core Web API
- **Taskify.Web**: Blazor Server with MudBlazor UI
- **Taskify.AppHost**: .NET Aspire orchestration

### Key Technologies
- **.NET 9**: Latest framework features
- **Entity Framework Core**: Data access with PostgreSQL
- **MediatR**: CQRS implementation
- **FluentValidation**: Input validation
- **MudBlazor**: Rich UI components
- **.NET Aspire**: Container orchestration
- **.NET Identity**: Authentication & authorization
- **Result Pattern**: Error handling without exceptions

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL (or Docker for containerized development)
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd Taskify
   ```

2. **Update connection string**
   Update the connection string in `Taskify.Api/appsettings.json` to point to your PostgreSQL instance.

3. **Run with .NET Aspire**
   ```bash
   dotnet run --project Taskify.AppHost
   ```

4. **Or run individual projects**
   ```bash
   # API
   dotnet run --project Taskify.Api
   
   # Blazor Web
   dotnet run --project Taskify.Web
   ```

### Database Setup

The application will automatically create the database on first run. For migrations:

```bash
dotnet ef migrations add InitialCreate --project Taskify.Infrastructure --startup-project Taskify.Api
dotnet ef database update --project Taskify.Infrastructure --startup-project Taskify.Api
```

## Project Structure

```
Taskify/
├── Taskify.SharedKernel/         # Common components
│   ├── Domain/                   # Base entities and domain events
│   ├── Repositories/             # Repository interfaces
│   └── Results/                  # Result pattern implementation
├── Taskify.Domain/               # Business entities
│   ├── Entities/                 # User, Project, ProjectMember entities
│   └── Models/                   # Task, TaskLabel, TaskComment models
├── Taskify.Application/          # Application logic
│   ├── Common/                   # DTOs and interfaces
│   └── Features/                 # CQRS commands and queries
├── Taskify.Infrastructure/       # Data access
│   ├── Data/                     # DbContext and configurations
│   ├── Identity/                 # Identity implementation
│   └── Repositories/             # Repository implementations
├── Taskify.Api/                  # Web API
├── Taskify.Web/                  # Blazor Server UI
└── Taskify.AppHost/              # Aspire orchestration
```

## Development Guidelines

### Code Style
- Follow Clean Architecture principles
- Use Result pattern for error handling
- Implement CQRS for commands and queries
- Apply proper validation with FluentValidation
- Maintain separation of concerns

### Adding New Features
1. Define entities in Domain layer
2. Create DTOs in Application.Common
3. Implement CQRS handlers in Application.Features
4. Add repository methods if needed
5. Create API controllers
6. Build Blazor components

## Contributing

1. Fork the repository
2. Create a feature branch
3. Follow coding guidelines
4. Add tests for new features
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.
