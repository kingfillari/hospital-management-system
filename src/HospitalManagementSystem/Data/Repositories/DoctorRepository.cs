
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories;

public class DoctorRepository : JsonRepository<Doctor>
{
    public DoctorRepository() : base("Doctors")
    {
    }

    // ============================================================
    // DOCTOR REGISTRATION
    // ============================================================

    public int RegisterDoctor(Doctor doctor)
    {
        ArgumentNullException.ThrowIfNull(doctor);

        if (!doctor.IsValid())
        {
            throw new ArgumentException(
                "Doctor information is invalid.",
                nameof(doctor));
        }

        if (DoctorNumberExists(doctor.DoctorNumber))
        {
            throw new InvalidOperationException(
                "Doctor number already exists.");
        }

        if (!string.IsNullOrWhiteSpace(doctor.LicenseNumber) &&
            GetByLicenseNumber(doctor.LicenseNumber) != null)
        {
            throw new InvalidOperationException(
                "Doctor license number already exists.");
        }

        if (!string.IsNullOrWhiteSpace(doctor.Email) &&
            GetByEmail(doctor.Email) != null)
        {
            throw new InvalidOperationException(
                "Doctor email address already exists.");
        }

        return Insert(doctor);
    }

    // ============================================================
    // DOCTOR LOOKUP
    // ============================================================

    public Doctor? GetByDoctorNumber(string doctorNumber)
    {
        if (string.IsNullOrWhiteSpace(doctorNumber))
            return null;

        string normalizedNumber = doctorNumber.Trim();

        return FindFirst(doctor =>
            string.Equals(
                doctor.DoctorNumber?.Trim(),
                normalizedNumber,
                StringComparison.OrdinalIgnoreCase));
    }

    public bool DoctorNumberExists(string doctorNumber)
    {
        return GetByDoctorNumber(doctorNumber) != null;
    }

    public Doctor? GetByLicenseNumber(string licenseNumber)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
            return null;

        string normalizedLicense = licenseNumber.Trim();

