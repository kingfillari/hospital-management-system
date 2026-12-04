
using System;
using System.Collections.Generic;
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

        if (!patient.IsValid())
        {
            throw new ArgumentException(
                "Patient information is invalid.",
                nameof(patient));
        }

        if (PatientNumberExists(patient.PatientNumber))
        {
            throw new InvalidOperationException(
                "Patient number already exists.");
        }

        return Insert(patient);
    }

    // ============================================================
    // PATIENT LOOKUP
    // ============================================================

    public Patient? GetByPatientNumber(string patientNumber)
    {
        if (string.IsNullOrWhiteSpace(patientNumber))
        {
            return null;
        }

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
        {
            return null;
        }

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
        {
            return null;
        }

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
        return Find(patient => patient.IsActive);
    }

    public List<Patient> GetInactivePatients()
    {
        return Find(patient => !patient.IsActive);
    }

    public bool DeactivatePatient(int patientId)
    {
        if (patientId <= 0)
        {
            return false;
        }

        Patient? patient = GetById(patientId);

        if (patient == null || !patient.IsActive)
        {
            return false;
        }

        patient.Deactivate();

        return Update(patientId, patient);
    }

    public bool ActivatePatient(int patientId)
    {
        if (patientId <= 0)
        {
            return false;
        }

        Patient? patient = GetById(patientId);

        if (patient == null || patient.IsActive)
        {
            return false;
        }

        patient.Activate();

        return Update(patientId, patient);
    }

    // ============================================================
    // PATIENT SEARCH
    // ============================================================

    public List<Patient> SearchPatients(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAll();
        }

        string term = searchTerm.Trim();

        return Find(patient =>
            ContainsText(patient.FirstName, term) ||
            ContainsText(patient.LastName, term) ||
            ContainsText(patient.PatientNumber, term) ||
            ContainsText(patient.Phone, term) ||
            ContainsText(patient.Email, term));
    }

    private static bool ContainsText(
        string? source,
        string searchTerm)
    {
        return !string.IsNullOrEmpty(source) &&
               source.IndexOf(
                   searchTerm,
                   StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public List<Patient> GetPatientsByGender(string gender)
    {
        if (string.IsNullOrWhiteSpace(gender))
        {
            return new List<Patient>();
        }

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
        {
            return new List<Patient>();
        }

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

        if (patient.Id <= 0 || !patient.IsValid())
        {
            return false;
        }

        // Confirm that the patient exists.
        Patient? currentPatient = GetById(patient.Id);

        if (currentPatient == null)
        {
            return false;
        }

        // Prevent another patient from using the same number.
        Patient? existingPatient =
            GetByPatientNumber(patient.PatientNumber);

        if (existingPatient != null &&
            existingPatient.Id != patient.Id)
        {
            throw new InvalidOperationException(
                "Patient number belongs to another patient.");
        }

        return Update(patient.Id, patient);
    }

    // ============================================================
    // PATIENT DELETION
    // ============================================================

    public bool DeletePatient(int patientId)
    {
        if (patientId <= 0)
        {
            return false;
        }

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

    // ============================================================
    // PATIENT REGISTRATION DATE FILTERS
    // ============================================================

    public List<Patient> GetPatientsRegisteredToday()
    {
        DateTime today = DateTime.Today;

        return Find(patient =>
            patient.RegistrationDate.Date == today);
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
        {
            DateTime registrationDate =
                patient.RegistrationDate.Date;

            return registrationDate >= start &&
                   registrationDate <= end;
        });
    }
}
