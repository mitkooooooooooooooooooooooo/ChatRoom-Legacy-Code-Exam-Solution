# ChatRoom Legacy Code Exam

**Student:** Dimitar Vladimirov  
**Class:** 12 V

Solution of the Working with Legacy Code exam: the ChatRoom ASP.NET Core
application upgraded to .NET 10 LTS, with a service layer, automated tests and
room membership management.

## Requirements

- .NET 10 SDK (10.0.100 or newer)
- SQL Server Express LocalDB (installed with Visual Studio) or any local SQL Server instance

## Local database setup

The connection string is in `ChatRoom.WebApp/appsettings.json`:

```text
Server=(localdb)\mssqllocaldb;Database=ChatRoom;Trusted_Connection=True;MultipleActiveResultSets=true
```

The database is created and seeded automatically on first start (`EnsureCreated`).
For a different SQL Server instance, change `DefaultConnection`, for example
`Server=localhost;Database=ChatRoom;User Id=sa;Password=...;TrustServerCertificate=True`.
Keep personal credentials out of the repository (use `appsettings.Local.json` or user secrets).

## Run and test

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The application listens on `https://localhost:13369` and `http://localhost:13370`.
Tests use the EF Core InMemory provider and do not need SQL Server.

## Changes

### Framework upgrade

- All five projects target `net10.0` instead of `net6.0`.
- Entity Framework Core, SQL Server, InMemory, Tools, Identity and Diagnostics packages aligned to `10.0.0`.
- Removed the obsolete `Microsoft.AspNetCore.Identity` 2.2.0 package (the types come from the Identity 10 packages).
- Removed the unused `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` and `Microsoft.VisualStudio.Web.CodeGeneration.Design` packages.
- Test packages updated: Microsoft.NET.Test.Sdk 17.14.1, NUnit 3.14.0, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 3.10.0, Moq 4.20.72, coverlet.collector 6.0.4.

### Refactoring

- Database access and business logic moved from the controllers into `HomeService`, `ChatService`,
  `MessageService` and `UserService` behind their interfaces, registered with dependency injection.
- Controllers only handle requests, validation, authorization checks and HTTP responses.
- View models used by the services moved to `ChatRoom.Services/Models`.
- All database operations are asynchronous and awaited through services and controller actions.

### Room membership management

- Only the room owner can add or remove members; checked in the controller and in `UserService`.
- Add User lists users who are not members; adding a member twice is rejected.
- Remove User lists the room members except the owner; the owner cannot be removed.
- Invalid rooms or users return Not Found / Bad Request without changing data.
- After a change the user is redirected to the room details with the updated member list.

### Tests

NUnit tests in `ChatRoom.Tests` cover room details, creation, deletion and editing, the user's rooms,
message creation, users available to add or remove, and membership changes including duplicate adds,
invalid rooms/users and non-owner attempts. Each test uses its own InMemory database from `TestDb`.

## Demo accounts

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
