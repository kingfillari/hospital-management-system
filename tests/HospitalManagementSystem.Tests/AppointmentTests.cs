
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Validators;
using Xunit;

namespace HospitalManagementSystem.Tests;

/// <summary>
/// Tests appointment model fields, scheduling values, and validation rules.
/// No real patient or doctor data is used.
/// </summary>
public sealed class AppointmentTests
{
    private static Appointment CreateValidAppointment()
    {
        return new Appointment
        {
            AppointmentNumber = "APT-TEST-1001",
            PatientId = 1,
            PatientName = "Test Patient",
            DoctorId = 1,
            DoctorName = "Test Doctor",
            DepartmentId = 1,
            DepartmentName = "General Medicine",
            AppointmentDate = DateTime.Today.AddDays(3),
            AppointmentTime = new TimeSpan(9, 30, 0),
            Reason = "General consultation",
            Status = "Scheduled",
            Notes = "Created for automated testing",
            CreatedAt = DateTime.Now,
            CreatedByUserId = 1
        };
    }

    [Fact]
    public void Appointment_ShouldHaveAppointmentNumber()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal("APT-TEST-1001", appointment.AppointmentNumber);
    }

    [Fact]
    public void Appointment_ShouldReferencePatient()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal(1, appointment.PatientId);
        Assert.Equal("Test Patient", appointment.PatientName);
    }

    [Fact]
    public void Appointment_ShouldReferenceDoctor()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal(1, appointment.DoctorId);
        Assert.Equal("Test Doctor", appointment.DoctorName);
    }

    [Fact]
    public void Appointment_ShouldHaveScheduledStatus()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal("Scheduled", appointment.Status);
    }

    [Fact]
    public void Appointment_ShouldStoreAppointmentTime()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal(
            new TimeSpan(9, 30, 0),
            appointment.AppointmentTime);
    }

    [Fact]
    public void ScheduledDateTime_ShouldCombineDateAndTime()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal(
            appointment.AppointmentDate.Date.Add(appointment.AppointmentTime),
            appointment.ScheduledDateTime);
    }

    [Fact]
    public void FutureAppointment_ShouldBeUpcoming()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.True(appointment.IsUpcoming());
    }

    [Fact]
    public void Appointment_ShouldStoreReason()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal("General consultation", appointment.Reason);
    }

    [Fact]
    public void AppointmentValidator_ShouldAcceptValidAppointment()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();

        Assert.True(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldRejectMissingPatient()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.PatientId = 0;

        Assert.False(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldRejectMissingDoctor()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.DoctorId = 0;

        Assert.False(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldRejectMissingReason()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.Reason = string.Empty;

        Assert.False(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldRejectInvalidStatus()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.Status = "Unknown";

        Assert.False(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldRejectPastAppointment()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.AppointmentDate = DateTime.Today.AddDays(-2);

        Assert.False(validator.IsValid(appointment));
    }

    [Fact]
    public void AppointmentValidator_ShouldReturnErrorsForInvalidAppointment()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();
        appointment.DepartmentId = 0;

        bool isValid = validator.IsValid(appointment);
        var errors = validator.GetErrors();

        Assert.False(isValid);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void AppointmentCanBeCancelledWhenScheduled()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();

        Assert.True(validator.CanBeCancelled(appointment));
    }

    [Fact]
    public void AppointmentCanBeCompletedWhenScheduled()
    {
        AppointmentValidator validator = new();
        Appointment appointment = CreateValidAppointment();

        // Completion should be tested with an appointment whose date has passed.
        appointment.AppointmentDate = DateTime.Today.AddDays(-1);

        Assert.True(validator.CanBeCompleted(appointment));
    }

    [Fact]
    public void CompletedAppointment_ShouldNotBeUpcomingAfterDatePasses()
    {
        Appointment appointment = CreateValidAppointment();
        appointment.AppointmentDate = DateTime.Today.AddDays(-1);
        appointment.Status = "Completed";

        Assert.False(appointment.IsUpcoming());
    }

    [Fact]
    public void AppointmentDepartment_ShouldBeRetained()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.Equal("General Medicine", appointment.DepartmentName);
    }

    [Fact]
    public void AppointmentTime_ShouldNotBeNegative()
    {
        Appointment appointment = CreateValidAppointment();

        Assert.True(appointment.AppointmentTime >= TimeSpan.Zero);
    }
}
