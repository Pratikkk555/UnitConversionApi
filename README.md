# Unit Conversion API

A small ASP.NET Core Web API for converting numerical values between units (length, temperature, mass, and more). Units and aliases are hardcoded for this exercise; the service exposes REST endpoints and OpenAPI (Swagger).

## Prerequisites

- .NET 8 SDK
- Optional: Visual Studio 2022 or VS Code

## Run locally

From the repository root:

# Run the API
dotnet run --project UnitConversionApi

When the app starts, it prints the listening URLs (for example `https://localhost:7080` and `http://localhost:5240`). Open the Swagger UI at:

- https://localhost:7080/swagger
- or http://localhost:5240/swagger

If you call HTTPS endpoints from curl with the dev certificate, add `-k` to skip certificate validation.

## Examples (curl)

List units:

curl "https://localhost:7080/units" -k

List units by category (use canonical category names such as `mass`, `length`, `temperature`):

curl "https://localhost:7080/units?category=mass" -k

Convert (GET):

curl "https://localhost:7080/conversions?value=100&from=metre&to=foot" -k

Convert (POST):

curl -X POST "https://localhost:7080/conversions" -H "Content-Type: application/json" -d '{"value":1,"fromUnit":"kilometre","toUnit":"metre"}' -k

Note: Swagger UI uses the browser origin; if you call a different host/port from the UI, you may encounter CORS or mixed-content errors. Use the app's listening URL or run `dotnet run` and use the printed URL.

## Tests

A basic xUnit test project `UnitConversionApi.Tests` is included.

dotnet test

## Project structure

- `UnitConversionApi/` - main Web API project
  - `Controllers/` - API controllers
  - `Services/` - conversion logic and interfaces
  - `Models/` - request/response models
  - `Program.cs` - app startup
  - `appsettings*.json` - configuration
- `UnitConversionApi.Tests/` - xUnit tests

## Design decisions & trade-offs

- Units and aliases are hardcoded for simplicity and fast lookups (O(1) alias resolution via a dictionary).
- Each category has a single base unit; linear units use a multiplier, while temperature uses function pairs for non-linear conversions.
- The service is intentionally simple; to scale to hundreds of units, consider moving definitions into configuration or a database, and implementing caching/versioning strategies for unit sets.
- CORS is enabled permissively in development in `Program.cs`; tighten policy before production.

## Next improvements (suggested)

- Add persistent storage or a configuration file to manage units and aliases.
- Add comprehensive unit tests and property-based tests for numerical accuracy.
- Add CI (GitHub Actions) to run build and tests on push.
- Add stricter validation and enhanced ProblemDetails responses.