        return FindFirst(doctor =>
            string.Equals(
                doctor.LicenseNumber?.Trim(),
                normalizedLicense,
                StringComparison.OrdinalIgnoreCase));
    }

    public Doctor? GetByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        string normalizedEmail = email.Trim();

        return FindFirst(doctor =>
            string.Equals(
                doctor.Email?.Trim(),
                normalizedEmail,
                StringComparison.OrdinalIgnoreCase));
    }

    public bool EmailExists(string email)
    {
        return GetByEmail(email) != null;
    }

    public bool LicenseNumberExists(string licenseNumber)
    {
        return GetByLicenseNumber(licenseNumber) != null;
    }

    // ============================================================
    // DOCTOR STATUS AND AVAILABILITY
    // ============================================================

    public List<Doctor> GetActiveDoctors()
    {
        return Find(doctor => doctor.IsActive);
    }

    public List<Doctor> GetAvailableDoctors()
    {
        return Find(doctor =>
            doctor.IsActive && doctor.IsAvailable);
    }

    public bool SetDoctorAvailability(
        int doctorId,
        bool available)
    {
        if (doctorId <= 0)
            return false;

        Doctor? doctor = GetById(doctorId);

        if (doctor == null)
            return false;

        if (available && !doctor.IsActive)
            return false;

        if (doctor.IsAvailable == available)
            return true;

        doctor.SetAvailability(available);

        return Update(doctorId, doctor);
    }

    public bool DeactivateDoctor(int doctorId)
    {
        if (doctorId <= 0)
            return false;

        Doctor? doctor = GetById(doctorId);

        if (doctor == null)
            return false;

        if (!doctor.IsActive)
            return true;

        // An inactive doctor must not remain available.
        doctor.SetAvailability(false);
        doctor.Deactivate();

        return Update(doctorId, doctor);
    }

    // ============================================================
    // DEPARTMENT OPERATIONS
    // ============================================================

    public List<Doctor> GetDoctorsByDepartment(int departmentId)
    {
        if (departmentId <= 0)
            return new List<Doctor>();

        return Find(doctor =>
            doctor.DepartmentId == departmentId);
    }

    public bool ChangeDoctorDepartment(
        int doctorId,
        int departmentId,
        string departmentName)
    {
        if (doctorId <= 0 ||
            departmentId <= 0 ||
            string.IsNullOrWhiteSpace(departmentName))
        {
            return false;
        }

        Doctor? doctor = GetById(doctorId);

        if (doctor == null)
            return false;

        // Confirm that the destination department exists.
        DepartmentRepository departmentRepository =
            new DepartmentRepository();

        if (departmentRepository.GetById(departmentId) == null)
            return false;

        doctor.UpdateDepartment(
            departmentId,
            departmentName.Trim());

        return Update(doctorId, doctor);
    }

    // ============================================================
    // SPECIALIZATION FILTERING
    // ============================================================

    public List<Doctor> GetDoctorsBySpecialization(
        string specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            return new List<Doctor>();

        string normalizedSpecialization = specialization.Trim();

        return Find(doctor =>
            string.Equals(
                doctor.Specialization?.Trim(),
                normalizedSpecialization,
                StringComparison.OrdinalIgnoreCase));
    }

    // ============================================================
    // DOCTOR SEARCH
    // ============================================================

    public List<Doctor> SearchDoctors(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAll();

        string term = searchTerm.Trim();

        return Find(doctor =>
            ContainsText(doctor.FirstName, term) ||
            ContainsText(doctor.LastName, term) ||
            ContainsText(doctor.DoctorNumber, term) ||
            ContainsText(doctor.LicenseNumber, term) ||
            ContainsText(doctor.Specialization, term) ||
            ContainsText(doctor.DepartmentName, term) ||
            ContainsText(doctor.Phone, term) ||
            ContainsText(doctor.Email, term));
    }

    private static bool ContainsText(
        string? source,
        string searchTerm)
    {
        return !string.IsNullOrWhiteSpace(source) &&
               source.IndexOf(
                   searchTerm,
                   StringComparison.OrdinalIgnoreCase) >= 0;
    }

    // ============================================================
    // DOCTOR UPDATES
    // ============================================================

    public bool UpdateDoctor(Doctor doctor)
    {
        ArgumentNullException.ThrowIfNull(doctor);

        if (doctor.Id <= 0 || !doctor.IsValid())
            return false;

        Doctor? currentDoctor = GetById(doctor.Id);

        if (currentDoctor == null)
            return false;

        // Prevent duplicate doctor numbers.
        Doctor? existingDoctor =
            GetByDoctorNumber(doctor.DoctorNumber);

        if (existingDoctor != null &&
            existingDoctor.Id != doctor.Id)
        {
            throw new InvalidOperationException(
                "Doctor number is already assigned.");
        }

        // Prevent duplicate license numbers.
        if (!string.IsNullOrWhiteSpace(doctor.LicenseNumber))
        {
            Doctor? existingLicense =
                GetByLicenseNumber(doctor.LicenseNumber);

            if (existingLicense != null &&
                existingLicense.Id != doctor.Id)
            {
                throw new InvalidOperationException(
                    "Doctor license number is already assigned.");
            }
        }

        // Prevent duplicate email addresses.
        if (!string.IsNullOrWhiteSpace(doctor.Email))
        {
            Doctor? existingEmail =
                GetByEmail(doctor.Email);

            if (existingEmail != null &&
                existingEmail.Id != doctor.Id)
            {
                throw new InvalidOperationException(
                    "Doctor email address is already assigned.");
            }
        }

        return Update(doctor.Id, doctor);
    }

    // ============================================================
    // DOCTOR DELETION
    // ============================================================

    public bool DeleteDoctor(int doctorId)
    {
        if (doctorId <= 0)
            return false;

        return Delete(doctorId);
    }

    // ============================================================
    // DOCTOR STATISTICS
    // ============================================================

    public int GetDoctorCount()
    {
        return Count();
    }

    public int GetAvailableDoctorCount()
    {
        return GetAvailableDoctors().Count;
    }

    public int GetDoctorCountByDepartment(int departmentId)
    {
        return GetDoctorsByDepartment(departmentId).Count;
    }

    // ============================================================
    // CONSULTATION FEE REPORTING
    // ============================================================

    public List<Doctor> GetDoctorsWithHighestConsultationFee(
        int count)
    {
        if (count <= 0)
            return new List<Doctor>();

        return GetAll()
            .OrderByDescending(doctor => doctor.ConsultationFee)
            .Take(count)
            .ToList();
    }
}
