# Library Management System

A .NET 10 (`net10.0`) layered solution for managing library items, operations, and web workflows, built for the Library System milestone (`W1-07`).

## Project Purpose & Architecture

The solution (`LibrarySystem.slnx`) is split into separate layers so business rules, application workflows, infrastructure, and the web interface stay organized:

- **LibrarySystem.Domain**: Core domain entities, business rules, and models.
- **LibrarySystem.Application**: Application logic, use cases, and service interfaces (referenced by `LibrarySystem.Web`).
- **LibrarySystem.Infrastructure**: Data access, storage, and infrastructure implementations.
- **LibrarySystem.Web**: Web application layer referencing `LibrarySystem.Application`.
- **LibrarySystem.Tests**: Unit and integration tests for the solution.
- **practice/OopPractice**: Object-Oriented Programming practice project.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/) (`net10.0`)
- Git

## How to Build, Test, and Run

From the repository root, run:

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project LibrarySystem.Web
