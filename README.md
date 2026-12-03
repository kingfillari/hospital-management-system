# Hospital Management System

A Windows desktop Hospital Management System built with C#, Windows Forms, .NET 10, and SQLite.

> **Project status:** Academic development project. This repository is not a clinically validated or production-ready hospital information system. Use fictional data during development and demonstrations.

## Features

- User login and role-aware navigation.
- Patient registration, search, and profile management.
- Doctor and department management.
- Appointment scheduling and status tracking.
- Patient admission and bed/room management.
- Invoice and payment management.
- Operational and financial reports.
- SQLite persistence and database backup support.
- Input validation and audit logging.
- Automated unit tests with xUnit.

## Technology Stack

| Component | Technology |
|---|---|
| Language | C# |
| Desktop UI | Windows Forms |
| Runtime | .NET 10 for Windows |
| Database | SQLite |
| Data provider | Microsoft.Data.Sqlite |
| Tests | xUnit |
| Version control | Git |

## Repository Structure

```text
hospital-management-system/
├── HospitalManagementSystem.sln
├── src/
│   └── HospitalManagementSystem/
│       ├── Forms/
│       ├── Models/
│       ├── Services/
│       ├── Validators/
│       ├── Helpers/
│       ├── Data/
│       │   └── Repositories/
│       ├── Resources/
│       └── appsettings.json
├── database/
│   ├── hospital.db
│   ├── schema.sql
│   ├── seed.sql
│   └── backups/
├── tests/
│   └── HospitalManagementSystem.Tests/
├── docs/
└── README.md
```

## Prerequisites

- Windows 10 or later.
- .NET 10 SDK.
- Visual Studio 2022 with the .NET desktop development workload, or Visual Studio Code with C# tooling.
- Git.
- SQLite command-line tools are optional but useful for database inspection.

Check the installed SDK:

```powershell
dotnet --info
```

## Clone the Repository

```powershell
git clone https://github.com/kingfillari/hospital-management-system.git
cd hospital-management-system
```

## Initialize the Database

Run commands from the repository root. If SQLite CLI is installed:

```powershell
sqlite3 database/hospital.db ".read database/schema.sql"
sqlite3 database/hospital.db ".read database/seed.sql"
sqlite3 database/hospital.db ".tables"
```

The seed script uses fictional demonstration records. Do not insert real patient information into a development database.

## Build the Application

```powershell
dotnet restore HospitalManagementSystem.sln
dotnet build HospitalManagementSystem.sln
```

## Run the Application

```powershell
dotnet run --project src/HospitalManagementSystem/HospitalManagementSystem.csproj
```

The actual login credentials depend on the authentication implementation in the current source. Do not rely on a hardcoded demonstration account for real use. Replace development authentication with secure password hashing and role-based authorization before deployment.

## Run Automated Tests

```powershell
dotnet test tests/HospitalManagementSystem.Tests/HospitalManagementSystem.Tests.csproj
```

To run all tests in the solution:

```powershell
dotnet test HospitalManagementSystem.sln
```

The test project references the application project. If the project uses different namespaces or method signatures, update the test code to match the actual source before running the suite.

## Configuration

Application configuration is stored in:

```text
src/HospitalManagementSystem/appsettings.json
```

Review the database path carefully. Relative paths depend on the process working directory. For deployment, use a stable writable data directory and restrict file-system permissions.

Do not commit secrets, production credentials, private keys, or real patient information.

## Documentation

- [Project Proposal](docs/ProjectProposal.md)
- [Requirements](docs/Requirements.md)
- [System Analysis](docs/SystemAnalysis.md)
- [System Design](docs/SystemDesign.md)
- [Database Design](docs/DatabaseDesign.md)
- [Use Case Diagram](docs/UseCaseDiagram.png)
- [System Flowchart](docs/Flowchart.png)

## Security and Privacy

- Never store passwords in plain text.
- Use a modern password-hashing algorithm with a unique salt.
- Use parameterized SQL commands.
- Enforce authorization in services, not only in the UI.
- Protect database and backup files with operating-system permissions.
- Avoid logging sensitive patient details.
- Use fictional records in development and screenshots.
- Test backup restoration.
- Obtain institutional approval and appropriate legal/security review before handling real patient data.

## Financial Data Warning

SQLite's `REAL` storage class is floating point. It should not be used blindly for exact financial calculations. Prefer integer minor units or a documented exact-decimal storage strategy, and use C# `decimal` for calculations.

## Development Workflow

1. Create a feature branch for substantial changes.
2. Implement one module at a time.
3. Add or update unit tests.
4. Run `dotnet build`.
5. Run `dotnet test`.
6. Review database migrations and backup behavior.
7. Commit focused changes with meaningful messages.

## Known Limitations

- This is an academic project and requires further security and usability review.
- The test suite is a starting point and does not replace integration or acceptance testing.
- SQLite is intended for a local or modest single-site deployment; shared multi-user deployments need architecture review.
- External insurance, laboratory, pharmacy, and national health-system integrations are not included.
- Clinical decision support is not included.

## License

This project is distributed under the MIT License. See [LICENSE](LICENSE).

## Author

**KingFillari**

- GitHub: https://github.com/kingfillari
- LinkedIn: https://linkedin.com/in/fillimon-gebre
- Portfolio: https://kingfillari-portfolio.netlify.app

---
