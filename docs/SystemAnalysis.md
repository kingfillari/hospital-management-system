# Hospital Management System — System Analysis

## 1. Introduction
System analysis examines the current workflow challenges, identifies stakeholders, defines system boundaries, and describes how the proposed application will address the identified needs.

## 2. Existing-System Challenges
In a paper-based or disconnected workflow, patient information may be recorded in multiple places. Staff may need to search physical folders, telephone departments to confirm availability, or manually calculate invoice balances. Reports can require repeated data collection and may be inconsistent.

These observations describe common problems that the proposed system is intended to address. They are not claims about a specific hospital's current operations; a real project should validate them through interviews and observation.

## 3. Proposed System
The proposed HMS provides a shared application interface over a structured SQLite database. User actions are routed through application services and repositories. Validation is performed before data is persisted. Database constraints provide an additional layer of integrity.

## 4. System Boundary
Included:
- User authentication and role-aware access.
- Patient, doctor, and department records.
- Appointment scheduling and status management.
- Admission, room, and bed records.
- Invoice and payment records.
- Operational reports and audit history.
- Database backup support.

Excluded from the initial release:
- Hospital-wide electronic medical records.
- Laboratory and radiology equipment integrations.
- Insurance clearinghouse integrations.
- Patient-facing mobile and web portals.
- Multi-site replication and cloud synchronization.
- Clinical diagnosis recommendations.

## 5. Stakeholder Analysis
| Stakeholder | Interest | System support |
|---|---|---|
| Administrator | Control and accountability | User, role, configuration, audit |
| Receptionist | Fast patient intake | Registration and search |
| Doctor | Appointment information | Schedule and patient summary |
| Nurse | Admission coordination | Admission and bed records |
| Cashier | Accurate balances | Invoice and payment management |
| Department head | Department activity | Department-level reports |
| Patient | Correct administrative records | Accurate registration and scheduling |

## 6. Context Description
External actors interact with the HMS through the desktop user interface. Administrators maintain users and settings. Receptionists manage registration and appointments. Clinical and admission staff manage relevant operational records. Cashiers record invoices and payments. The database stores the resulting records.

## 7. Major Processes

### 7.1 Patient Registration
1. Staff opens the patient registration screen.
2. Staff enters demographic and contact details.
3. The application validates required fields and formats.
4. The service checks for duplicate business identifiers.
5. The repository saves the patient within a database transaction.
6. The application displays the generated patient number.

### 7.2 Appointment Scheduling
1. Staff searches for an existing patient.
2. Staff selects a doctor and appointment slot.
3. The application checks that the doctor is active and available.
4. The scheduling service checks for conflicting appointments.
5. The appointment is saved with a scheduled status.
6. The application confirms the appointment reference.

### 7.3 Admission and Bed Allocation
1. Staff selects the patient and department.
2. Staff selects an available room and bed.
3. The application verifies that the bed is not assigned to an active admission.
4. The admission and bed status are updated in one transaction.
5. On discharge, the discharge details are saved and the bed is released.

### 7.4 Billing and Payment
1. An authorized user creates an invoice.
2. The application calculates the total from line items and adjustments.
3. A cashier selects the invoice and enters payment details.
4. The service validates the amount against the remaining balance.
5. Payment and invoice balance are updated in one transaction.
6. A receipt or payment reference is displayed.

## 8. Data Flow
Input data enters through Windows Forms. Validation services check formats and business rules. Application services coordinate workflows. Repositories execute parameterized SQL commands. SQLite stores records and enforces constraints. Query results return through services to the interface and reports.

## 9. Proposed Architecture
- Presentation layer: Windows Forms screens and controls.
- Application/service layer: use cases and business workflows.
- Domain/model layer: entities and business concepts.
- Validation layer: reusable input and entity validation.
- Data-access layer: repositories and connection management.
- Database layer: SQLite schema, indexes, views, and constraints.

## 10. Feasibility
### Technical
The proposed technologies are suitable for a Windows desktop academic project. The team must verify .NET SDK availability, SQLite provider compatibility, and test execution on the target environment.

### Operational
The interface should be designed around the tasks performed by reception, clinical support, admission, and finance staff. User feedback is required before deployment.

### Economic
The initial stack uses widely available development tools and a local database. Costs may still arise from hardware, training, maintenance, security review, and operational support.

### Schedule
An iterative schedule can deliver core records first, followed by appointments, admissions, billing, reports, testing, and documentation.

## 11. Risks
- Incorrect data migration can corrupt records.
- Weak access control can expose sensitive information.
- A local database can become a bottleneck in multi-user environments.
- Unverified backup files may not restore correctly.
- UI-only validation can be bypassed.
- Incomplete audit trails can make changes difficult to investigate.

## 12. Controls
Use database constraints, parameterized SQL, transactions, password hashing, role-based authorization, audit logs, tested backups, and automated tests. Review access and retention policies with the institution.

## 13. Conclusion
The analysis supports a modular desktop solution for a defined set of hospital administrative workflows. The system should be evaluated with actual users and should not be deployed with real patient data until security, privacy, reliability, and institutional requirements have been reviewed.
