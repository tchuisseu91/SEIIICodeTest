# SEIIICodeTestSolution - API Architecture Overview

This README describes the high-level architecture of the `SEIIICodeTest.API` project and how the layers are organized.

## Overview
- Target: .NET 8
- Purpose: Small REST API backed by an in-memory data store. No external DB.
- Tests: xUnit with supporting libraries (`NSubstitute`, `AutoFixture`, `FluentValidation.TestHelper`).

## Architecture Summary

This project follows a simple layered architecture to keep responsibilities separated and the code testable.

- **Domain**
  - Contains plain CLR models: `User`, `Project`, `Site`, `CbsaRanking` located under `SEIIICodeTest.API.Domain.Models`.

- **Application**
  - **Services**: business-facing interfaces and implementations (`IUserService`/`UserService`, `ICbsaRankingService`/`CbsaRankingService`).
  - **Validators**: `FluentValidation` validators (`UserValidator`, `ProjectValidator`, `SiteValidator`, `CbsaRankingValidator`) used to validate request models.

- **Infrastructure**
  - **In-memory context**: `AppContextInMemory` (thread-safe using `ConcurrentDictionary`) with helpers like `TryGetUser`, `AddOrUpdateUser`, `AddOrUpdateCbsaRanking`.
  - **Repositories**: `UserRepository`, `CbsaRankingRepository` operate on the in-memory context and expose `Task`/`Task<T>` APIs.
  - **Middleware**: `ExceptionHandlingMiddleware` for centralized error handling that returns `ProblemDetails`.
  - **Seeding & Extensions**: `FileDataSeeder`, DI extension methods to wire up context and seed sample JSON data.

- **API**
  - **Controllers**: `UsersController`, `CbsaRankingsController` expose REST endpoints and use injected services and `IValidator<T>` for validation.

### Key Files
- `Program.cs` – DI registrations and middleware pipeline (registers `AppContextInMemory`, services, repositories, validators, and `ExceptionHandlingMiddleware`).
- `AppContextInMemory.cs` – thread-safe in-memory store and helper methods.
- `UserRepository.cs`, `CbsaRankingRepository.cs` – repository logic operating on the in-memory context.
- `UsersController.cs`, `CbsaRankingsController.cs` – API endpoints including aggregate endpoints for CBSA rankings.

## Project Layers
- **Domain**
  - Models are plain CLR objects in `SEIIICodeTest.API.Domain.Models` (e.g. `User`, `Project`, `Site`, `CbsaRanking`).
- **Application**
  - Services: business-facing service interfaces and implementations (`IUserService`, `UserService`, `ICbsaRankingService`, `CbsaRankingService`).
  - Validators: request/model validation implemented with `FluentValidation` (`UserValidator`, `ProjectValidator`, `SiteValidator`, `CbsaRankingValidator`).
- **Infrastructure**
  - In-memory context: `AppContextInMemory` provides thread-safe storage using `ConcurrentDictionary` and helper methods (`TryGetUser`, `AddOrUpdateUser`, etc.).
  - Repositories: repository implementations operate on `AppContextInMemory` (e.g. `UserRepository`, `CbsaRankingRepository`) and expose async `Task`-based APIs.
  - Middleware: global `ExceptionHandlingMiddleware` catches unhandled exceptions, logs them, and returns a `ProblemDetails` response.
- **API**
  - Controllers under `SEIIICodeTest.API.Controllers` expose REST endpoints (e.g. `UsersController`, `CbsaRankingsController`).
  - Controllers forward work to services and use `FluentValidation` via injected `IValidator<T>`.

## Concurrency & Cancellation
- The in-memory store is made thread-safe via `ConcurrentDictionary`. Repository methods replace user entries (immutable-style) to avoid in-place collection races.
- Public async APIs use `Task`/`Task<T>` and can be extended to accept `CancellationToken` to propagate HTTP request cancellation.
- Enumerations expose snapshots (read-only collections) to avoid concurrent modification issues.

## Validation
- Validators are composed with `FluentValidation`. Collections on `User` are validated using `RuleForEach(...).SetValidator(...)` to reuse `ProjectValidator` and `SiteValidator`.

## Error Handling & Logging
- `ExceptionHandlingMiddleware` logs exceptions and returns `application/problem+json` responses with a `traceId`.
- Controllers use injected `ILogger<T>` for request-level logging.

## Testing
- **Unit tests** live in the tests project and cover:
  - Services (xUnit + `NSubstitute` / `AutoFixture`)
  - Repositories (in-memory behavior)
  - Validators (using `FluentValidation.TestHelper`)
  - Middleware behavior
- **Integration tests**: `WebApplicationFactory<Program>` based tests exercising controllers and the real DI container with the in-memory store.
- Run tests:
  - `dotnet test`

## Getting Started
1. Restore and build:
   - `dotnet restore`
   - `dotnet build`
2. Run the API:
   - `dotnet run --project SEIIICodeTest.API`
3. Example endpoints:
   - `GET /api/users/{id}`
   - `POST /api/users` (create)
   - `POST /api/users/{id}/projects` (add project)
   - `DELETE /api/users/{id}/sites/{siteId}` (remove site)
   - `GET/POST/PUT/DELETE /api/cbsarankings` (cbsa ranking CRUD + aggregate endpoints)

## Notes
- Register DI in `Program.cs`:
  - `services.AddScoped<IUserRepository, UserRepository>();`
  - `services.AddScoped<IUserService, UserService>();` etc.
