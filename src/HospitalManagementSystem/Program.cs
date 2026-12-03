
using System;
using System.Windows.Forms;
using HospitalManagementSystem.Forms;

namespace HospitalManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// Main entry point for the Hospital Management System.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                // Initialize Windows Forms application settings.
                ApplicationConfiguration.Initialize();

                // Start the application with the login screen.
                Application.Run(new LoginForm());
            }
            catch (Exception exception)
            {
                // Display an error if the application cannot start.
                MessageBox.Show(
                    "The Hospital Management System could not start.\n\n" +
                    "Error: " + exception.Message,
                    "Application Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
