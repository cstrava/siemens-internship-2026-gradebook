# SOLID Review and Applied Fixes

Project: `Siemens.Internship2026.GradeBook`

This document is included in the repository as required by the assignment. It lists the identified SOLID/design violations, the original location, why each item was a violation, and the fix applied in the final solution.

## 1. Single Responsibility Principle - controller contained business logic

- **Principle violated:** SRP - Single Responsibility Principle.
- **Original location:** `Controllers/ItemController.cs`, method `GetAll`, lines 14-42 in the original project.
- **Why it was a violation:** The controller was responsible for request handling, logging, data retrieval, statistics calculation, and response shaping. A controller should coordinate HTTP input/output, not own business rules.
- **Fix applied:** Moved statistics calculation and grade retrieval orchestration to `Services/GradeService.cs`, lines 16-30. The controller now delegates to `IGradeService` in `Controllers/GradesController.cs`, lines 19-25.

## 2. Single Responsibility Principle - validation mixed with HTTP action logic

- **Principle violated:** SRP - Single Responsibility Principle.
- **Original location:** `Controllers/ItemController.cs`, method `GetById`, lines 45-66 in the original project.
- **Why it was a violation:** The controller mixed input validation, logging, repository access, and HTTP response construction in one action.
- **Fix applied:** Validation for invalid grade ids was moved into `Services/GradeService.cs`, lines 33-40. `Controllers/GradesController.cs`, lines 28-40, only translates service results/exceptions into HTTP responses.

## 3. Dependency Inversion Principle - missing dependency registration

- **Principle violated:** DIP - Dependency Inversion Principle / dependency injection composition.
- **Original location:** `Program.cs`, original lines 1-9. `ItemController` depended on `IItemReader`, but no implementation was registered in the DI container.
- **Why it was a violation:** The application could not resolve the controller dependency at runtime. High-level code depended on an abstraction that had no configured implementation.
- **Fix applied:** Added explicit registrations in `Program.cs`, lines 7-11: `IGradeRepository` is implemented by `HttpGradeRepository`, and `IGradeService` is implemented by `GradeService`.

## 4. Open/Closed Principle - repository hardcoded to in-memory storage

- **Principle violated:** OCP - Open/Closed Principle.
- **Original location:** `Repositories/ItemRepository.cs`, fields `_items` and `_nextId`, lines 8-9 in the original project.
- **Why it was a violation:** Changing the data source from in-memory data to an external endpoint required modifying the existing repository implementation directly.
- **Fix applied:** Replaced the in-memory repository with `Repositories/HttpGradeRepository.cs`, lines 24-42, which retrieves grades from an external endpoint. The application depends on the abstraction `IGradeRepository` from `Interfaces/IGradeRepository.cs`, lines 5-9.

## 5. Interface Segregation Principle - generic reader abstraction was too tied to the wrong domain

- **Principle violated:** ISP - Interface Segregation Principle, plus domain naming/design issue.
- **Original location:** `Interfaces/IItemReader.cs`, original lines 5-9.
- **Why it was a violation:** The abstraction was named around generic `Item` objects while the assignment domain is grades. This made the contract unclear and encouraged unrelated responsibilities to be attached to a vague interface.
- **Fix applied:** Replaced it with focused domain interfaces: `Interfaces/IGradeRepository.cs`, lines 5-9, for data access, and `Interfaces/IGradeService.cs`, lines 5-10, for business operations.

## 6. Single Responsibility Principle - repository performed active filtering

- **Principle violated:** SRP - Single Responsibility Principle.
- **Original location:** `Repositories/ItemRepository.cs`, methods `GetByIdAsync` and `GetAllAsync`, original lines 11-22.
- **Why it was a violation:** The repository did both storage access and business filtering (`IsActive`). Business filtering belongs in the service layer, especially because the assignment explicitly asks for a service-layer filter.
- **Fix applied:** `HttpGradeRepository` retrieves and maps data only. The active + passing-grade filter is implemented in `Services/GradeService.cs`, lines 43-57.

## 7. Domain naming issue - Item/Value naming hid the GradeBook intent

- **Principle/design issue:** Clarity and maintainability; supports SRP/OCP by keeping the domain model explicit.
- **Original location:** `Models/Item.cs`, original lines 3-8; `Controllers/ItemController.cs`; `Repositories/ItemRepository.cs`; `Interfaces/IItemReader.cs`.
- **Why it was a problem:** The assignment is about grades, but the code exposed generic item names. This made the API and code harder to understand and maintain.
- **Fix applied:** Renamed the domain to `Grade`: `Models/Grade.cs`, lines 3-8; `Controllers/GradesController.cs`, lines 6-55; `Repositories/HttpGradeRepository.cs`, lines 8-180.

## 8. Logging concern - direct console logging in controller

- **Principle violated:** SRP and DIP.
- **Original location:** `Controllers/ItemController.cs`, `Console.WriteLine` calls in `GetAll` and `GetById`, original lines 16, 27, 48, 52, and 59.
- **Why it was a violation:** Direct console logging couples the controller to a concrete output mechanism and mixes infrastructure concerns into action logic.
- **Fix applied:** Replaced direct console calls with injected `ILogger<GradesController>` in `Controllers/GradesController.cs`, lines 10-16 and 22-23.

## 9. Framework upgrade

- **Requirement:** Upgrade the project from .NET 8 to .NET 10.
- **Original location:** `Siemens.Internship2026.GradeBook.csproj`, original target framework `net8.0`.
- **Fix applied:** Updated target framework to `net10.0` in `Siemens.Internship2026.GradeBook.csproj`, lines 1-7.

## 10. Service-layer filter required by assignment

- **Requirement:** Retrieve only the first N grades that are both passing (`>= 5`) and active.
- **Implementation location:** `Services/GradeService.cs`, method `GetFirstActivePassingGradesAsync`, lines 43-57.
- **API location:** `Controllers/GradesController.cs`, endpoint `GET /api/grades/active-passing?count=N`, lines 42-54.
- **Fix applied:** Added validation for positive `count`, fetched grades via `IGradeRepository`, filtered by `grade.IsActive && grade.Value >= 5`, and returned `.Take(count)`.

## 11. Repository refactoring required by assignment

- **Requirement:** Replace the in-memory data source with data fetched from the provided external endpoint.
- **Implementation location:** `Repositories/HttpGradeRepository.cs`, lines 24-42.
- **Configuration location:** `appsettings.json`, lines 1-4.
- **Fix applied:** The repository now uses `HttpClient` to retrieve the configured external JSON data source. Because the PDF assignment contains a truncated commit-specific raw URL, the solution uses the stable raw URL for the same Gist id: `https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw`.

## 12. Repository cleanup

- **Issue:** The provided ZIP contained Visual Studio metadata and build artifacts such as `.vs/`, `bin/`, `obj/`, and `*.csproj.user`.
- **Why it was a problem:** These files are local machine/build artifacts and should not be committed to a clean GitHub repository.
- **Fix applied:** Removed those files from the final project and added `.gitignore` entries for them.

## Notes

- The local execution environment used to prepare this package did not include the `dotnet` CLI, so the project files were refactored statically and packaged for execution with a .NET 10 SDK installed locally.
- The endpoint parser in `HttpGradeRepository` is intentionally tolerant of common JSON shapes: a root array, or an object containing `data`, `grades`, or `items`, and common grade field names such as `value`, `grade`, `score`, or `mark`.
