namespace CoachDesk.Models;

public record Exercise(
    long ExerciseID,
    string ExerciseName,
    string MuscleGroup,
    string? Equipment,
    string? Description)
{
    public override string ToString()
        => $"{ExerciseName} — {MuscleGroup}";
}

public record WorkoutProgram(
    long ProgramID,
    string ProgramName,
    string? Description)
{
    public override string ToString()
        => ProgramName;
}

public record ProgramExercise(
    long ProgramExerciseID,
    string ExerciseName,
    int DayNumber,
    int SortOrder,
    int Sets,
    int Reps,
    int RestSeconds)
{
    public override string ToString()
        => $"Day {DayNumber} | {SortOrder}. {ExerciseName} | " +
           $"{Sets} × {Reps} | Rest: {RestSeconds}s";
}

public record ClientChoice(
    long ClientID,
    string FullName)
{
    public override string ToString()
        => FullName;
}

public record ProgramAssignment(
    long AssignmentID,
    string ClientName,
    string ProgramName,
    string StartDate,
    string? EndDate,
    string Status)
{
    public override string ToString()
        => $"{ClientName} — {ProgramName} | {Status}";
}