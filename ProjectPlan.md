## Plan: Create Ordo .NET Solution

TL;DR - Create a new .NET solution named Ordo containing:
- An ASP.NET Core Razor Pages app for the UI
- A class library project for core logic
- A unit test project (xUnit)
- EF Core used with the InMemory provider initially
- Docker integration updated to support the web app

**Steps**
1. Initialize a new solution `Ordo.sln` at the repository root.
2. Create `src/Ordo.Web` ASP.NET Core Razor Pages app targeting `net10.0`.
3. Create `src/Ordo.Core` class library for domain and business logic (target `net10.0`).
4. Create `tests/Ordo.Tests` xUnit project targeting `net10.0`.
5. Add project references: `Ordo.Web` -> `Ordo.Core`; `Ordo.Tests` -> `Ordo.Core`.
6. Add solution folders `src` and `tests`, and include all projects in `Ordo.sln`.
7. Implement a basic `Todo` domain model and `ITodoRepository` in `Ordo.Core` and provide an EF Core `DbContext` with the InMemory provider for initial persistence.
8. Implement minimal Razor Pages in `Ordo.Web` to list, create, and delete todos using the repository.
9. Add unit tests in `Ordo.Tests` covering core CRUD logic and validation.
10. Update the existing `Dockerfile` (or add a new project-specific Dockerfile) to build and run `Ordo.Web`.

**Relevant files**
- Dockerfile — present at repo root; will be reviewed and updated to build the `Ordo.Web` app or replaced with a project-specific Dockerfile.

**Verification**
1. Confirm `dotnet --list-sdks` includes a SDK compatible with `net10.0`.
2. Run `dotnet build Ordo.sln` and verify successful build.
3. Run `dotnet test` and verify tests pass.
4. Run `dotnet run --project src/Ordo.Web` and verify the Razor UI lists and creates todos.
5. Build and run Docker image: `docker build -t ordo:web .` and run container to verify the app serves pages.

**Decisions / Assumptions (from your answers)**
- Target framework: `net10.0` (user specified "Use .NET 10").
- Razor flavor: Razor Pages.
- Persistence: start with InMemory provider using EF Core (user selected in-memory + EF Core).
- Test framework: xUnit.
- Docker: update/add Dockerfile(s) to support the web app.

**Further Considerations**
1. If you want persistence beyond dev, we can switch EF Core provider to SQLite or a server DB later.
2. Do you want a REST API project in addition to the Razor UI? (useful for integrations)
3. Would you like a basic GitHub Actions workflow added to run `dotnet build` and `dotnet test` on push?

Next step: confirm and I will scaffold the solution and projects (no files changed yet).
