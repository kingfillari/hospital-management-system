
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Validators;
using Xunit;

namespace HospitalManagementSystem.Tests;

/// <summary>
/// Tests patient model data and the patient validation rules.
/// These tests use fictional data and never connect to a production database.
/// </summary>
public sealed class PatientTests
{
    private static Patient CreateValidPatient()
    {
        return new Patient
        {
            PatientNumber = "PAT-TEST-1001",
            FirstName = "Amanuel",
            LastName = "Gebre",
            Gender = "Male",
            DateOfBirth = new DateTime(1998, 5, 12),
            Phone = "0912345678",
            Email = "amanuel.test@example.com",
            Address = "Mekelle, Ethiopia",
            BloodGroup = "O+",
            EmergencyContactName = "Test Contact",
            EmergencyContactPhone = "0911111111",
            EmergencyContactRelationship = "Sibling",
            Allergies = "None reported",
            MedicalHistory = "No known history",
            Notes = "Created for automated testing",
            RegistrationDate = DateTime.Today,
            IsActive = true
        };
    }

    [Fact]
    public void NewPatient_ShouldContainPatientNumber()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal("PAT-TEST-1001", patient.PatientNumber);
    }

    [Fact]
    public void FullName_ShouldCombineFirstAndLastName()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal("Amanuel Gebre", patient.FullName);
    }

    [Fact]
    public void Age_ShouldBeNonNegativeForPastBirthDate()
    {
        Patient patient = CreateValidPatient();

        Assert.True(patient.Age >= 0);
    }

    [Fact]
    public void IsAdult_ShouldBeTrueForAdultPatient()
    {
        Patient patient = CreateValidPatient();

        Assert.True(patient.IsAdult());
    }

    [Fact]
    public void PatientCanBeMarkedInactive()
    {
        Patient patient = CreateValidPatient();

        patient.IsActive = false;

        Assert.False(patient.IsActive);
    }

    [Fact]
    public void PatientPhone_ShouldBeStoredExactly()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal("0912345678", patient.Phone);
    }

    [Fact]
    public void PatientEmail_ShouldBeStoredExactly()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal("amanuel.test@example.com", patient.Email);
    }

    [Fact]
    public void PatientBloodGroup_ShouldAcceptOPositiveAsModelData()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal("O+", patient.BloodGroup);
    }

    [Fact]
    public void PatientRegistrationDate_ShouldBeSet()
    {
        Patient patient = CreateValidPatient();

        Assert.Equal(DateTime.Today, patient.RegistrationDate.Date);
    }

    [Fact]
    public void PatientValidator_ShouldAcceptValidPatient()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();

        Assert.True(validator.IsValid(patient));
    }

    [Fact]
    public void PatientValidator_ShouldRejectMissingFirstName()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.FirstName = string.Empty;

        Assert.False(validator.IsValid(patient));
    }

    [Fact]
    public void PatientValidator_ShouldRejectMissingLastName()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.LastName = string.Empty;

        Assert.False(validator.IsValid(patient));
    }

    [Fact]
    public void PatientValidator_ShouldRejectInvalidEmail()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.Email = "not-an-email";

        Assert.False(validator.IsValid(patient));
    }

    [Fact]
    public void PatientValidator_ShouldRejectInvalidBloodGroup()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.BloodGroup = "Z+";

        Assert.False(validator.IsValid(patient));
    }

    [Fact]
    public void PatientValidator_ShouldRejectFutureDateOfBirth()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.DateOfBirth = DateTime.Today.AddDays(1);

        Assert.False(validator.IsValid(patient));
    }

    [Fact]
    public void InputValidator_ShouldRecognizeValidEmail()
    {
        Assert.True(InputValidator.IsValidEmail("person@example.com"));
    }

    [Fact]
    public void InputValidator_ShouldRejectMalformedEmail()
    {
        Assert.False(InputValidator.IsValidEmail("person.example.com"));
    }

    [Fact]
    public void InputValidator_ShouldRecognizeRequiredText()
    {
        Assert.True(InputValidator.IsRequired("Patient name"));
        Assert.False(InputValidator.IsRequired("   "));
    }

    [Fact]
    public void InputValidator_ShouldNormalizeEmail()
    {
        Assert.Equal(
            "person@example.com",
            InputValidator.NormalizeEmail("  PERSON@EXAMPLE.COM  "));
    }

    [Fact]
    public void PatientValidator_ShouldReturnErrorsForInvalidPatient()
    {
        PatientValidator validator = new();
        Patient patient = CreateValidPatient();
        patient.Phone = string.Empty;

        bool isValid = validator.IsValid(patient);
        var errors = validator.GetErrors();

        Assert.False(isValid);
        Assert.NotEmpty(errors);
    }
}
