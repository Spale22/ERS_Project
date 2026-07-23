# Fabrika Robota (Robot Factory)

A layered .NET 8 console application simulating the operations of a robot manufacturing company — production, assembly, packaging, logistics, sales, and user/role management — built as a project assignment for the *Elementi razvoja softvera* (Software Development Elements) course.

## Overview

The system models an end-to-end robot factory workflow:

- **Component production** – manufacture the components robots are built from.
- **Robot assembly** – assemble finished robots (welding, assembly, or transport purpose; small or large size) from produced components.
- **Packaging & logistics** – pack assembled robots into containers and route them through a warehouse or an automated distribution center.
- **Sales & orders** – browse a sales catalog and place/track customer orders.
- **Authentication & roles** – register/log in users and gate features by role (`Administrator`, `Chief Engineer`, `Operational Technician`).

The app runs entirely in-memory (no external database required) and is driven through an interactive console menu.

## Architecture

The solution follows a clean, layered architecture with clear separation of concerns:

```
ERS_PROJECT/
├── Application/      # Composition root — Program.cs wires everything together
├── Presentation/      # Console UI: menus, views, authentication screens
├── Services/          # Business logic (production, packaging, sales, orders, roles, logging, auth)
├── Domain/            # Core models, enumerations, and repository/service interfaces
├── Database/          # In-memory data store + repository implementations
└── Tests/             # Unit tests (NUnit + Moq)
```

Each layer is a separate project referenced through interfaces defined in `Domain`, so services and repositories can be swapped or mocked independently — which is also what makes the test suite possible.

### Key domain concepts

| Concept | Description |
|---|---|
| `Component` | Raw part used to assemble a robot |
| `Robot` | Final product — has a `RobotPurpose` (Welding, Assembly, Transport) and `RobotSize` (Small, Large) |
| `Container` | Used to package robots for shipping |
| `LogisticCenter` | Warehouse or Automated Distribution Center handling outbound logistics |
| `Order` / `OrderItem` | Customer order and its line items |
| `SalesCatalog` | Catalog of robots available for sale |
| `User` | Application user with a `UsersRole` (Administrator, Chief Engineer, Operational Technician) |

## Tech Stack

- **Language/Runtime:** C#, .NET 8.0
- **Testing:** NUnit, Moq
- **Data:** In-memory database (seeded on startup, no external DB setup needed)

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build & Run

```bash
# Clone the repository
git clone https://github.com/Spale22/ers_T03_tim_06.git
cd ers_T03_tim_06/ERS_PROJECT

# Restore & build
dotnet build

# Run the application
dotnet run --project Application
```

The database is seeded automatically at startup, so you can log in / register and start exploring the menu right away.

### Run Tests

```bash
dotnet test
```

## Project Structure Details

- **`Application`** – entry point (`Program.cs`); builds the in-memory database, wires repositories/services, and starts the main menu loop based on the logged-in user's role.
- **`Presentation`** – all console interaction: authentication screens, role-specific menus, and views for orders, sales catalog, and admin/user management.
- **`Services`** – implements the interfaces defined in `Domain.Services`, covering authentication, production, packaging, order processing, sales, roles, and file-based logging.
- **`Domain`** – framework-agnostic models, enums, and interfaces that both `Services` and `Database` depend on.
- **`Database`** – the `InMemoryDatabase` and its repositories (robots, components, containers, orders, users, sales catalog, logistic centers), plus a `DatabaseSeeder` for initial data.
- **`Tests`** – unit tests for domain and service logic using NUnit and Moq.

## Authors

Developed as a team project (Tim 06) for the *Elementi razvoja softvera* course.
