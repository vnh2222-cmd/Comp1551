# Festival Management System

This repository contains a C# menu-driven Console App and a Windows Forms App for managing performers, crew members and vendors at a three-day music festival. Both interfaces use the same Domain, Application and Infrastructure projects and persist records in Microsoft SQL Server.

## Solution structure

| Project | Responsibility |
|---|---|
| `FestivalManagement.Domain` | Encapsulated entities, inheritance, role rules and polymorphic behaviour |
| `FestivalManagement.Application` | Use cases, DTOs, service interfaces and repository abstractions |
| `FestivalManagement.Infrastructure` | Parameterised SQL Server queries, mapping, multi-table transactions and Excel workbook export |
| `FestivalManagement.Console` | Console menu, text view and controller for the required console MVC implementation |
| `FestivalManagement.WinForms` | Windows Forms views, controllers and composition root |
| `FestivalManagement.Tests` | Unit, service and optional SQL Server integration tests |

In the Console App, the Model is the shared Domain, `ConsoleView` reads and displays text, and `ConsoleController` routes menu actions to Application services. WinForms uses its own views and controllers. Application depends on Domain, and Infrastructure implements the repository interfaces that Application declares. Each executable wires these dependencies at startup. All SQL stays in Infrastructure.

## Prerequisites

- Windows 10 or 11
- Visual Studio with the .NET desktop development workload
- .NET 10 SDK
- SQL Server Express instance `.\SQLEXPRESS` (the configured development instance)
- SQL Server Management Studio (SSMS) to run the supplied scripts and inspect the tables

## Database setup

**Updating an existing database:** run `database/softdelete-migration.sql` on the configured `FestivalManagement` database before starting the updated apps. It adds a nullable `DeletedAtUtc` column and is safe to run more than once. The schema script below is for a fresh setup.

1. In SSMS, connect to `.\SQLEXPRESS` using Windows Authentication and refresh Object Explorer. The database is named `FestivalManagement`.
2. On a fresh instance only, execute `database/databasescheme.sql` first. **It deletes and recreates the `FestivalManagement` database**; do not rerun it after entering data you need to keep.
3. Execute `database/sampledata.sql` only once after creating the schema. It inserts six base records and the initial lookup values.
4. Execute `database/expandeddata.sql` to add 18 fictional people and four values to each lookup table. It preserves existing records and can be rerun without duplicates. The supplied data then has 24 people: eight Performers, eight Crew members and eight Vendors.
5. Execute `database/verification.sql` to display the imported records and their role-specific relationships.

Both apps supply an `appsettings.json` that uses the local SQL Server Express instance and current Windows user:

```json
{
  "ConnectionString": "Server=.\\SQLEXPRESS;Database=FestivalManagement;Integrated Security=true;Encrypt=true;TrustServerCertificate=true;"
}
```

On another computer, change `Server` to that computer's installed instance name. `TrustServerCertificate=true` is intended only for the local classroom instance; configure certificate validation for a remote server. Alternatively, define `FESTIVAL_DB_CONNECTION`; the environment variable takes precedence and avoids storing a password in the project.

## Build and run

Open `FestivalManagement.sln` in Visual Studio and restore NuGet packages.

In Solution Explorer, right-click `FestivalManagement.Console`, choose **Set as Startup Project** and press **F5** to run the text menu. Options 1–5 add, list, filter, edit and move records to the recycle bin. Edit and delete ask for `PersonID`, and delete requires confirmation. Options 6–8 provide search, sorting and the cost report. Option 9 opens the recycle bin and restores a record by ID. Choose 0 to exit.

To use the graphical interface, set `FestivalManagement.WinForms` as the startup project and press **F5**. To run the console from a terminal, use:

```powershell
dotnet run --project src/FestivalManagement.Console/FestivalManagement.Console.csproj
```

In WinForms, select a person and press **Delete** to move them to the **Recycle Bin**. Open **Recycle Bin**, select a row and press **Restore** to return that person to the active list. Either interface can restore a record archived by the other.

Use **Dark mode** or **Light mode** in the dashboard header to switch the WinForms palette. The preference is saved for the current Windows user and applies to the dashboard, editor, Recycle Bin and Cost Report.

Command-line build:

```powershell
dotnet restore FestivalManagement.sln
dotnet build FestivalManagement.sln --no-restore
dotnet test FestivalManagement.sln --no-build
```

To include the real-database integration test, set a connection string to a disposable database that has already been created from the three SQL scripts:

```powershell
$env:FESTIVAL_TEST_DB_CONNECTION = "Server=.\SQLEXPRESS;Database=FestivalManagement;Integrated Security=true;Encrypt=true;TrustServerCertificate=true;"
dotnet test FestivalManagement.sln
```

The three integration tests create uniquely named records for each role, read and update them, verify archive and restore, then remove their fixtures in `finally` blocks. Without `FESTIVAL_TEST_DB_CONNECTION`, the integration methods return early without verifying SQL Server.

## Business rules

- Email is required, syntactically valid, normalised to lower case and unique.
- A performer has a non-negative fee and exactly two different genres.
- A full-time crew member works 25-40 weekly hours; a part-time crew member works 1-24 hours. The hourly rate cannot be negative.
- A vendor has a business name and exactly three different product categories.
- A person's role cannot change during editing because the role determines the subtype table.
- Deletion always requires confirmation and records the UTC deletion time. It preserves the person ID, subtype and links. Archived records are excluded from active lists, search, cost reporting and Excel export. Their email addresses remain reserved while the records are archived.

## Extension features

- Search by partial name or email.
- Filter by role and sort by name or role.
- Polymorphic operational summaries in both lists.
- Cost report with separate Performer and Crew sections in both apps. It shows individual performer fees and crew hourly rates, weekly hours and weekly costs. The combined estimate covers performer fees and one week of crew costs.
- WinForms exports the currently displayed people, with their active role filter and sort order, to a formatted `.xlsx` workbook. Telephone values remain text so leading zeroes are preserved. Excel does not need to be installed to create the file.
- Busy-state feedback and safe user-facing error messages.
- Twenty-two portable domain/service/export tests plus three optional live SQL Server CRUD integration tests, one for each role.
- A WinForms presentation with passive views and controllers, separated from the reusable application and domain model.

## Design evidence

Editable PlantUML sources and rendered PNG/SVG files are stored in `design`. The set includes the use case, domain class, application class, layered architecture, add-performer sequence and entity relationship diagrams. The ERD shows the cardinalities enforced by SQL keys; domain validation enforces exactly two genres or three categories, and an application transaction creates the subtype matching each person's role.

## Academic integrity

The final report includes the required AI-use declaration. The student must review it, understand and be able to explain every submitted line, and complete the blank name and Student ID fields before submission.
