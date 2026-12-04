
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace HospitalManagementSystem.Data;

public static class DatabaseConnection
{
    private static readonly string DatabaseFolder =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "HospitalManagementSystem");

    public static string DatabasePath =>
        Path.Combine(DatabaseFolder, "hospital.db");

    public static string ConnectionString
    {
        get
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                ForeignKeys = true
            };

            return builder.ToString();
        }
    }

    public static SqliteConnection GetConnection()
    {
        Directory.CreateDirectory(DatabaseFolder);

        var connection = new SqliteConnection(ConnectionString);

        try
        {
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = "PRAGMA foreign_keys = ON;";

            command.ExecuteNonQuery();

            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public static void TestConnection()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT SQLITE_VERSION();";

        string? version = command.ExecuteScalar()?.ToString();

        if (string.IsNullOrWhiteSpace(version))
        {
            throw new InvalidOperationException(
                "SQLite connection test failed.");
        }
    }

    // Executes multiple database operations in one transaction.
    // All changes are committed together or rolled back together.
    public static TResult ExecuteInTransaction<TResult>(
        Func<SqliteConnection, SqliteTransaction, TResult> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        using var connection = GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            TResult result = operation(connection, transaction);

            transaction.Commit();

            return result;
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Preserve the original exception.
            }

            throw;
        }
    }

    // Convenience overload for operations that do not return a value.
    public static void ExecuteInTransaction(
        Action<SqliteConnection, SqliteTransaction> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        ExecuteInTransaction((connection, transaction) =>
        {
            operation(connection, transaction);

            return true;
        });
    }
}

public abstract class JsonRepository<T> where T : class
{
    private readonly string tableName;

    private readonly JsonSerializerOptions jsonOptions;

    private static readonly Regex ValidTableName = new(
        @"^[A-Za-z_][A-Za-z0-9_]*$",
        RegexOptions.Compiled);

