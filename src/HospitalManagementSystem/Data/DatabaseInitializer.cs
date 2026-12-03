
using System;
using Microsoft.Data.Sqlite;

namespace HospitalManagementSystem.Data
{
    public static class DatabaseInitializer
    {
        private static readonly string[] TableNames =
        {
            "Users",
            "Patients",
            "Doctors",
            "Departments",
            "Appointments",
            "Admissions",
            "Bills",
            "Payments"
        };

        public static void Initialize()
        {
            try
            {
                using var connection =
                    DatabaseConnection.GetConnection();

                using var transaction =
                    connection.BeginTransaction();

                CreateDatabaseMetadata(connection, transaction);

                foreach (string tableName in TableNames)
                {
                    CreateTable(
                        connection,
                        transaction,
                        tableName);
                }

                CreateIndexes(connection, transaction);

                transaction.Commit();

                DatabaseConnection.TestConnection();
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    "Hospital database initialization failed.",
                    exception);
            }
        }

        private static void CreateDatabaseMetadata(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS DatabaseMetadata
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DatabaseName TEXT NOT NULL,
                    SchemaVersion INTEGER NOT NULL,
                    CreatedAt TEXT NOT NULL
                );";

            command.ExecuteNonQuery();

            command.CommandText = @"
                INSERT INTO DatabaseMetadata
                    (DatabaseName, SchemaVersion, CreatedAt)
                SELECT
                    'HospitalManagementSystem',
                    1,
                    @createdAt
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM DatabaseMetadata
                );";

            command.Parameters.AddWithValue(
                "@createdAt",
                DateTime.UtcNow.ToString("O"));

            command.ExecuteNonQuery();
        }

        private static void CreateTable(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string tableName)
        {
            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = $@"
                CREATE TABLE IF NOT EXISTS [{tableName}]
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Data TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                        DEFAULT CURRENT_TIMESTAMP,
                    UpdatedAt TEXT
                );";

            command.ExecuteNonQuery();
        }

        private static void CreateIndexes(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = @"
                CREATE INDEX IF NOT EXISTS
                    IX_Patients_CreatedAt
                ON Patients(CreatedAt);

                CREATE INDEX IF NOT EXISTS
                    IX_Doctors_CreatedAt
                ON Doctors(CreatedAt);

                CREATE INDEX IF NOT EXISTS
                    IX_Appointments_CreatedAt
                ON Appointments(CreatedAt);

                CREATE INDEX IF NOT EXISTS
                    IX_Admissions_CreatedAt
                ON Admissions(CreatedAt);

                CREATE INDEX IF NOT EXISTS
                    IX_Bills_CreatedAt
                ON Bills(CreatedAt);

                CREATE INDEX IF NOT EXISTS
                    IX_Payments_CreatedAt
                ON Payments(CreatedAt);";

            command.ExecuteNonQuery();
        }

        public static bool IsDatabaseAvailable()
        {
            try
            {
                using var connection =
                    DatabaseConnection.GetConnection();

                using var command = connection.CreateCommand();

                command.CommandText =
                    "SELECT COUNT(*) FROM sqlite_master " +
                    "WHERE type = 'table';";

                return Convert.ToInt32(
                    command.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        public static void ResetDatabase()
        {
            using var connection =
                DatabaseConnection.GetConnection();

            using var transaction =
                connection.BeginTransaction();

            foreach (string tableName in TableNames)
            {
                using var command = connection.CreateCommand();

                command.Transaction = transaction;
                command.CommandText =
                    $"DELETE FROM [{tableName}];";

                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public static string GetDatabaseInformation()
        {
            return
                "Database: HospitalManagementSystem" +
                Environment.NewLine +
                "Location: " +
                DatabaseConnection.DatabasePath +
                Environment.NewLine +
                "Available: " +
                IsDatabaseAvailable();
        }
    }
}
