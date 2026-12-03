# Hospital Management System — Software Requirements

## 1. Purpose
This document defines the initial functional and non-functional requirements for the Hospital Management System (HMS). It is the baseline for implementation and acceptance testing.

## 2. Product Overview
HMS is a Windows desktop application built with C# Windows Forms and SQLite. It centralizes selected administrative workflows for one hospital installation. The initial system uses a local database file.

## 3. Stakeholders and User Classes
| User class | Main responsibilities |
|---|---|
| Administrator | Users, roles, configuration, backups |
| Receptionist | Patient registration and appointments |
| Doctor | Assigned appointment and patient review |
| Nurse/admission staff | Admissions and bed allocation |
| Cashier/accountant | Invoices, payments, financial reports |
| Department head | Department oversight |

## 4. Functional Requirements

### FR-001 Authentication
The system shall require an authenticated user before access to protected modules. Passwords shall be stored using a suitable password-hashing algorithm with a unique salt. The system shall support logout and session timeout.

### FR-002 Role-Based Authorization
The system shall authorize actions according to assigned roles. Authorization shall be checked in the service or application layer, not only in the user interface.

### FR-003 Patient Management
The system shall allow authorized users to register patients, generate patient numbers, view patient details, search records, update permitted fields, and deactivate records. It shall validate required fields and prevent invalid dates.

### FR-004 Doctor Management
The system shall allow authorized users to create, view, search, update, and deactivate doctor profiles. A doctor may be associated with a department. Doctor numbers and license numbers shall be checked for uniqueness where provided.

### FR-005 Department Management
The system shall maintain department names, descriptions, locations, contact details, and capacity information. Duplicate department names shall be prevented.

### FR-006 Appointment Management
The system shall schedule appointments for an existing patient and doctor. It shall store date, time, reason, department, and status. It shall support rescheduling, cancellation, and completion subject to business rules. Scheduling conflicts shall be checked before confirmation.

### FR-007 Admission Management
The system shall record patient admissions, admission reason, department, responsible doctor, room, bed, and admission status. Discharge shall record a discharge date and summary. Bed availability shall be updated consistently.

### FR-008 Billing
The system shall create invoices for patients and optionally link invoices to admissions. It shall calculate subtotal, discount, tax, total, amount paid, and balance using decimal arithmetic.

### FR-009 Payment Management
The system shall record payments against an existing invoice. It shall validate positive amounts, supported payment methods, and outstanding balance. Partial payments shall be supported when enabled.

### FR-010 Reporting
The system shall provide patient, appointment, admission, and financial summaries. Reports shall support filtering by date and relevant status. Exported reports shall not expose data beyond the user's permissions.

### FR-011 Audit Logging
The system shall record important security and data-change events, including the actor, action, entity, and timestamp. Sensitive values such as passwords shall never be written to audit logs.

### FR-012 Backup and Restore
The system shall support creating database backups and documenting backup history. Restore procedures shall be tested before a real deployment.

### FR-013 Notifications
The system may display reminders and operational notifications for appointments, payments, and system events.

## 5. Non-Functional Requirements
- NFR-001 Usability: screens shall use consistent labels, navigation, and validation messages.
- NFR-002 Performance: common local searches should complete promptly for the expected deployment dataset.
- NFR-003 Reliability: database operations involving multiple related records shall use transactions.
- NFR-004 Security: passwords shall be hashed; SQL shall use parameters; access shall be role-checked.
- NFR-005 Privacy: development data shall be fictional; sensitive fields shall be protected.
- NFR-006 Maintainability: code shall be separated into UI, models, services, repositories, and validation layers.
- NFR-007 Portability: the initial target is supported Windows desktop environments.
- NFR-008 Recoverability: backups shall be verifiable and restore instructions documented.
- NFR-009 Testability: core business rules shall be testable independently of the UI.
- NFR-010 Accessibility: controls shall have readable labels, keyboard navigation, and sufficient contrast.

## 6. Data Requirements
The database shall store users, departments, patients, doctors, appointments, rooms, beds, admissions, bills, payments, audit logs, settings, notifications, and backup history. Primary keys shall identify rows. Foreign keys shall preserve relationships. Unique constraints shall protect business identifiers.

## 7. Business Rules
1. A patient number must identify one patient.
2. A doctor number must identify one doctor.
3. An appointment must reference an existing patient and doctor.
4. A discharged admission must have a valid discharge date.
5. A bed must not be assigned to more than one active admission at a time.
6. A payment must reference an existing invoice.
7. A payment amount must be greater than zero.
8. The sum of completed payments must not exceed the invoice total unless an explicitly approved refund/credit workflow is implemented.
9. Financial calculations must use decimal values in application code.
10. Deletion of referenced records should normally be restricted or replaced with deactivation.

## 8. External Interface Requirements
The user interface shall be a Windows Forms desktop application. The data interface shall use SQLite through parameterized data-access code. CSV export may be provided for reports. External services are not required for the initial release.

## 9. Acceptance Criteria
- A user can authenticate with a valid account and is denied with invalid credentials.
- A receptionist can register and search a patient.
- An administrator can manage departments and doctors.
- An appointment can be created for valid patient and doctor records.
- Conflicting appointment slots are rejected or explicitly handled.
- An admission can be created and discharged with consistent bed availability.
- An invoice can receive one or more valid payments.
- Reports return data consistent with stored records.
- Database backup and restore can be demonstrated.
- Automated tests pass and the solution builds successfully.

## 10. Assumptions and Constraints
The initial system is single-site and Windows-based. SQLite is suitable for a small local deployment, but concurrent multi-user use over shared network storage requires a different deployment architecture and database evaluation. Clinical workflows must be reviewed by qualified hospital personnel before operational use.
