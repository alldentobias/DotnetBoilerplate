# Dotnet Boilerplate Template

A good starting point for all dotnet applications. Includes several state-of-the-art patterns such as

1. Clean Architecture
2. CQRS

Details

- Dapper for data access (SQL Server)
- MediatR for CQRS (GetUsersQuery, CreateUserCommand)
- FluentValidation wired via a MediatR pipeline behavior

## Quick start

1. Update `appsettings.json` connection string to point at your SQL Server.
2. From repo root, create the solution and add projects (optional):

   ```bash
   dotnet new sln -n MyApp
   dotnet sln add src/MyApp.Api/MyApp.Api.csproj
   dotnet sln add src/MyApp.Application/MyApp.Application.csproj
   dotnet sln add src/MyApp.Domain/MyApp.Domain.csproj
   dotnet sln add src/MyApp.Infrastructure/MyApp.Infrastructure.csproj
   dotnet sln add tests/MyApp.Tests/MyApp.Tests.csproj
   ```

3. Restore and run:

   ```bash
   dotnet restore
   dotnet run --project src/MyApp.Api
   ```

4. Apply the SQL script in `sql/init.sql` to create the `Users` table and seed data.
