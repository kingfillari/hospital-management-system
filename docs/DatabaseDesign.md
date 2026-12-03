# Hospital Management System — Database Design

## 1. Database Overview
The initial database uses SQLite. Tables use integer primary keys for internal relationships and separate text business identifiers for human-readable references. Foreign keys and constraints protect data integrity.

## 2. Main Entities
| Entity | Purpose |
|---|---|
| Users | Application accounts and roles |
| Departments | Hospital organizational units |
| Patients | Patient demographic and contact records |
| Doctors | Doctor profiles and department association |
| Appointments | Patient-doctor scheduled visits |
| Rooms | Hospital rooms and capacity |
| Beds | Individual bed inventory |
| Admissions | Inpatient stays |
| Bills | Patient invoices |
| Payments | Payment transactions |
| AuditLogs | Security and data-change history |
| SystemSettings | Configurable key-value settings |
| Notifications | User-facing messages |
| BackupHistory | Database backup metadata |

## 3. Relationships
- One department can have many doctors.
- One patient can have many appointments.
- One doctor can have many appointments.
- One patient can have many admissions.
- One department can contain many rooms or beds.
- One patient can have many bills.
- One bill can have many payments.
- One user can create many audit records.
- One user can receive many notifications.

## 4. Primary Keys and Business Identifiers
`Id` is the internal integer primary key. Fields such as `PatientNumber`, `DoctorNumber`, `AppointmentNumber`, `AdmissionNumber`, `InvoiceNumber`, and `PaymentNumber` are unique business identifiers. Do not put a generated text identifier into an integer primary-key field.

## 5. Data Types
- Integer: primary keys, foreign keys, boolean flags, counts.
- Text: names, identifiers, dates stored in ISO format, descriptions, statuses.
- Real: avoid for currency calculations where exact decimal arithmetic is required.
- Decimal in application code: use integer minor units or a carefully defined decimal-to-text/integer storage strategy for money.

**Financial storage note:** SQLite does not provide a native fixed-precision decimal type. For reliable currency arithmetic, consider storing monetary amounts as integer minor units (for example, cents or the smallest unit used by the currency) and converting in the application. If the existing schema uses REAL, review and migrate it before relying on it for real financial records.

## 6. Constraints
- Business identifiers should be unique and not null.
- Required names and relationships should be not null.
- Foreign keys should be enabled on every connection.
- Payment amounts must be positive.
- Bill totals and balances must not be negative.
- Status values should be constrained to supported values.
- Date ranges should be validated in the application and, where practical, in SQL.

## 7. Indexing
Indexes should support common searches:
- Patient number, patient name, and phone.
- Doctor number, department, and specialization.
- Appointment date, patient, doctor, and status.
- Admission status and date.
- Invoice number, patient, and status.
- Payment bill reference and date.
- Audit user and timestamp.

Indexes improve reads but add write overhead. Validate indexes with representative queries and query plans.

## 8. Referential Integrity
Use foreign keys to prevent orphaned records. Choose delete behavior deliberately. Historical records should generally be retained; deactivate master records instead of deleting them. Avoid cascading deletion of financial and clinical history.

## 9. Transactions
Use transactions when a workflow changes more than one related row. For example, payment recording should insert a payment and update the bill balance atomically. Admission allocation should create an admission and reserve a bed atomically.

## 10. Database Security
Restrict access to the database file and backup directory. Do not store plaintext passwords. Avoid logging sensitive data. Use parameterized commands and validate input. A local SQLite file does not provide the same centralized access controls as a database server, so operating-system permissions are important.

## 11. Backup and Recovery
Backups should be made using a safe SQLite backup process. Each backup should include a timestamp and be checked for integrity. Restore tests should be part of maintenance. Backup files may contain sensitive information and must be protected.

## 12. Schema Evolution
Track schema versions. Apply migrations in a transaction where possible. Back up before migrations and verify the result. Do not rely on manually editing a production database schema.

## 13. Seed Data
Seed scripts should contain fictional demonstration data only. Never use real patient information as sample data. Seed scripts should be repeatable where possible and should not create a production administrator account with a known default password.

## 14. Known Design Considerations
The initial schema is a starting point and must be reconciled with the actual C# model and repository implementation. In particular:
- Confirm model property names and nullability.
- Confirm whether date/time values use ISO strings.
- Decide a consistent monetary storage representation.
- Ensure bed allocation has a reliable active-admission uniqueness rule.
- Ensure invoice totals are derived from line items if itemized billing is required.
- Define refund handling as a separate audited workflow.
- Define retention and archival rules with the institution.

## 15. Conclusion
The schema supports the initial HMS modules, but correctness depends on consistent repository mapping, transaction boundaries, migration control, and security practices.
