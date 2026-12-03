# Hospital Management System — System Design

## 1. Design Goals
The system design aims to provide separation of concerns, reliable data handling, testable business rules, clear user workflows, and a maintainable structure. The first release is a Windows desktop application using SQLite.

## 2. Architectural Style
Use a layered architecture:

1. Presentation: Windows Forms.
2. Application: services coordinating use cases.
3. Domain: models and business rules.
4. Validation: input and entity validation.
5. Persistence: repositories and database connection management.
6. Storage: SQLite database and SQL scripts.

The presentation layer should not contain raw SQL. Repositories should not display message boxes. Services should coordinate business operations and enforce authorization and workflow rules.

## 3. Proposed Source Structure
```text
src/HospitalManagementSystem/
├── Forms/
│   ├── Patients/
│   ├── Doctors/
│   ├── Departments/
│   ├── Appointments/
│   ├── Admissions/
│   ├── Billing/
│   └── Reports/
├── Models/
├── Services/
├── Validators/
├── Helpers/
├── Data/
│   └── Repositories/
├── Resources/
│   ├── Images/
│   └── Icons/
├── appsettings.json
├── Program.cs
└── HospitalManagementSystem.csproj
```

## 4. Presentation Design
The main window provides navigation to dashboard and functional modules. Each module should use consistent page titles, search areas, data grids, action buttons, and validation messages. Forms should support keyboard navigation and clear confirmation before destructive actions.

## 5. Service Design
Services represent application use cases. Examples:
- AuthenticationService: login, logout, password changes, lockout.
- PatientService: register, update, search, deactivate.
- DoctorService: manage doctor profiles and availability.
- AppointmentService: schedule, reschedule, cancel, complete.
- AdmissionService: admit, assign bed, discharge.
- BillingService: create invoice, apply payment, calculate balance.
- ReportService: query and prepare authorized report data.

Services should receive repositories through constructor injection where practical. This reduces hidden dependencies and improves testability.

## 6. Repository Design
Repositories encapsulate database operations. Each repository should:
- Use parameterized SQL.
- Open and dispose connections safely.
- Map database rows to models consistently.
- Use transactions for multi-step writes.
- Avoid UI dependencies.
- Return clear results for not-found and duplicate cases.
- Avoid swallowing exceptions without logging or handling.

## 7. Database Connection
The connection string should be read from configuration and resolved to a stable application data location. A relative path alone can point to different locations depending on the current working directory. Production deployment should use a writable data directory with appropriate permissions.

## 8. Authentication and Authorization
Passwords must be hashed with a modern password-hashing approach and unique salt. Login attempts should be rate-limited or temporarily locked after repeated failures. Every sensitive service operation should verify the current user's role and permission. A hidden button is not an authorization control.

## 9. Transaction Boundaries
The following operations should be transactional:
- Create admission and allocate bed.
- Discharge admission and release bed.
- Create invoice and invoice line items.
- Record payment and update invoice balance.
- Create or update related records where partial completion would leave inconsistent state.

## 10. Error Handling
Expected validation errors should be returned as structured results and shown in user-friendly messages. Unexpected exceptions should be logged with a correlation or event identifier. Logs must not include passwords, authentication tokens, or unnecessary patient details.

## 11. Logging and Audit
Application logs support troubleshooting. Audit logs capture who performed a business action, what entity was affected, and when it occurred. Audit history should be append-oriented and access restricted.

## 12. Backup Design
Use SQLite's supported backup mechanism or a safe database backup procedure rather than copying a database file while it is being modified. Verify the backup and periodically test restoring it. Retain a defined number of backups and protect them from unauthorized access.

## 13. Testing Strategy
- Unit tests: models, validators, and isolated business rules.
- Repository tests: SQL operations against a temporary test database.
- Service tests: workflow and authorization behavior.
- UI acceptance tests: critical user journeys.
- Recovery tests: backup and restore.
- Security tests: access control, password handling, SQL injection resistance.

## 14. Deployment
The initial deployment targets supported Windows computers with the required .NET runtime. The database should be stored in a writable application data directory, not inside a protected installation directory. Installation instructions must document configuration, backup, and upgrade steps.

## 15. Future Improvements
Potential extensions include a service-based API, a multi-user database server, patient portal, mobile clients, laboratory integration, and interoperability with external health systems. These require separate security and architecture reviews.
