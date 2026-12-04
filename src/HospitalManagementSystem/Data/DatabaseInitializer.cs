
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace HospitalManagementSystem.Data;

public static class DatabaseInitializer
{
    private const string DatabaseName =
        "HospitalManagementSystem";

    private const int CurrentSchemaVersion = 1;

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

    private static readonly string[] RequiredColumns =
    {
        "Id",
        "Data",
        "CreatedAt",
        "UpdatedAt"
    };

    /// <summary>
    /// Creates and validates the hospital database schema.
    /// All initialization operations run in one transaction.
    /// </summary>
    public static void Initialize()
    {
        try
        {
            using var connection =
                DatabaseConnection.GetConnection();

            using var transaction =
                connection.BeginTransaction();

            int existingVersion =
                GetSchemaVersion(connection, transaction);

            if (existingVersion > CurrentSchemaVersion)
            {
                throw new InvalidOperationException(
                    $"Database schema version {existingVersion} " +
                    $"is newer than the supported version " +
                    $"{CurrentSchemaVersion}.");
            }

            CreateDatabaseMetadata(connection, transaction);

            foreach (string tableName in TableNames)
            {
                CreateTable(
                    connection,
                    transaction,
                    tableName);
            }

            CreateIndexes(connection, transaction);

            SetSchemaVersion(
                connection,
                transaction,
                CurrentSchemaVersion);

            ValidateSchema(connection, transaction);

            transaction.Commit();

            DatabaseConnection.TestConnection();

            if (!IsDatabaseAvailable())
            {
                throw new InvalidOperationException(
                    "Database initialization completed, " +
                    "but database validation failed.");
            }
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                "Hospital database initialization failed.",
                exception);
        }
    }

    /// <summary>
    /// Creates database metadata and records its initial version.
    /// </summary>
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

        command.Parameters.Clear();

        command.CommandText = @"
            INSERT INTO DatabaseMetadata
                (DatabaseName, SchemaVersion, CreatedAt)
            SELECT
                @databaseName,
                @schemaVersion,
                @createdAt
            WHERE NOT EXISTS
            (
                SELECT 1 FROM DatabaseMetadata
                WHERE DatabaseName = @databaseName
            );";

        command.Parameters.AddWithValue(
            "@databaseName",
            DatabaseName);

        command.Parameters.AddWithValue(
            "@schemaVersion",
            CurrentSchemaVersion);

        command.Parameters.AddWithValue(
            "@createdAt",
            DateTime.UtcNow.ToString("O"));

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Creates a JSON-backed repository table.
    /// </summary>
    private static void CreateTable(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string tableName)
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = $@"
            CREATE TABLE IF NOT EXISTS ""{tableName}""
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Data TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
                    DEFAULT (
                        strftime('%Y-%m-%dT%H:%M:%fZ', 'now')
                    ),
                UpdatedAt TEXT
            );";

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Creates indexes used by common database operations.
    /// </summary>
    private static void CreateIndexes(
        SqliteConnection connection,
        SqliteTransaction transaction)
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = @"
            CREATE INDEX IF NOT EXISTS
                IX_Users_CreatedAt
            ON Users(CreatedAt);

            CREATE INDEX IF NOT EXISTS
                IX_Patients_CreatedAt
            ON Patients(CreatedAt);

            CREATE INDEX IF NOT EXISTS
                IX_Doctors_CreatedAt
            ON Doctors(CreatedAt);

            CREATE INDEX IF NOT EXISTS
                IX_Departments_CreatedAt
            ON Departments(CreatedAt);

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

    /// <summary>
    /// Reads the SQLite schema version.
    /// </summary>
    private static int GetSchemaVersion(
        SqliteConnection connection,
        SqliteTransaction transaction)
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version;";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>
    /// Updates the SQLite schema version.
    /// </summary>
    private static void SetSchemaVersion(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int version)
    {
        if (version < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(version));
        }

        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText =
            $"PRAGMA user_version = {version};";

        command.ExecuteNonQuery();

        command.CommandText = @"
            UPDATE DatabaseMetadata
            SET SchemaVersion = @version
            WHERE DatabaseName = @databaseName;";

        command.Parameters.AddWithValue(
            "@version",
            version);

        command.Parameters.AddWithValue(
            "@databaseName",
            DatabaseName);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Checks that every required table and column exists.
    /// </summary>
    private static void ValidateSchema(
        SqliteConnection connection,
        SqliteTransaction transaction)
    {
        var tablesToValidate =
            new List<string>(TableNames)
            {
                "DatabaseMetadata"
            };

        foreach (string tableName in tablesToValidate)
        {
            var existingColumns =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText =
                $"PRAGMA table_info(\"{tableName}\");";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                existingColumns.Add(reader.GetString(1));
            }

            reader.Close();

            if (existingColumns.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Required table '{tableName}' does not exist.");
            }

            if (tableName == "DatabaseMetadata")
            {
                string[] metadataColumns =
                {
                    "Id",
                    "DatabaseName",
                    "SchemaVersion",
                    "CreatedAt"
                };

                foreach (string column in metadataColumns)
                {
                    if (!existingColumns.Contains(column))
                    {
                        throw new InvalidOperationException(
                            $"Missing column '{column}' " +
                            $"in table '{tableName}'.");
                    }
                }
            }
            else
            {
                foreach (string column in RequiredColumns)
                {
                    if (!existingColumns.Contains(column))
                    {
                        throw new InvalidOperationException(
                            $"Missing column '{column}' " +
                            $"in table '{tableName}'.");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Checks whether the hospital database is available.
    /// </summary>
    public static bool IsDatabaseAvailable()
    {
        try
        {
            using var connection =
                DatabaseConnection.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText = "PRAGMA integrity_check;";

            string? integrityResult =
                command.ExecuteScalar()?.ToString();

            if (!string.Equals(
                integrityResult,
                "ok",
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            command.CommandText = @"
                SELECT COUNT(*)
                FROM sqlite_master
                WHERE type = 'table'
                AND name = @tableName;";

            foreach (string tableName in TableNames)
            {
                command.Parameters.Clear();

                command.Parameters.AddWithValue(
                    "@tableName",
                    tableName);

                int count = Convert.ToInt32(
                    command.ExecuteScalar());

                if (count != 1)
                {
                    return false;
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Deletes all repository records only when explicitly confirmed.
    /// This operation cannot be undone.
    /// </summary>
    public static void ResetDatabase(bool confirm = false)
    {
        if (!confirm)
        {
            throw new InvalidOperationException(
                "Database reset was not confirmed. " +
                "Pass true only when you intentionally want " +
                "to delete all hospital records.");
        }

        using var connection =
            DatabaseConnection.GetConnection();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            foreach (string tableName in TableNames)
            {
                using var command = connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText =
                    $"DELETE FROM \"{tableName}\";";

                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Returns the current database version.
    /// </summary>
    public static int GetCurrentSchemaVersion()
    {
        using var connection =
            DatabaseConnection.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = "PRAGMA user_version;";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>
    /// Returns database information for diagnostics.
    /// </summary>
    public static string GetDatabaseInformation()
    {
        return
            "Database: " + DatabaseName +
            Environment.NewLine +
            "Location: " + DatabaseConnection.DatabasePath +
            Environment.NewLine +
            "Schema Version: " + GetCurrentSchemaVersion() +
            Environment.NewLine +
            "SQLite Version: " + GetSqliteVersion() +
            Environment.NewLine +
            "Available: " + IsDatabaseAvailable();
    }

    private static string GetSqliteVersion()
    {
        using var connection =
            DatabaseConnection.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = "SELECT sqlite_version();";

        return command.ExecuteScalar()?.ToString() ?? "Unknown";
    }
}
