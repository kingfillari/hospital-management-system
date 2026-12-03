
-- ============================================================
-- HOSPITAL MANAGEMENT SYSTEM
-- Database Schema
-- Database Engine: SQLite
-- Version: 1.0
-- ============================================================

PRAGMA foreign_keys = ON;

-- ============================================================
-- 1. USERS
-- ============================================================

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    FullName TEXT NOT NULL,
    Email TEXT UNIQUE,
    Phone TEXT,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Receptionist',
    IsActive INTEGER NOT NULL DEFAULT 1,
    MustChangePassword INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    LastLoginAt TEXT,
    UpdatedAt TEXT,
    CreatedBy INTEGER,
    ProfileImagePath TEXT,
    Notes TEXT,
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);

CREATE INDEX IF NOT EXISTS IX_Users_Username
ON Users(Username);

CREATE INDEX IF NOT EXISTS IX_Users_Role
ON Users(Role);

-- ============================================================
-- 2. DEPARTMENTS
-- ============================================================

CREATE TABLE IF NOT EXISTS Departments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DepartmentNumber TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT,
    Location TEXT,
    Phone TEXT,
    Email TEXT,
    HeadDoctorId INTEGER,
    HeadDoctorName TEXT,
    MaximumCapacity INTEGER NOT NULL DEFAULT 0,
    CurrentOccupancy INTEGER NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    Notes TEXT,
    CHECK (MaximumCapacity >= 0),
    CHECK (CurrentOccupancy >= 0),
    CHECK (
        MaximumCapacity = 0
        OR CurrentOccupancy <= MaximumCapacity
    )
);

CREATE INDEX IF NOT EXISTS IX_Departments_Name
ON Departments(Name);

-- ============================================================
-- 3. PATIENTS
-- ============================================================

CREATE TABLE IF NOT EXISTS Patients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PatientNumber TEXT NOT NULL UNIQUE,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Gender TEXT NOT NULL,
    DateOfBirth TEXT NOT NULL,
    Phone TEXT NOT NULL,
    Email TEXT,
    Address TEXT,
    BloodGroup TEXT,
    EmergencyContactName TEXT,
    EmergencyContactPhone TEXT,
    EmergencyContactRelationship TEXT,
    Allergies TEXT,
    MedicalHistory TEXT,
    Notes TEXT,
    RegistrationDate TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive INTEGER NOT NULL DEFAULT 1,
    UpdatedAt TEXT,
    CHECK (Gender IN ('Male', 'Female', 'Other')),
    CHECK (
        BloodGroup IS NULL
        OR BloodGroup IN (
            'A+', 'A-', 'B+', 'B-',
            'AB+', 'AB-', 'O+', 'O-'
        )
    )
);

CREATE INDEX IF NOT EXISTS IX_Patients_PatientNumber
ON Patients(PatientNumber);

CREATE INDEX IF NOT EXISTS IX_Patients_FullName
ON Patients(FirstName, LastName);

CREATE INDEX IF NOT EXISTS IX_Patients_Phone
ON Patients(Phone);

-- ============================================================
-- 4. DOCTORS
-- ============================================================

CREATE TABLE IF NOT EXISTS Doctors (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DoctorNumber TEXT NOT NULL UNIQUE,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Specialization TEXT NOT NULL,
    Qualification TEXT,
    LicenseNumber TEXT UNIQUE,
    Phone TEXT,
    Email TEXT UNIQUE,
    DepartmentId INTEGER,
    DepartmentName TEXT,
    Gender TEXT,
    JoiningDate TEXT,
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    IsActive INTEGER NOT NULL DEFAULT 1,
    ConsultationFee REAL NOT NULL DEFAULT 0,
    Biography TEXT,
    WorkingDays TEXT,
    WorkingHours TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
        ON DELETE SET NULL,
    CHECK (ConsultationFee >= 0)
);

CREATE INDEX IF NOT EXISTS IX_Doctors_DoctorNumber
ON Doctors(DoctorNumber);

CREATE INDEX IF NOT EXISTS IX_Doctors_DepartmentId
ON Doctors(DepartmentId);

CREATE INDEX IF NOT EXISTS IX_Doctors_Specialization
ON Doctors(Specialization);

-- ============================================================
-- 5. APPOINTMENTS
-- ============================================================

CREATE TABLE IF NOT EXISTS Appointments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AppointmentNumber TEXT NOT NULL UNIQUE,
    PatientId INTEGER NOT NULL,
    PatientName TEXT,
    DoctorId INTEGER NOT NULL,
    DoctorName TEXT,
    DepartmentId INTEGER,
    DepartmentName TEXT,
    AppointmentDate TEXT NOT NULL,
    AppointmentTime TEXT NOT NULL,
    Reason TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Scheduled',
    Notes TEXT,
    CancellationReason TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    CompletedAt TEXT,
    CreatedByUserId INTEGER,
    FOREIGN KEY (PatientId)
        REFERENCES Patients(Id),
    FOREIGN KEY (DoctorId)
        REFERENCES Doctors(Id),
    FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
        ON DELETE SET NULL,
    FOREIGN KEY (CreatedByUserId)
        REFERENCES Users(Id)
        ON DELETE SET NULL,
    CHECK (
        Status IN (
            'Scheduled',
            'Completed',
            'Cancelled'
        )
    )
);

