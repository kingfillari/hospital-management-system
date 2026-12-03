
using System;
using System.Windows.Forms;
using HospitalManagementSystem.Forms;

namespace HospitalManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// Main entry point of the Hospital Management System.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Initialize Windows Forms application configuration.
            ApplicationConfiguration.Initialize();

            // Configure application-wide visual settings.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Set application exception handling.
            Application.SetUnhandledExceptionMode(
                UnhandledExceptionMode.CatchException
            );

            // Handle exceptions from the Windows Forms UI thread.
            Application.ThreadException +=
                Application_ThreadException;

            // Handle non-UI exceptions.
            AppDomain.CurrentDomain.UnhandledException +=
                CurrentDomain_UnhandledException;

            // Start the application with the login screen.
            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The Hospital Management System encountered an unexpected error.\n\n"
                    + ex.Message,
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Handles exceptions raised by Windows Forms controls.
        /// </summary>
        private static void Application_ThreadException(
            object sender,
            ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                "An unexpected application error occurred.\n\n"
                + e.Exception.Message,
                "Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        /// <summary>
        /// Handles unhandled exceptions from application threads.
        /// </summary>
        private static void CurrentDomain_UnhandledException(
            object sender,
            UnhandledExceptionEventArgs e)
        {
            string errorMessage = e.ExceptionObject is Exception exception
                ? exception.ToString()
                : e.ExceptionObject?.ToString() ?? "Unknown error.";

            MessageBox.Show(
                "A critical application error occurred.\n\n"
                + errorMessage,
                "Critical System Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
