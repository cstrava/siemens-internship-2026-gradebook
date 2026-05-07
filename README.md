# Siemens Internship 2026 GradeBook

ASP.NET Core Web API refactored according to the internship assignment.

## What changed

- Upgraded the project target framework from `net8.0` to `net10.0`.
- Renamed the generic Item domain to Grade domain.
- Added a service layer for business logic.
- Added an HTTP repository that loads grades from the external Gist endpoint configured in `appsettings.json`.
- Added an endpoint for the first N active passing grades.
- Added dependency injection registrations and structured logging.
- Removed Visual Studio cache/build artifacts from the repository and added `.gitignore`.
- Added `SOLID_Report.md` and `SOLID_Report.pdf` with the required violation explanations.

## Endpoints

- `GET /api/grades` - returns all grades with statistics.
- `GET /api/grades/{id}` - returns a single grade by id.
- `GET /api/grades/active-passing?count=N` - returns the first N grades where `IsActive == true` and `Value >= 5`.

## Configuration

The external data source is configured in `appsettings.json`:

```json
"GradeSource": {
  "Endpoint": "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw"
}
```

The PDF assignment contained a truncated commit-specific raw URL, so the repository uses the stable raw Gist URL for the same Gist id.

## Running

Install a .NET 10 SDK, then run:

```bash
dotnet restore
dotnet run
```