CREATE INDEX IF NOT EXISTS IX_Appointments_Date
ON Appointments(AppointmentDate);

CREATE INDEX IF NOT EXISTS IX_Appointments_Patient
ON Appointments(PatientId);

CREATE INDEX IF NOT EXISTS IX_Appointments_Doctor
ON Appointments(DoctorId);

CREATE INDEX IF NOT EXISTS IX_Appointments_Status
ON Appointments(Status);

-- ============================================================
-- 6. ROOMS
-- ============================================================

CREATE TABLE IF NOT EXISTS Rooms (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomNumber TEXT NOT NULL UNIQUE,
    DepartmentId INTEGER,
    RoomType TEXT NOT NULL DEFAULT 'General',
    FloorNumber INTEGER,
    Capacity INTEGER NOT NULL DEFAULT 1,
    CurrentOccupancy INTEGER NOT NULL DEFAULT 0,
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    Description TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
        ON DELETE SET NULL,
    CHECK (Capacity > 0),
    CHECK (CurrentOccupancy >= 0),
    CHECK (CurrentOccupancy <= Capacity)
);

CREATE INDEX IF NOT EXISTS IX_Rooms_Department
ON Rooms(DepartmentId);

-- ============================================================
-- 7. BEDS
-- ============================================================

CREATE TABLE IF NOT EXISTS Beds (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BedNumber TEXT NOT NULL UNIQUE,
    RoomId INTEGER NOT NULL,
    DepartmentId INTEGER,
    BedType TEXT NOT NULL DEFAULT 'Standard',
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    Description TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    FOREIGN KEY (RoomId)
        REFERENCES Rooms(Id),
    FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS IX_Beds_Room
ON Beds(RoomId);

CREATE INDEX IF NOT EXISTS IX_Beds_Availability
ON Beds(IsAvailable);

-- ============================================================
-- 8. ADMISSIONS
-- ============================================================

CREATE TABLE IF NOT EXISTS Admissions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AdmissionNumber TEXT NOT NULL UNIQUE,
    PatientId INTEGER NOT NULL,
    PatientName TEXT,
    DepartmentId INTEGER,
    DepartmentName TEXT,
    DoctorId INTEGER,
    DoctorName TEXT,
    BedNumber TEXT,
    RoomNumber TEXT,
    AdmissionDate TEXT NOT NULL,
    DischargeDate TEXT,
    AdmissionReason TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Admitted',
    Diagnosis TEXT,
    TreatmentPlan TEXT,
    DischargeSummary TEXT,
    Notes TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    CreatedByUserId INTEGER,
    FOREIGN KEY (PatientId)
        REFERENCES Patients(Id),
    FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
        ON DELETE SET NULL,
    FOREIGN KEY (DoctorId)
        REFERENCES Doctors(Id)
        ON DELETE SET NULL,
    FOREIGN KEY (CreatedByUserId)
        REFERENCES Users(Id)
        ON DELETE SET NULL,
    CHECK (
        Status IN (
            'Admitted',
            'Pending',
            'Discharged'
        )
    ),
    CHECK (
        DischargeDate IS NULL
        OR DischargeDate >= AdmissionDate
    )
);

CREATE INDEX IF NOT EXISTS IX_Admissions_Patient
ON Admissions(PatientId);

CREATE INDEX IF NOT EXISTS IX_Admissions_Status
ON Admissions(Status);

CREATE INDEX IF NOT EXISTS IX_Admissions_Date
ON Admissions(AdmissionDate);

-- ============================================================
-- 9. BILLS / INVOICES
-- ============================================================

CREATE TABLE IF NOT EXISTS Bills (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceNumber TEXT NOT NULL UNIQUE,
    PatientId INTEGER NOT NULL,
    PatientName TEXT,
    AdmissionId INTEGER,
    Description TEXT,
    SubTotal REAL NOT NULL DEFAULT 0,
    Discount REAL NOT NULL DEFAULT 0,
    Tax REAL NOT NULL DEFAULT 0,
    TotalAmount REAL NOT NULL DEFAULT 0,
    AmountPaid REAL NOT NULL DEFAULT 0,
    Balance REAL NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Unpaid',
    InvoiceDate TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DueDate TEXT,
    PaidDate TEXT,
    Notes TEXT,
    CreatedByUserId INTEGER,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    FOREIGN KEY (PatientId)
        REFERENCES Patients(Id),
    FOREIGN KEY (AdmissionId)
        REFERENCES Admissions(Id)
        ON DELETE SET NULL,
    FOREIGN KEY (CreatedByUserId)
        REFERENCES Users(Id)
        ON DELETE SET NULL,
    CHECK (SubTotal >= 0),
    CHECK (Discount >= 0),
    CHECK (Tax >= 0),
    CHECK (TotalAmount >= 0),
    CHECK (AmountPaid >= 0),
    CHECK (Balance >= 0),
    CHECK (AmountPaid <= TotalAmount),
    CHECK (
        Status IN (
            'Unpaid',
            'Partially Paid',
            'Paid',
            'Overdue',
            'Cancelled'
        )
    )
);

