# Unit Conversion API

Small ASP.NET Core Web API that converts values between units. The solution contains:
- UnitConversionAPI: the Web API project exposing conversion endpoints and a units catalog.
- UnitConversionApi.Business: business logic and in-memory unit registry.
- UnitConversionApi.Models: shared model types used across projects.
- UnitConversionTest: xUnit tests for controller and business logic.

Prerequisites
- .NET 10 SDK installed (dotnet --version should show a 10.x version)
- (Optional) Visual Studio 2026 or later with .NET 10 workload

Run the API (CLI)
1. Open a terminal and change to the repository root, e.g.:
   cd D:\API\UnitConversionAPI
2. Run the API project:
   dotnet run --project UnitConversionAPI/UnitConversionAPI.csproj
3. The output shows the listening URLs. In Development the Swagger UI is available at:
   https://localhost:5xxx/swagger

Run the API (Visual Studio)
1. Open the UnitConversionAPI project or create a solution that includes all projects.
2. Set `UnitConversionAPI` as the startup project and press F5 (or Ctrl+F5).

Run tests (CLI)
1. From the repository root run:
   dotnet test UnitConversionTest/UnitConversionTest.csproj

Example API usage
- Convert using GET (query):
  curl "https://localhost:5001/api/v1/conversion?value=1&From=km&To=m" -k

- Convert using POST (JSON body):
  curl -X POST "https://localhost:5001/api/v1/conversion" -H "Content-Type: application/json" -d '{ "value": 1, "From": "km", "To": "m" }' -k

Notes
- HTTPS: the project redirects to HTTPS. In development either trust the dev cert (dotnet dev-certs https --trust) or use curl -k to skip TLS verification.
- If you prefer opening the whole solution in Visual Studio, let me know and I can add a .sln that includes all projects.

Design decisions and trade-offs
- Two endpoints (GET with query and POST with body) are provided for convenience: GET is simple/bookmarkable while POST supports larger or private payloads and future extension.
- Business logic is separated into UnitConversionService and an IUnitRegistry. The current implementation uses HardcodedUnitRegistry (in-memory) for simplicity and deterministic tests.
- Temperature conversions are handled with affine transforms (factor + offset). Results are rounded to 15 significant digits to reduce floating-point noise.
- Error handling: the service throws explicit exceptions for unknown units and incompatible categories; the API maps those to appropriate error responses.
- Trade-offs: hard-coded registry is simple but not extensible at runtime. There is no persistence, localization, authentication, or rate-limiting in this sample. These can be added when needed.

If you want further improvements (add a .sln, dynamic registry, authentication, or integration tests) I can add them.

Quick start from repository root (recommended)
1. Restore and build the solution (after creating or adding a solution file):
   dotnet restore
   dotnet build
2. Run the API:
   dotnet run --project UnitConversionAPI/UnitConversionAPI.csproj

Create and open a solution (one-time)
1. Create a new solution file that includes all projects (run from the repo root):
   dotnet new sln -n UnitConversionSolution
   dotnet sln UnitConversionSolution.sln add UnitConversionAPI/UnitConversionAPI.csproj
   dotnet sln UnitConversionSolution.sln add UnitConversionApi.Business/UnitConversionApi.Business.csproj
   dotnet sln UnitConversionSolution.sln add UnitConversionApi.Models/UnitConversionApi.Models.csproj
   dotnet sln UnitConversionSolution.sln add UnitConversionTest/UnitConversionTest.csproj
2. Open UnitConversionSolution.sln in Visual Studio.

Pin .NET SDK version (optional)
- If you want to pin a specific SDK version for reproducible builds, add a global.json in the repository root. Example:
  {
	"sdk": {
	  "version": "10.0.100",
	  "rollForward": "latestMajor"
	}
  }
- To check installed SDKs: dotnet --list-sdks

Example JSON request and response
- Request (POST /api/v1/conversion):
  {
	"value": 1.0,
	"From": "km",
	"To": "m"
  }

- Response (200 OK):
  {
	"value": 1.0,
	"from": "km",
	"to": "m",
	"result": 1000.0,
	"category": "Length"
  }

Troubleshooting
- Build errors: run dotnet restore then dotnet build to see full diagnostics.
- Tests failing: run dotnet test UnitConversionTest/UnitConversionTest.csproj and inspect the failure output.
- HTTPS issues: trust the dev certificate with dotnet dev-certs https --trust or use curl -k while developing.
- Missing SDK: install .NET 10 SDK from https://dotnet.microsoft.com when prompted or choose an installed version via global.json.
