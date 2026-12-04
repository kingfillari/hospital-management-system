
using HospitalManagementSystem.Helpers;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Validators;
using Xunit;

namespace HospitalManagementSystem.Tests;

/// <summary>
/// Unit tests for doctor profile data and doctor validation.
/// The tests use fictional doctor records.
/// </summary>
public sealed class DoctorTests
{
    private static Doctor CreateValidDoctor()
    {
        return new Doctor
        {
            DoctorNumber = "DOC-TEST-1001",
            FirstName = "Hanna",
            LastName = "Mekonnen",
            Specialization = "Pediatrics",
            Qualification = "MD",
            LicenseNumber = "TEST-LICENSE-1001",
            Phone = "0912345678",
            Email = "hanna.test@example.com",
            DepartmentId = 1,
            DepartmentName = "Pediatrics",
            Gender = "Female",
            JoiningDate = new DateTime(2024, 1, 10),
            IsAvailable = true,
            IsActive = true,
            ConsultationFee = 250m,
            Biography = "Fictional doctor used by automated tests.",
            WorkingDays = "Monday,Tuesday,Wednesday",
            WorkingHours = "08:00-16:00"
        };
    }

    [Fact]
    public void Doctor_ShouldHaveUniqueBusinessNumber()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal("DOC-TEST-1001", doctor.DoctorNumber);
    }

    [Fact]
    public void DoctorFullName_ShouldCombineNames()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal("Hanna Mekonnen", doctor.FullName);
    }

    [Fact]
    public void Doctor_ShouldStoreSpecialization()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal("Pediatrics", doctor.Specialization);
    }

    [Fact]
    public void Doctor_ShouldBeActiveByDefaultWhenSet()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.True(doctor.IsActive);
    }

    [Fact]
    public void DoctorAvailability_CanBeChanged()
    {
        Doctor doctor = CreateValidDoctor();

        doctor.IsAvailable = false;

        Assert.False(doctor.IsAvailable);
    }

    [Fact]
    public void DoctorConsultationFee_ShouldBeNonNegative()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.True(doctor.ConsultationFee >= 0);
    }

    [Fact]
    public void Doctor_ShouldBelongToDepartment()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal(1, doctor.DepartmentId);
        Assert.Equal("Pediatrics", doctor.DepartmentName);
    }

    [Fact]
    public void Doctor_ShouldStoreQualification()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal("MD", doctor.Qualification);
    }

    [Fact]
    public void Doctor_ShouldStoreWorkingSchedule()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Contains("Monday", doctor.WorkingDays);
        Assert.Equal("08:00-16:00", doctor.WorkingHours);
    }

    [Fact]
    public void DoctorValidator_ShouldAcceptValidDoctor()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();

        Assert.True(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldRejectMissingFirstName()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.FirstName = string.Empty;

        Assert.False(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldRejectMissingSpecialization()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.Specialization = string.Empty;

        Assert.False(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldRejectInvalidEmail()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.Email = "invalid-email";

        Assert.False(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldRejectNegativeConsultationFee()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.ConsultationFee = -1m;

        Assert.False(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldRejectMissingDepartment()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.DepartmentId = 0;

        Assert.False(validator.IsValid(doctor));
    }

    [Fact]
    public void DoctorValidator_ShouldReturnErrorsForInvalidDoctor()
    {
        DoctorValidator validator = new();
        Doctor doctor = CreateValidDoctor();
        doctor.LastName = string.Empty;

        bool isValid = validator.IsValid(doctor);
        var errors = validator.GetErrors();

        Assert.False(isValid);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void InputValidator_ShouldAcceptValidPhone()
    {
        Assert.True(InputValidator.IsValidPhone("0912345678"));
    }

    [Fact]
    public void InputValidator_ShouldRejectAlphabeticPhone()
    {
        Assert.False(InputValidator.IsValidPhone("phone-number"));
    }

    [Fact]
    public void DoctorJoiningDate_ShouldBeRetained()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal(new DateTime(2024, 1, 10), doctor.JoiningDate);
    }

    [Fact]
    public void DoctorLicenseNumber_ShouldBeRetained()
    {
        Doctor doctor = CreateValidDoctor();

        Assert.Equal("TEST-LICENSE-1001", doctor.LicenseNumber);
    }

    [Fact]
    public void DoctorCanBeDeactivated()
    {
        Doctor doctor = CreateValidDoctor();

        doctor.IsActive = false;

        Assert.False(doctor.IsActive);
    }
}
