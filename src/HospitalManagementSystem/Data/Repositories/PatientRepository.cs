
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories;

public class PatientRepository : JsonRepository<Patient>
{
    public PatientRepository() : base("Patients")
    {
    }

    // ============================================================
    // PATIENT REGISTRATION
    // ============================================================

    public int RegisterPatient(Patient patient)
    {
        ArgumentNullException.ThrowIfNull(patient);

        NormalizePatient(patient);
        ValidatePatient(patient);

        if (PatientNumberExists(patient.PatientNumber))
        {
            throw new InvalidOperationException(
                "Patient number already exists.");
        }

        patient.RegistrationDate = DateTime.Now;
        patient.UpdatedAt = null;
        patient.IsActive = true;

        return Insert(patient);
    }

    // ============================================================
    // PATIENT LOOKUP
    // ============================================================

    public Patient? GetByPatientNumber(string patientNumber)
    {
        if (string.IsNullOrWhiteSpace(patientNumber))
            return null;

        string normalizedNumber = patientNumber.Trim();

        return FindFirst(patient =>
            string.Equals(
                patient.PatientNumber?.Trim(),
                normalizedNumber,
                StringComparison.OrdinalIgnoreCase));
    }

    public bool PatientNumberExists(string patientNumber)
    {
        return GetByPatientNumber(patientNumber) != null;
    }

    public Patient? GetByPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        string normalizedPhone = phone.Trim();

