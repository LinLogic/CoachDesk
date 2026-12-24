using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using CoachDesk.Models;

namespace CoachDesk.Data;

public class TrainingRepository
{
    // EXERCISES

    public List<Exercise> GetExercises()
    {
        return Read(
            """
            SELECT ExerciseID, ExerciseName,
                   MuscleGroup, Equipment, Description
            FROM Exercises
            ORDER BY ExerciseName;
            """,
            r => new Exercise(
                r.GetInt64(0),
                r.GetString(1),
                r.GetString(2),
                r.IsDBNull(3) ? null : r.GetString(3),
                r.IsDBNull(4) ? null : r.GetString(4)));
    }

    public void AddExercise(
        string name, string muscle,
        string? equipment, string? description)
    {
        Execute(
            """
            INSERT INTO Exercises
                (ExerciseName, MuscleGroup,
                 Equipment, Description)
            VALUES ($name, $muscle, $equipment, $description);
            """,
            ("$name", name),
            ("$muscle", muscle),
            ("$equipment", equipment),
            ("$description", description));
    }

    public void UpdateExercise(
        long id, string name, string muscle,
        string? equipment, string? description)
    {
        Execute(
            """
            UPDATE Exercises
            SET ExerciseName = $name,
                MuscleGroup = $muscle,
                Equipment = $equipment,
                Description = $description
            WHERE ExerciseID = $id;
            """,
            ("$id", id),
            ("$name", name),
            ("$muscle", muscle),
            ("$equipment", equipment),
            ("$description", description));
    }

    public void DeleteExercise(long id)
    {
        Execute(
            "DELETE FROM Exercises WHERE ExerciseID = $id;",
            ("$id", id));
    }

    // WORKOUT PROGRAMS

    public List<WorkoutProgram> GetPrograms(long coachId)
    {
        return Read(
            """
            SELECT ProgramID, ProgramName, Description
            FROM WorkoutPrograms
            WHERE CoachUserID = $coach
            ORDER BY ProgramName;
            """,
            r => new WorkoutProgram(
                r.GetInt64(0),
                r.GetString(1),
                r.IsDBNull(2) ? null : r.GetString(2)),
            ("$coach", coachId));
    }

    public void AddProgram(
        long coachId, string name, string? description)
    {
        Execute(
            """
            INSERT INTO WorkoutPrograms
                (CoachUserID, ProgramName, Description)
            VALUES ($coach, $name, $description);
            """,
            ("$coach", coachId),
            ("$name", name),
            ("$description", description));
    }

    public void UpdateProgram(
        long id, long coachId,
        string name, string? description)
    {
        Execute(
            """
            UPDATE WorkoutPrograms
            SET ProgramName = $name,
                Description = $description
            WHERE ProgramID = $id
              AND CoachUserID = $coach;
            """,
            ("$id", id),
            ("$coach", coachId),
            ("$name", name),
            ("$description", description));
    }

    public void DeleteProgram(long id, long coachId)
    {
        Execute(
            """
            DELETE FROM WorkoutPrograms
            WHERE ProgramID = $id
              AND CoachUserID = $coach;
            """,
            ("$id", id),
            ("$coach", coachId));
    }

    // PROGRAM EXERCISES

    public List<ProgramExercise> GetProgramExercises(
        long programId, long coachId)
    {
        return Read(
            """
            SELECT pe.ProgramExerciseID, e.ExerciseName,
                   pe.DayNumber, pe.SortOrder,
                   pe.Sets, pe.Reps, pe.RestSeconds
            FROM ProgramExercises pe
            JOIN Exercises e
                ON pe.ExerciseID = e.ExerciseID
            JOIN WorkoutPrograms p
                ON pe.ProgramID = p.ProgramID
            WHERE pe.ProgramID = $program
              AND p.CoachUserID = $coach
            ORDER BY pe.DayNumber, pe.SortOrder;
            """,
            r => new ProgramExercise(
                r.GetInt64(0),
                r.GetString(1),
                r.GetInt32(2),
                r.GetInt32(3),
                r.GetInt32(4),
                r.GetInt32(5),
                r.GetInt32(6)),
            ("$program", programId),
            ("$coach", coachId));
    }

