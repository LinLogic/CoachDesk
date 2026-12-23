
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using CoachDesk.Models;

namespace CoachDesk.Data;

public class ClientRepository
{
    public List<Client> GetAll(long coachUserId)
    {
        var clients = new List<Client>();

        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT ClientID, CoachUserID,
                   FullName, Email, Phone
            FROM Clients
            WHERE CoachUserID = $coachId
            ORDER BY FullName;
            """;

        command.Parameters.AddWithValue(
            "$coachId", coachUserId);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            clients.Add(new Client
            {
                ClientID = reader.GetInt64(0),
                CoachUserID = reader.GetInt64(1),
                FullName = reader.GetString(2),
                Email = reader.IsDBNull(3)
                    ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4)
                    ? null : reader.GetString(4)
            });
        }

        return clients;
    }

    public void Add(Client client, long coachUserId)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Clients
                (CoachUserID, FullName, Email, Phone)
            VALUES
                ($coachId, $name, $email, $phone);
            """;

        AddParameters(command, client, coachUserId);

        command.ExecuteNonQuery();
    }

    public bool Update(Client client, long coachUserId)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE Clients
            SET FullName = $name,
                Email = $email,
                Phone = $phone
            WHERE ClientID = $id
              AND CoachUserID = $coachId;
            """;

        AddParameters(command, client, coachUserId);

        command.Parameters.AddWithValue(
            "$id", client.ClientID);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(long clientId, long coachUserId)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM Clients
            WHERE ClientID = $id
              AND CoachUserID = $coachId;
            """;

        command.Parameters.AddWithValue(
            "$id", clientId);

        command.Parameters.AddWithValue(
            "$coachId", coachUserId);

        return command.ExecuteNonQuery() > 0;
    }

    private static void AddParameters(
        SqliteCommand command,
        Client client,
        long coachUserId)
    {
        command.Parameters.AddWithValue(
            "$coachId", coachUserId);

        command.Parameters.AddWithValue(
            "$name", client.FullName);

        command.Parameters.AddWithValue(
            "$email", (object?)client.Email ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "$phone", (object?)client.Phone ?? DBNull.Value);
    }
}
