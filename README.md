# Ordo

Ordo is a .NET 10 Todo application solution with:
- ASP.NET Core Razor Pages UI (`src/Ordo.Web`)
- Core logic class library (`src/Ordo.Core`)
- xUnit tests (`tests/Ordo.Tests`)

## Prerequisites
- .NET SDK 10.0+
- Docker (optional)

## Build and test
```bash
dotnet build Ordo.slnx
dotnet test Ordo.slnx
```

## Run the web app
```bash
dotnet run --project src/Ordo.Web
```

Then browse to the URL printed in the console.

## Docker
Build and run the container:
```bash
docker build -t ordo-web .
docker run --rm -p 8080:8080 ordo-web
```

Then open `http://localhost:8080`.
