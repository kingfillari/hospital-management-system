
-- ============================================================
-- HOSPITAL MANAGEMENT SYSTEM
-- Initial Database Seed Data
-- Database Engine: SQLite
-- Version: 1.0
-- ============================================================

PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

-- ============================================================
-- 1. DEPARTMENTS
-- ============================================================

INSERT OR IGNORE INTO Departments (
    DepartmentNumber,
    Name,
    Description,
    Location,
    Phone,
    Email,
    MaximumCapacity,
    CurrentOccupancy,
    IsActive
)
VALUES
(
    'DEPT-001',
    'General Medicine',
    'General medical consultation and treatment.',
    'Main Building - Ground Floor',
    '0911000001',
    'medicine@hospital.local',
    50,
    0,
    1
),
(
    'DEPT-002',
    'Pediatrics',
    'Medical services for infants and children.',
    'Main Building - First Floor',
    '0911000002',
    'pediatrics@hospital.local',
    30,
    0,
    1
),
(
    'DEPT-003',
    'Cardiology',
    'Diagnosis and treatment of heart conditions.',
    'Main Building - Second Floor',
    '0911000003',
    'cardiology@hospital.local',
    20,
    0,
    1
),
(
    'DEPT-004',
    'Emergency',
    'Emergency medical care and urgent treatment.',
    'Emergency Block',
    '0911000004',
    'emergency@hospital.local',
    40,
    0,
    1
),
(
    'DEPT-005',
    'Surgery',
    'Surgical assessment and treatment services.',
    'Surgical Block',
    '0911000005',
    'surgery@hospital.local',
    25,
    0,
    1
),
(
    'DEPT-006',
    'Obstetrics and Gynecology',
    'Maternal health and reproductive healthcare.',
    'Main Building - Third Floor',
    '0911000006',
    'obgyn@hospital.local',
    30,
    0,
    1
);

-- ============================================================
-- 2. SAMPLE PATIENTS
-- These are fictional records for development and testing.
-- ============================================================

INSERT OR IGNORE INTO Patients (
    PatientNumber,
    FirstName,
    LastName,
    Gender,
    DateOfBirth,
    Phone,
    Email,
    Address,
    BloodGroup,
    EmergencyContactName,
    EmergencyContactPhone,
    EmergencyContactRelationship,
    Allergies,
    MedicalHistory,
    Notes,
    IsActive
)
VALUES
(
    'PAT-1001',
    'Abel',
    'Tesfay',
    'Male',
    '1998-04-15',
    '0912345001',
    'abel.example@hospital.local',
    'Mekelle, Ethiopia',
    'O+',
    'Tesfay Gebre',
    '0912345101',
    'Father',
    'None reported',
    'No known medical history',
    'Development sample patient.',
    1
),
(
    'PAT-1002',
    'Martha',
    'Gebremariam',
    'Female',
    '2001-08-22',
    '0912345002',
    'martha.example@hospital.local',
    'Mekelle, Ethiopia',
    'A+',
    'Gebremariam Hailu',
    '0912345102',
    'Parent',
    'None reported',
    'No known medical history',
    'Development sample patient.',
    1
),
(
    'PAT-1003',
    'Daniel',
    'Berhe',
    'Male',
    '1985-02-10',
    '0912345003',
    'daniel.example@hospital.local',
    'Adigrat, Ethiopia',
    'B+',
    'Berhe Daniel',
    '0912345103',
    'Brother',
    'Penicillin',
    'Reported allergy to penicillin.',
    'Development sample patient.',
    1
),
(
    'PAT-1004',
    'Selam',
    'Amanuel',
    'Female',
    '1995-11-05',
    '0912345004',
    'selam.example@hospital.local',
    'Mekelle, Ethiopia',
    'AB+',
    'Amanuel Solomon',
    '0912345104',
    'Parent',
    'None reported',
    'No known medical history',
    'Development sample patient.',
    1
),
(
    'PAT-1005',
    'Yonas',
    'Haile',
    'Male',
    '1979-06-30',
    '0912345005',
    'yonas.example@hospital.local',
    'Wukro, Ethiopia',
    'O-',
    'Haile Yonas',
    '0912345105',
    'Sibling',
    'None reported',
    'No known medical history',
    'Development sample patient.',
    1
);

-- ============================================================
-- 3. SAMPLE DOCTORS
-- ============================================================

INSERT OR IGNORE INTO Doctors (
    DoctorNumber,
    FirstName,
    LastName,
    Specialization,
    Qualification,
    LicenseNumber,
    Phone,
    Email,
    DepartmentId,
    DepartmentName,
    Gender,
    JoiningDate,
    IsAvailable,
    IsActive,
    ConsultationFee,
    Biography,
    WorkingDays,
    WorkingHours
)
VALUES
(
    'DOC-1001',
    'Samuel',
    'Kiros',
    'General Practitioner',
    'Doctor of Medicine',
    'LIC-1001',
    '0922000001',
    'samuel.kiros@hospital.local',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'General Medicine',
    'Male',
    '2023-01-10',
    1,
    1,
    300.00,
    'Sample general medicine doctor.',
    'Monday,Tuesday,Wednesday,Thursday,Friday',
    '08:00-17:00'
),
(
    'DOC-1002',
    'Hanna',
    'Mekonnen',
    'Pediatrician',
    'Specialist in Pediatrics',
    'LIC-1002',
    '0922000002',
    'hanna.mekonnen@hospital.local',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-002'),
    'Pediatrics',
    'Female',
    '2022-05-15',
    1,
    1,
    400.00,
    'Sample pediatrics doctor.',
    'Monday,Tuesday,Wednesday,Thursday,Friday',
    '08:00-16:00'
),
(
    'DOC-1003',
    'Mulugeta',
    'Alem',
    'Cardiologist',
    'Specialist in Cardiology',
    'LIC-1003',
    '0922000003',
    'mulugeta.alem@hospital.local',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-003'),
    'Cardiology',
    'Male',
    '2021-09-01',
    1,
    1,
    600.00,
    'Sample cardiology doctor.',
    'Monday,Wednesday,Friday',
    '09:00-16:00'
),
(
    'DOC-1004',
    'Rahel',
    'Girmay',
    'Emergency Physician',
    'Doctor of Medicine',
    'LIC-1004',
    '0922000004',
    'rahel.girmay@hospital.local',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-004'),
    'Emergency',
    'Female',
    '2024-02-01',
    1,
    1,
    350.00,
    'Sample emergency physician.',
    'Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday',
    'Shift Based'
);

