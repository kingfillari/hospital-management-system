
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Helpers
{
    public static class MessageHelper
    {
        private const string ApplicationTitle =
            "Hospital Management System";

        public static void ShowSuccess(string message)
        {
            Show(
                message,
                "Success",
                MessageBoxIcon.Information);
        }

        public static void ShowError(string message)
        {
            Show(
                message,
                "Error",
                MessageBoxIcon.Error);
        }

        public static void ShowWarning(string message)
        {
            Show(
                message,
                "Warning",
                MessageBoxIcon.Warning);
        }

        public static void ShowInformation(string message)
        {
            Show(
                message,
                "Information",
                MessageBoxIcon.Information);
        }

        public static void Show(
            string message,
            string title,
            MessageBoxIcon icon)
        {
            if (string.IsNullOrWhiteSpace(message))
                message = "No additional information is available.";

            if (string.IsNullOrWhiteSpace(title))
                title = ApplicationTitle;

            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                icon);
        }

        public static bool Confirm(
            string message,
            string title = "Confirm Action")
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            DialogResult result = MessageBox.Show(
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return result == DialogResult.Yes;
        }

        public static bool ConfirmDeletion(string recordName)
        {
            if (string.IsNullOrWhiteSpace(recordName))
                recordName = "this record";

            return Confirm(
                $"Are you sure you want to delete {recordName}?\n\n" +
                "This action cannot be undone.",
                "Confirm Deletion");
        }

        public static bool ConfirmLogout()
        {
            return Confirm(
                "Are you sure you want to log out?",
                "Confirm Logout");
        }

        public static void ShowValidationErrors(
            IEnumerable<string> errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            List<string> validErrors = errors
                .Where(error => !string.IsNullOrWhiteSpace(error))
                .ToList();

            if (validErrors.Count == 0)
            {
                ShowSuccess("All input fields are valid.");
                return;
            }

            string message =
                "Please correct the following problems:\n\n" +
                string.Join(
                    Environment.NewLine,
                    validErrors.Select(
                        (error, index) => $"{index + 1}. {error}"));

            ShowWarning(message);
        }

        public static void ShowException(
            Exception exception,
            string operation)
        {
            ArgumentNullException.ThrowIfNull(exception);

            string operationName =
                string.IsNullOrWhiteSpace(operation)
                    ? "the requested operation"
                    : operation;

            ShowError(
                $"An error occurred while performing {operationName}.\n\n" +
                $"Details: {exception.Message}");
        }

        public static void ShowSaved(string recordType)
        {
            ShowSuccess(
                $"{recordType} has been saved successfully.");
        }

        public static void ShowUpdated(string recordType)
        {
            ShowSuccess(
                $"{recordType} has been updated successfully.");
        }

        public static void ShowDeleted(string recordType)
        {
            ShowSuccess(
                $"{recordType} has been deleted successfully.");
        }

        public static void ShowNotFound(string recordType)
        {
            ShowWarning(
                $"No {recordType} record was found.");
        }

        public static void ShowRequiredField(string fieldName)
        {
            ShowWarning(
                $"{fieldName} is required. Please enter a value.");
        }

        public static void ShowNoResults()
        {
            ShowInformation(
                "No records were found matching your search.");
        }

        public static void ShowDatabaseError(Exception exception)
        {
            ArgumentNullException.ThrowIfNull(exception);

            ShowError(
                "A database operation could not be completed.\n\n" +
                "Please try again. If the problem continues, " +
                "contact the system administrator.\n\n" +
                $"Technical details: {exception.Message}");
        }

        public static void ShowWelcome(string username)
        {
            string displayName =
                string.IsNullOrWhiteSpace(username)
                    ? "User"
                    : username.Trim();

            ShowInformation(
                $"Welcome, {displayName}!\n\n" +
                "You have successfully accessed the hospital system.");
        }

        public static void ShowAccessDenied()
        {
            ShowWarning(
                "You do not have permission to perform this action.");
        }

        public static void ShowOperationCancelled()
        {
            ShowInformation(
                "The operation was cancelled.");
        }
    }
}
