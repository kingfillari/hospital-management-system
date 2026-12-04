
using System;
using System.Collections.Generic;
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

    public virtual int Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        using var connection = DatabaseConnection.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            string initialJson =
                JsonSerializer.Serialize(entity, jsonOptions);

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

            string updatedJson =
                JsonSerializer.Serialize(entity, jsonOptions);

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

            transaction.Commit();

            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public virtual bool Update(int id, T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (id <= 0)
        {
            throw new ArgumentException(
                "Invalid record ID.",
                nameof(id));
        }

        SetEntityId(entity, id);

        string json =
            JsonSerializer.Serialize(entity, jsonOptions);

        using var connection = DatabaseConnection.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"UPDATE {QuotedTableName} " +
            "SET Data = @data WHERE Id = @id;";

        command.Parameters.AddWithValue("@data", json);
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }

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