-- ============================================================
-- 4. SAMPLE ROOMS
-- ============================================================

INSERT OR IGNORE INTO Rooms (
    RoomNumber,
    DepartmentId,
    RoomType,
    FloorNumber,
    Capacity,
    CurrentOccupancy,
    IsAvailable,
    Description
)
VALUES
(
    'GM-101',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'General Ward',
    0,
    4,
    0,
    1,
    'General medicine room 101.'
),
(
    'GM-102',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'Private Room',
    0,
    1,
    0,
    1,
    'General medicine private room.'
),
(
    'PD-201',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-002'),
    'Pediatric Ward',
    1,
    4,
    0,
    1,
    'Pediatrics room 201.'
),
(
    'CR-301',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-003'),
    'Cardiology Ward',
    2,
    2,
    0,
    1,
    'Cardiology room 301.'
),
(
    'ER-001',
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-004'),
    'Emergency Room',
    0,
    2,
    0,
    1,
    'Emergency treatment room.'
);

-- ============================================================
-- 5. SAMPLE BEDS
-- ============================================================

INSERT OR IGNORE INTO Beds (
    BedNumber,
    RoomId,
    DepartmentId,
    BedType,
    IsAvailable,
    Description
)
VALUES
(
    'BED-GM-001',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'GM-101'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'Standard',
    1,
    'General medicine bed 1.'
),
(
    'BED-GM-002',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'GM-101'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'Standard',
    1,
    'General medicine bed 2.'
),
(
    'BED-GM-003',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'GM-101'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'Standard',
    1,
    'General medicine bed 3.'
),
(
    'BED-GM-004',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'GM-101'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-001'),
    'Standard',
    1,
    'General medicine bed 4.'
),
(
    'BED-PD-001',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'PD-201'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-002'),
    'Pediatric',
    1,
    'Pediatrics bed 1.'
),
(
    'BED-PD-002',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'PD-201'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-002'),
    'Pediatric',
    1,
    'Pediatrics bed 2.'
),
(
    'BED-CR-001',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'CR-301'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-003'),
    'Cardiology',
    1,
    'Cardiology bed 1.'
),
(
    'BED-CR-002',
    (SELECT Id FROM Rooms WHERE RoomNumber = 'CR-301'),
    (SELECT Id FROM Departments WHERE DepartmentNumber = 'DEPT-003'),
    'Cardiology',
    1,
    'Cardiology bed 2.'
);

-- ============================================================
-- 6. SYSTEM SETTINGS
-- ============================================================

INSERT OR IGNORE INTO SystemSettings (
    SettingKey,
    SettingValue,
    Description
)
VALUES
(
    'HospitalName',
    'Hospital Management System',
    'Name displayed in the application.'
),
(
    'Currency',
    'ETB',
    'Default hospital billing currency.'
),
(
    'CurrencySymbol',
    'Br',
    'Default currency symbol.'
),
(
    'DefaultLanguage',
    'en',
    'Default application language.'
),
(
    'AppointmentDurationMinutes',
    '30',
    'Default appointment duration.'
),
(
    'DefaultPaymentDueDays',
    '30',
    'Default number of days before an invoice is due.'
),
(
    'AllowPartialPayments',
    'true',
    'Whether partial invoice payments are allowed.'
),
(
    'DatabaseVersion',
    '1.0',
    'Current database schema version.'
),
(
    'MaintenanceMode',
    'false',
    'Whether the application is in maintenance mode.'
),
(
    'BackupEnabled',
    'true',
    'Whether automatic database backups are enabled.'
);

-- ============================================================
-- 7. VERIFY INITIAL DATA COUNTS
-- ============================================================

SELECT 'Departments' AS TableName, COUNT(*) AS TotalRecords
FROM Departments;

SELECT 'Patients' AS TableName, COUNT(*) AS TotalRecords
FROM Patients;

SELECT 'Doctors' AS TableName, COUNT(*) AS TotalRecords
FROM Doctors;

SELECT 'Rooms' AS TableName, COUNT(*) AS TotalRecords
FROM Rooms;

SELECT 'Beds' AS TableName, COUNT(*) AS TotalRecords
FROM Beds;

SELECT 'SystemSettings' AS TableName, COUNT(*) AS TotalRecords
FROM SystemSettings;

COMMIT;

-- ============================================================
-- END OF SEED DATA
-- ============================================================