        return FindFirst(patient =>
            string.Equals(
                patient.Phone?.Trim(),
                normalizedPhone,
                StringComparison.Ordinal));
    }

    public Patient? GetByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        string normalizedEmail = email.Trim();

        return FindFirst(patient =>
            string.Equals(
                patient.Email?.Trim(),
                normalizedEmail,
                StringComparison.OrdinalIgnoreCase));
    }

    // ============================================================
    // PATIENT STATUS
    // ============================================================

    public List<Patient> GetActivePatients()
    {
        return Find(patient => patient.IsActive)
            .OrderBy(patient => patient.FirstName)
            .ThenBy(patient => patient.LastName)
            .ToList();
    }

    public List<Patient> GetInactivePatients()
    {
        return Find(patient => !patient.IsActive)
            .OrderBy(patient => patient.FirstName)
            .ThenBy(patient => patient.LastName)
            .ToList();
    }

    public bool DeactivatePatient(int patientId)
    {
        if (patientId <= 0)
            return false;

        Patient? patient = GetById(patientId);

        if (patient == null)
            return false;

        if (!patient.IsActive)
            return true;

        patient.Deactivate();

        return Update(patientId, patient);
    }

    public bool ActivatePatient(int patientId)
    {
        if (patientId <= 0)
            return false;

        Patient? patient = GetById(patientId);

        if (patient == null)
            return false;

        if (patient.IsActive)
            return true;

        patient.Activate();

        return Update(patientId, patient);
    }

    // ============================================================
    // PATIENT SEARCH
    // ============================================================

    public List<Patient> SearchPatients(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAll();

        string term = searchTerm.Trim();

        return Find(patient =>
            ContainsText(patient.FirstName, term) ||
            ContainsText(patient.LastName, term) ||
            ContainsText(patient.FullName, term) ||
            ContainsText(patient.PatientNumber, term) ||
            ContainsText(patient.Phone, term) ||
            ContainsText(patient.Email, term) ||
            ContainsText(patient.Address, term) ||
            ContainsText(patient.Gender, term) ||
            ContainsText(patient.BloodGroup, term) ||
            ContainsText(patient.EmergencyContactName, term));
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
    // PATIENT FILTERING
    // ============================================================

    public List<Patient> GetPatientsByGender(string gender)
    {
        if (string.IsNullOrWhiteSpace(gender))
            return new List<Patient>();

        string normalizedGender = gender.Trim();

        return Find(patient =>
            string.Equals(
                patient.Gender?.Trim(),
                normalizedGender,
                StringComparison.OrdinalIgnoreCase));
    }

    public List<Patient> GetPatientsByBloodGroup(string bloodGroup)
    {
        if (string.IsNullOrWhiteSpace(bloodGroup))
            return new List<Patient>();

        string normalizedBloodGroup = bloodGroup.Trim();

        return Find(patient =>
            string.Equals(
                patient.BloodGroup?.Trim(),
                normalizedBloodGroup,
                StringComparison.OrdinalIgnoreCase));
    }

    // ============================================================
    // PATIENT UPDATES
    // ============================================================

    public bool UpdatePatient(Patient patient)
    {
        ArgumentNullException.ThrowIfNull(patient);

        if (patient.Id <= 0)
            return false;

        Patient? currentPatient = GetById(patient.Id);

        if (currentPatient == null)
            return false;

        NormalizePatient(patient);

        if (!IsPatientValid(patient))
            return false;

        Patient? existingPatient =
            GetByPatientNumber(patient.PatientNumber);

        if (existingPatient != null &&
            existingPatient.Id != patient.Id)
        {
            throw new InvalidOperationException(
                "Patient number belongs to another patient.");
        }

        patient.UpdatedAt = DateTime.Now;

        return Update(patient.Id, patient);
    }

    // ============================================================
    // PATIENT VALIDATION
    // ============================================================

    private static void ValidatePatient(Patient patient)
    {
        if (!IsPatientValid(patient, out List<ValidationResult> errors))
        {
            string errorMessage = string.Join(
                Environment.NewLine,
                errors.Select(error => error.ErrorMessage));

            throw new ArgumentException(
                $"Patient information is invalid:{Environment.NewLine}{errorMessage}",
                nameof(patient));
        }
    }

    private static bool IsPatientValid(Patient patient)
    {
        return IsPatientValid(patient, out _);
    }

    private static bool IsPatientValid(
        Patient patient,
        out List<ValidationResult> errors)
    {
        errors = new List<ValidationResult>();

        if (!patient.IsValid())
        {
            errors.Add(new ValidationResult(
                "Required patient information is missing or the date of birth is invalid."));
        }

        ValidationContext context = new(patient);

        bool annotationsValid = Validator.TryValidateObject(
            patient,
            context,
            errors,
            validateAllProperties: true);

        return patient.IsValid() && annotationsValid;
    }

    private static void NormalizePatient(Patient patient)
    {
        patient.PatientNumber = patient.PatientNumber?.Trim()
            ?? string.Empty;

        patient.FirstName = patient.FirstName?.Trim()
            ?? string.Empty;

        patient.LastName = patient.LastName?.Trim()
            ?? string.Empty;

        patient.Gender = patient.Gender?.Trim()
            ?? string.Empty;

        patient.Phone = patient.Phone?.Trim()
            ?? string.Empty;

        patient.Email = patient.Email?.Trim()
            ?? string.Empty;

        patient.Address = patient.Address?.Trim()
            ?? string.Empty;

        patient.BloodGroup = patient.BloodGroup?.Trim()
            ?? string.Empty;

        patient.EmergencyContactName =
            patient.EmergencyContactName?.Trim();

        patient.EmergencyContactPhone =
            patient.EmergencyContactPhone?.Trim();

        patient.EmergencyContactRelationship =
            patient.EmergencyContactRelationship?.Trim();

        patient.Allergies = patient.Allergies?.Trim();
        patient.MedicalHistory = patient.MedicalHistory?.Trim();
        patient.Notes = patient.Notes?.Trim();
    }

    // ============================================================
    // PATIENT DELETION
    // ============================================================

    public bool DeletePatient(int patientId)
    {
        if (patientId <= 0)
            return false;

        return Delete(patientId);
    }

    // ============================================================
    // PATIENT STATISTICS
    // ============================================================

    public int GetPatientCount()
    {
        return Count();
    }

    public int GetActivePatientCount()
    {
        return GetActivePatients().Count;
    }

    public int GetInactivePatientCount()
    {
        return GetInactivePatients().Count;
    }

    // ============================================================
    // PATIENT REGISTRATION DATE FILTERS
    // ============================================================

    public List<Patient> GetPatientsRegisteredToday()
    {
        DateTime today = DateTime.Today;

        return Find(patient =>
                patient.RegistrationDate.Date == today)
            .OrderByDescending(patient => patient.RegistrationDate)
            .ToList();
    }

    public List<Patient> GetPatientsRegisteredBetween(
        DateTime startDate,
        DateTime endDate)
    {
        DateTime start = startDate.Date;
        DateTime end = endDate.Date;

        if (end < start)
        {
            throw new ArgumentException(
                "End date cannot be earlier than start date.",
                nameof(endDate));
        }

        return Find(patient =>
                patient.RegistrationDate.Date >= start &&
                patient.RegistrationDate.Date <= end)
            .OrderByDescending(patient => patient.RegistrationDate)
            .ToList();
    }
}
