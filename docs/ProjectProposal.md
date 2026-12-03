# Hospital Management System — Project Proposal

## 1. Project Title
**Design and Implementation of a Desktop-Based Hospital Management System Using C#, Windows Forms, and SQLite**

## 2. Background
Hospitals coordinate patient registration, medical consultations, appointments, admissions, billing, and reporting. When these activities are handled through disconnected paper records or spreadsheets, staff may experience duplicated records, slow retrieval, inconsistent information, and difficulty preparing operational reports.

This project proposes a desktop application that brings core administrative workflows into one system. The first implementation targets a single hospital or clinic and uses a local SQLite database. The application is intended as an academic software engineering project and a foundation for further development.

## 3. Problem Statement
Manual or fragmented record keeping can make it difficult to find patient information, coordinate appointments, track admissions, calculate outstanding balances, and produce reliable reports. The project addresses these workflow problems through a centralized application with role-aware access and structured data storage.

## 4. General Objective
To design, implement, and test a maintainable hospital management application that supports essential administrative and operational workflows.

## 5. Specific Objectives
1. Provide a secure login interface and role-aware navigation.
2. Register, search, update, and view patient profiles.
3. Maintain doctor and department information.
4. Schedule and manage patient appointments.
5. Record admissions, rooms, and bed assignments.
6. Create invoices and record payments.
7. Generate operational and financial reports.
8. Store records persistently in SQLite.
9. Validate user input and preserve referential integrity.
10. Test core models, validation rules, and business workflows.

## 6. Scope
The initial scope includes patient management, doctor management, department management, appointments, admissions, billing, payments, basic reporting, user accounts, and database backup support. The initial deployment is a Windows desktop application using a local database file.

## 7. Out of Scope for the Initial Release
- Direct integration with national health information systems.
- Insurance company claim processing.
- Online patient portals and mobile applications.
- Electronic prescribing connected to pharmacies.
- Laboratory equipment integration.
- Medical imaging storage and PACS integration.
- Multi-hospital cloud synchronization.
- Production-grade clinical decision support.

These features may be evaluated as future extensions.

## 8. Proposed Technology Stack
| Layer | Technology |
|---|---|
| Desktop user interface | C# and Windows Forms |
| Runtime | .NET 10 for Windows |
| Data storage | SQLite |
| Data access | Microsoft.Data.Sqlite |
| Configuration | JSON appsettings |
| Automated tests | xUnit |
| Source control | Git and GitHub |
| Documentation | Markdown and PNG diagrams |

## 9. Main Users
- System administrator: manages users, roles, configuration, and backups.
- Receptionist: registers patients and schedules appointments.
- Doctor: reviews assigned appointments and relevant patient details.
- Nurse or admission staff: records admissions and bed allocation.
- Accountant or cashier: manages invoices and payment records.
- Department head: reviews department-level operational information.

Actual permissions must be enforced in application services, not merely by hiding buttons.

## 10. Expected Deliverables
1. Windows Forms application source code.
2. SQLite schema and seed scripts.
3. Model, repository, service, validation, and helper layers.
4. Automated test project.
5. Project proposal and requirements documentation.
6. System analysis and design documentation.
7. Database design documentation.
8. Use-case and workflow diagrams.
9. Installation and user instructions.

## 11. Methodology
The project follows an iterative development approach. Requirements are identified first, followed by system analysis, database design, implementation, testing, and evaluation. Each module is implemented and reviewed incrementally. Source control is used to track changes and preserve a history of development decisions.

## 12. Quality and Evaluation
The project will be evaluated against functional requirements, input validation, database consistency, usability, test results, maintainability, and documentation completeness. Tests will cover representative valid and invalid data. Manual acceptance tests will verify complete workflows through the graphical interface.

## 13. Risks and Mitigation
| Risk | Mitigation |
|---|---|
| Data loss | Scheduled backups and restore tests |
| Invalid records | Centralized validation and database constraints |
| Unauthorized access | Password hashing and role checks |
| Duplicate records | Unique constraints and duplicate checks |
| Integration errors | Automated tests and incremental builds |
| Scope expansion | Prioritize the agreed minimum viable release |

## 14. Ethical and Privacy Considerations
The application may contain sensitive personal and health information. Development and demonstration must use fictional data. Access should be limited by role, passwords must never be stored in plain text, and logs should avoid exposing sensitive information. A real deployment requires institutional approval, applicable legal review, security testing, and a documented data-retention policy.

## 15. Conclusion
The proposed system provides a practical foundation for improving administrative coordination in a hospital environment. Its modular structure supports incremental implementation, testing, and future extension. It is an academic software project and must not be treated as clinically validated or production-ready without further review.