    protected JsonRepository(string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName))
        {
            throw new ArgumentException(
                "Table name is required.",
                nameof(tableName));
        }

        if (!ValidTableName.IsMatch(tableName))
        {
            throw new ArgumentException(
                "Table name contains invalid characters.",
                nameof(tableName));
        }

        this.tableName = tableName;

        jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };

        ValidateIdProperty();
    }

    protected string TableName => tableName;

    private static PropertyInfo? GetIdProperty()
    {
        return typeof(T).GetProperty(
            "Id",
            BindingFlags.Public | BindingFlags.Instance);
    }

    private static void ValidateIdProperty()
    {
        PropertyInfo? property = GetIdProperty();

        if (property == null)
        {
            throw new InvalidOperationException(
                $"{typeof(T).Name} must contain a public Id property.");
        }

        Type propertyType =
            Nullable.GetUnderlyingType(property.PropertyType)
            ?? property.PropertyType;

        if (propertyType != typeof(int) || !property.CanWrite)
        {
            throw new InvalidOperationException(
                $"{typeof(T).Name}.Id must be a writable integer property.");
        }
    }

    private static int GetEntityId(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        PropertyInfo property = GetIdProperty()!;

        return Convert.ToInt32(property.GetValue(entity));
    }

    private static void SetEntityId(T entity, int id)
    {
        ArgumentNullException.ThrowIfNull(entity);

        PropertyInfo property = GetIdProperty()!;

        property.SetValue(entity, id);
    }

    private string QuotedTableName => $"\"{tableName}\"";

    // Standard insert using its own connection and transaction.
    public virtual int Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var connection = DatabaseConnection.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            int id = Insert(connection, transaction, entity);

            transaction.Commit();

            return id;
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Preserve the original exception.
            }

            throw;
        }
    }

    // Transaction-aware insert.
    public int Insert(
        SqliteConnection connection,
        SqliteTransaction transaction,
        T entity)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(entity);

        ValidateTransaction(connection, transaction);

        string initialJson = JsonSerializer.Serialize(
            entity,
            jsonOptions);

        using var insertCommand = connection.CreateCommand();

        insertCommand.Transaction = transaction;

        insertCommand.CommandText =
            $"INSERT INTO {QuotedTableName} (Data) " +
            "VALUES (@data); " +
            "SELECT last_insert_rowid();";

        insertCommand.Parameters.AddWithValue(
            "@data",
            initialJson);

        object? result = insertCommand.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            throw new InvalidOperationException(
                "Failed to generate a database record ID.");
        }

        int id = Convert.ToInt32(result);

        if (id <= 0)
        {
            throw new InvalidOperationException(
                "SQLite generated an invalid record ID.");
        }

        SetEntityId(entity, id);

        string updatedJson = JsonSerializer.Serialize(
            entity,
            jsonOptions);

        using var updateCommand = connection.CreateCommand();

        updateCommand.Transaction = transaction;

        updateCommand.CommandText =
            $"UPDATE {QuotedTableName} " +
            "SET Data = @data WHERE Id = @id;";

        updateCommand.Parameters.AddWithValue(
            "@data",
            updatedJson);

        updateCommand.Parameters.AddWithValue("@id", id);

        int affectedRows = updateCommand.ExecuteNonQuery();

        if (affectedRows != 1)
        {
            throw new InvalidOperationException(
                "Failed to save the complete entity.");
        }

        return id;
    }

    // Standard update using its own connection.
    public virtual bool Update(int id, T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (id <= 0)
        {
            throw new ArgumentException(
                "Invalid record ID.",
                nameof(id));
        }

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        SetEntityId(entity, id);

        string json = JsonSerializer.Serialize(
            entity,
            jsonOptions);

        command.CommandText =
            $"UPDATE {QuotedTableName} " +
            "SET Data = @data WHERE Id = @id;";

        command.Parameters.AddWithValue("@data", json);
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() == 1;
    }

    // Transaction-aware update.
    public bool Update(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int id,
        T entity)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(entity);

        if (id <= 0)
        {
            throw new ArgumentException(
                "Invalid record ID.",
                nameof(id));
        }

        ValidateTransaction(connection, transaction);

        SetEntityId(entity, id);

        string json = JsonSerializer.Serialize(
            entity,
            jsonOptions);

        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText =
            $"UPDATE {QuotedTableName} " +
            "SET Data = @data WHERE Id = @id;";

        command.Parameters.AddWithValue("@data", json);
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() == 1;
    }

    // Standard lookup using its own connection.
    public virtual T? GetById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"SELECT Data FROM {QuotedTableName} WHERE Id = @id;";

        command.Parameters.AddWithValue("@id", id);

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            return null;
        }

        return JsonSerializer.Deserialize<T>(
            Convert.ToString(result)!,
            jsonOptions);
    }

    // Transaction-aware lookup.
    public T? GetById(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int id)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(transaction);

        if (id <= 0)
        {
            return null;
        }

        ValidateTransaction(connection, transaction);

        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText =
            $"SELECT Data FROM {QuotedTableName} WHERE Id = @id;";

        command.Parameters.AddWithValue("@id", id);

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            return null;
        }

        return JsonSerializer.Deserialize<T>(
            Convert.ToString(result)!,
            jsonOptions);
    }

    // Verifies that the supplied transaction belongs to the connection.
    private static void ValidateTransaction(
        SqliteConnection connection,
        SqliteTransaction transaction)
    {
        if (connection.State != ConnectionState.Open)
        {
            throw new InvalidOperationException(
                "The database connection must be open.");
        }

        if (!ReferenceEquals(transaction.Connection, connection))
        {
            throw new ArgumentException(
                "The transaction must belong to the supplied connection.",
                nameof(transaction));
        }
    }

    public virtual List<T> GetAll()
    {
        var records = new List<T>();

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"SELECT Data FROM {QuotedTableName} ORDER BY Id DESC;";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string json = reader.GetString(0);

            T? entity = JsonSerializer.Deserialize<T>(
                json,
                jsonOptions);

            if (entity != null)
            {
                records.Add(entity);
            }
        }

        return records;
    }

    public virtual bool Delete(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"DELETE FROM {QuotedTableName} WHERE Id = @id;";

        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public virtual bool Exists(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"SELECT EXISTS(" +
            $"SELECT 1 FROM {QuotedTableName} WHERE Id = @id);";

        command.Parameters.AddWithValue("@id", id);

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    public virtual int Count()
    {
        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"SELECT COUNT(*) FROM {QuotedTableName};";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public virtual bool DeleteAll()
    {
        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"DELETE FROM {QuotedTableName};";

        command.ExecuteNonQuery();

        return true;
    }

    public virtual List<T> Find(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return GetAll()
            .Where(predicate)
            .ToList();
    }

    public virtual T? FindFirst(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return GetAll().FirstOrDefault(predicate);
    }
}
