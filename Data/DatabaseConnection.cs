using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CoachDesk.Data;

public static class DatabaseConnection
{
    private static readonly string DatabaseFolder =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CoachDesk"
    );

    public static string DatabasePath =>
    Path.Combine(DatabaseFolder, "coachdesk.db");

    public static SqliteConnection CreateConnection()
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            ForeignKeys = true 
        };

        return new SqliteConnection(builder.ToString());
    }
    public static void Initialize()
    {
        Directory.CreateDirectory(DatabaseFolder);
        using var connection = CreateConnection();
        connection.Open();

        using var stream = typeof(DatabaseConnection)
        .Assembly
        .GetManifestResourceStream(
            "CoachDesk.Database.schema.sql"
        )
        ?? throw new InvalidOperationException(
            "Database schema was not found."
        );
        using var reader = new StreamReader(stream);

        using var transaction = connection.BeginTransaction();

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = reader.ReadToEnd();
        command.ExecuteNonQuery();

        transaction.Commit();

        Console.WriteLine("Database initialized successfully.");
        Console.WriteLine(DatabasePath);
    }
}