CREATE INDEX IF NOT EXISTS IX_Bills_InvoiceNumber
ON Bills(InvoiceNumber);

CREATE INDEX IF NOT EXISTS IX_Bills_Patient
ON Bills(PatientId);

CREATE INDEX IF NOT EXISTS IX_Bills_Status
ON Bills(Status);

-- ============================================================
-- 10. PAYMENTS
-- ============================================================

CREATE TABLE IF NOT EXISTS Payments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PaymentNumber TEXT NOT NULL UNIQUE,
    BillId INTEGER NOT NULL,
    InvoiceNumber TEXT,
    PatientId INTEGER NOT NULL,
    PatientName TEXT,
    Amount REAL NOT NULL,
    PaymentMethod TEXT NOT NULL,
    TransactionReference TEXT,
    PaymentDate TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status TEXT NOT NULL DEFAULT 'Completed',
    ReceivedBy TEXT,
    ReceivedByUserId INTEGER,
    Notes TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT,
    FOREIGN KEY (BillId)
        REFERENCES Bills(Id),
    FOREIGN KEY (PatientId)
        REFERENCES Patients(Id),
    FOREIGN KEY (ReceivedByUserId)
        REFERENCES Users(Id)
        ON DELETE SET NULL,
    CHECK (Amount > 0),
    CHECK (
        PaymentMethod IN (
            'Cash',
            'Bank Transfer',
            'Card',
            'Mobile Money',
            'Other'
        )
    ),
    CHECK (
        Status IN (
            'Pending',
            'Completed',
            'Failed',
            'Refunded'
        )
    )
);

CREATE INDEX IF NOT EXISTS IX_Payments_Bill
ON Payments(BillId);

CREATE INDEX IF NOT EXISTS IX_Payments_Patient
ON Payments(PatientId);

CREATE INDEX IF NOT EXISTS IX_Payments_Date
ON Payments(PaymentDate);

-- ============================================================
-- 11. AUDIT LOGS
-- ============================================================

CREATE TABLE IF NOT EXISTS AuditLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER,
    Username TEXT,
    Action TEXT NOT NULL,
    EntityName TEXT NOT NULL,
    EntityId TEXT,
    Description TEXT,
    OldValues TEXT,
    NewValues TEXT,
    IpAddress TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS IX_AuditLogs_User
ON AuditLogs(UserId);

CREATE INDEX IF NOT EXISTS IX_AuditLogs_Date
ON AuditLogs(CreatedAt);

-- ============================================================
-- 12. SYSTEM SETTINGS
-- ============================================================

CREATE TABLE IF NOT EXISTS SystemSettings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SettingKey TEXT NOT NULL UNIQUE,
    SettingValue TEXT,
    Description TEXT,
    UpdatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedBy INTEGER,
    FOREIGN KEY (UpdatedBy)
        REFERENCES Users(Id)
        ON DELETE SET NULL
);

-- ============================================================
-- 13. NOTIFICATIONS
-- ============================================================

CREATE TABLE IF NOT EXISTS Notifications (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER,
    Title TEXT NOT NULL,
    Message TEXT NOT NULL,
    NotificationType TEXT NOT NULL DEFAULT 'Information',
    IsRead INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ReadAt TEXT,
    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Notifications_User
ON Notifications(UserId, IsRead);

-- ============================================================
-- 14. BACKUP HISTORY
-- ============================================================

CREATE TABLE IF NOT EXISTS BackupHistory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BackupFileName TEXT NOT NULL,
    BackupPath TEXT NOT NULL,
    FileSizeBytes INTEGER,
    Status TEXT NOT NULL DEFAULT 'Completed',
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedBy INTEGER,
    Notes TEXT,
    FOREIGN KEY (CreatedBy)
        REFERENCES Users(Id)
        ON DELETE SET NULL
);

-- ============================================================
-- 15. VIEWS
-- ============================================================

CREATE VIEW IF NOT EXISTS View_PatientSummary AS
SELECT
    p.Id,
    p.PatientNumber,
    p.FirstName,
    p.LastName,
    p.FirstName || ' ' || p.LastName AS FullName,
    p.Gender,
    p.Phone,
    p.BloodGroup,
    p.RegistrationDate,
    p.IsActive
FROM Patients p;

CREATE VIEW IF NOT EXISTS View_InvoiceSummary AS
SELECT
    b.Id,
    b.InvoiceNumber,
    b.PatientId,
    b.PatientName,
    b.TotalAmount,
    b.AmountPaid,
    b.Balance,
    b.Status,
    b.InvoiceDate,
    b.DueDate
FROM Bills b;

CREATE VIEW IF NOT EXISTS View_AppointmentSummary AS
SELECT
    a.Id,
    a.AppointmentNumber,
    a.PatientName,
    a.DoctorName,
    a.DepartmentName,
    a.AppointmentDate,
    a.AppointmentTime,
    a.Status
FROM Appointments a;

-- ============================================================
-- END OF DATABASE SCHEMA
-- ============================================================
