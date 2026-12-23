
using System;
using CoachDesk.Data;

namespace CoachDesk.Security;

public class AuthenticationService
{
    public bool NeedsSetup()
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT COUNT(*) FROM Users;";

        return Convert.ToInt64(command.ExecuteScalar()) == 0;
    }

    public long CreateFirstCoach(
        string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            password.Length < 12)
        {
            throw new ArgumentException(
                "Enter a name, email and password " +
                "of at least 12 characters."
            );
        }

        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Users
                (FullName, Email, PasswordHash, Role)
            SELECT $name, $email, $hash, 'Coach'
            WHERE NOT EXISTS (SELECT 1 FROM Users)
            RETURNING UserID;
            """;

        command.Parameters.AddWithValue(
            "$name", name.Trim());

        command.Parameters.AddWithValue(
            "$email", email.Trim());

        command.Parameters.AddWithValue(
            "$hash", PasswordHasher.Hash(password));

        var result = command.ExecuteScalar();

        if (result is null)
            throw new InvalidOperationException(
                "Initial setup is already complete."
            );

        return Convert.ToInt64(result);
    }

    public long? SignIn(string email, string password)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT UserID, PasswordHash
            FROM Users
            WHERE Email = $email
              AND Role = 'Coach';
            """;

        command.Parameters.AddWithValue(
            "$email", email.Trim());

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        long userId = reader.GetInt64(0);
        string storedHash = reader.GetString(1);

        if (!PasswordHasher.Verify(password, storedHash))
            return null;

        return userId;
    }
}
