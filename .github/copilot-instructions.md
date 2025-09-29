<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

# Taskify Project Management System

This project uses Clean Architecture with the following layers:
- **Taskify.SharedKernel**: Common interfaces, base classes, and Result pattern implementation
- **Taskify.Domain**: Core business entities and domain models
- **Taskify.Application**: CQRS/MediatR implementation with Feature Slices architecture
- **Taskify.Infrastructure**: Entity Framework Core, repositories, and data access
- **Taskify.Api**: ASP.NET Core Web API
- **Taskify.Web**: Blazor Server application with MudBlazor UI
- **Taskify.AppHost**: .NET Aspire orchestration

## Key Patterns and Technologies
- Clean Architecture principles
- CQRS with MediatR
- Result pattern instead of exceptions
- Entity Framework Core with PostgreSQL
- .NET Identity with MFA
- .NET Aspire for containerization
- MudBlazor for UI components

## Code Guidelines
- Use Result pattern for error handling instead of throwing exceptions
- Follow CQRS pattern for commands and queries
- Implement proper validation using FluentValidation
- Use repository pattern with Unit of Work
- Maintain strict separation of concerns between layers