    public void AddProgramExercise(
        long programId, long exerciseId, long coachId,
        int day, int order, int sets, int reps, int rest)
    {
        Execute(
            """
            INSERT INTO ProgramExercises
                (ProgramID, ExerciseID, DayNumber,
                 SortOrder, Sets, Reps, RestSeconds)
            SELECT ProgramID, $exercise, $day,
                   $order, $sets, $reps, $rest
            FROM WorkoutPrograms
            WHERE ProgramID = $program
              AND CoachUserID = $coach;
            """,
            ("$program", programId),
            ("$exercise", exerciseId),
            ("$coach", coachId),
            ("$day", day),
            ("$order", order),
            ("$sets", sets),
            ("$reps", reps),
            ("$rest", rest));
    }

    public void RemoveProgramExercise(
        long id, long coachId)
    {
        Execute(
            """
            DELETE FROM ProgramExercises
            WHERE ProgramExerciseID = $id
              AND ProgramID IN (
                  SELECT ProgramID FROM WorkoutPrograms
                  WHERE CoachUserID = $coach
              );
            """,
            ("$id", id),
            ("$coach", coachId));
    }

    // CLIENT ASSIGNMENTS

    public List<ClientChoice> GetClients(long coachId)
    {
        return Read(
            """
            SELECT ClientID, FullName
            FROM Clients
            WHERE CoachUserID = $coach
            ORDER BY FullName;
            """,
            r => new ClientChoice(
                r.GetInt64(0),
                r.GetString(1)),
            ("$coach", coachId));
    }

    public List<ProgramAssignment> GetAssignments(long coachId)
    {
        return Read(
            """
            SELECT cp.AssignmentID, c.FullName,
                   p.ProgramName, cp.StartDate,
                   cp.EndDate, cp.Status
            FROM ClientPrograms cp
            JOIN Clients c ON cp.ClientID = c.ClientID
            JOIN WorkoutPrograms p
                ON cp.ProgramID = p.ProgramID
            WHERE c.CoachUserID = $coach
              AND p.CoachUserID = $coach
            ORDER BY cp.StartDate DESC;
            """,
            r => new ProgramAssignment(
                r.GetInt64(0),
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                r.IsDBNull(4) ? null : r.GetString(4),
                r.GetString(5)),
            ("$coach", coachId));
    }

    public void AssignProgram(
        long clientId, long programId, long coachId,
        string start, string? end, string status)
    {
        Execute(
            """
            INSERT INTO ClientPrograms
                (ClientID, ProgramID, StartDate,
                 EndDate, Status)
            SELECT c.ClientID, p.ProgramID,
                   $start, $end, $status
            FROM Clients c
            JOIN WorkoutPrograms p
                ON c.CoachUserID = p.CoachUserID
            WHERE c.ClientID = $client
              AND p.ProgramID = $program
              AND c.CoachUserID = $coach;
            """,
            ("$client", clientId),
            ("$program", programId),
            ("$coach", coachId),
            ("$start", start),
            ("$end", end),
            ("$status", status));
    }

    public void UpdateAssignmentStatus(
        long id, long coachId, string status)
    {
        Execute(
            """
            UPDATE ClientPrograms
            SET Status = $status
            WHERE AssignmentID = $id
              AND ClientID IN (
                  SELECT ClientID FROM Clients
                  WHERE CoachUserID = $coach
              )
              AND ProgramID IN (
                  SELECT ProgramID FROM WorkoutPrograms
                  WHERE CoachUserID = $coach
              );
            """,
            ("$id", id),
            ("$coach", coachId),
            ("$status", status));
    }

    public void DeleteAssignment(long id, long coachId)
    {
        Execute(
            """
            DELETE FROM ClientPrograms
            WHERE AssignmentID = $id
              AND ClientID IN (
                  SELECT ClientID FROM Clients
                  WHERE CoachUserID = $coach
              )
              AND ProgramID IN (
                  SELECT ProgramID FROM WorkoutPrograms
                  WHERE CoachUserID = $coach
              );
            """,
            ("$id", id),
            ("$coach", coachId));
    }

    // REUSABLE DATABASE METHODS

    private List<T> Read<T>(
        string sql,
        Func<SqliteDataReader, T> map,
        params (string Name, object? Value)[] parameters)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.AddWithValue(
                parameter.Name,
                parameter.Value ?? DBNull.Value);
        }

        using var reader = command.ExecuteReader();

        var results = new List<T>();

        while (reader.Read())
        {
            results.Add(map(reader));
        }

        return results;
    }

    private void Execute(
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        using var connection =
            DatabaseConnection.CreateConnection();

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.AddWithValue(
                parameter.Name,
                parameter.Value ?? DBNull.Value);
        }

        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException(
                "No matching record was changed.");
        }
    }
}