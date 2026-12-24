
using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;
using CoachDesk.Data;
using CoachDesk.Models;

namespace CoachDesk;

public partial class TrainingWindow : Window
{
    private readonly TrainingRepository _repository = new();
    private readonly long _coachId;

    public TrainingWindow()
    {
        InitializeComponent();
    }

    public TrainingWindow(long coachId) : this()
    {
        _coachId = coachId;

        StatusPicker.ItemsSource = new[]
        {
            "Planned", "Active", "Completed", "Cancelled"
        };

        StatusPicker.SelectedIndex = 1;

        StartDateInput.Text = DateTime.Today.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture);

        ClientPicker.ItemsSource =
            _repository.GetClients(_coachId);

        RefreshExercises();
        RefreshPrograms();
        RefreshAssignments();
    }

    // EXERCISE MANAGEMENT

    private void RefreshExercises()
    {
        var exercises = _repository.GetExercises();

        ExerciseList.ItemsSource = exercises;
        ExercisePicker.ItemsSource = exercises;

        ClearExerciseForm();
        RefreshProgramExercises();
    }

    private void ExerciseSelected(
        object? sender, SelectionChangedEventArgs e)
    {
        if (ExerciseList.SelectedItem is Exercise exercise)
        {
            ExerciseNameInput.Text = exercise.ExerciseName;
            MuscleInput.Text = exercise.MuscleGroup;
            EquipmentInput.Text = exercise.Equipment;
            ExerciseDescriptionInput.Text = exercise.Description;
        }
    }

    private void SaveExercise(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            string name = Required(
                ExerciseNameInput, "Exercise name");

            string muscle = Required(
                MuscleInput, "Muscle group");

            string? equipment = Optional(EquipmentInput);
            string? description = Optional(
                ExerciseDescriptionInput);

            if (ExerciseList.SelectedItem is Exercise exercise)
            {
                _repository.UpdateExercise(
                    exercise.ExerciseID, name,
                    muscle, equipment, description);
            }
            else
            {
                _repository.AddExercise(
                    name, muscle, equipment, description);
            }

            RefreshExercises();

        }, "Exercise saved.");
    }

    private void NewExercise(
        object? sender, RoutedEventArgs e)
    {
        ClearExerciseForm();
        TrainingStatus.Text = "Enter a new exercise.";
    }

    private void ClearExerciseForm()
    {
        ExerciseList.SelectedItem = null;
        ExerciseNameInput.Text = "";
        MuscleInput.Text = "";
        EquipmentInput.Text = "";
        ExerciseDescriptionInput.Text = "";
    }

    private void DeleteExercise(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (ExerciseList.SelectedItem is not Exercise exercise)
                throw new InvalidOperationException(
                    "Select an exercise first.");

            _repository.DeleteExercise(exercise.ExerciseID);

            RefreshExercises();

        }, "Exercise deleted.");
    }

    // WORKOUT PROGRAM MANAGEMENT

    private void RefreshPrograms(long? selectedId = null)
    {
        var programs = _repository.GetPrograms(_coachId);

        ProgramList.ItemsSource = programs;
        ProgramPicker.ItemsSource = programs;

        ClearProgramForm();

        if (selectedId.HasValue)
        {
            ProgramList.SelectedItem = programs.FirstOrDefault(
                p => p.ProgramID == selectedId.Value);
        }

        RefreshProgramExercises();
    }

    private void ProgramSelected(
        object? sender, SelectionChangedEventArgs e)
    {
        if (ProgramList.SelectedItem is WorkoutProgram program)
        {
            ProgramNameInput.Text = program.ProgramName;
            ProgramDescriptionInput.Text = program.Description;
        }

        RefreshProgramExercises();
    }

    private void SaveProgram(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            string name = Required(
                ProgramNameInput, "Program name");

            string? description = Optional(
                ProgramDescriptionInput);

            long? selectedId = null;

            if (ProgramList.SelectedItem is WorkoutProgram program)
            {
                selectedId = program.ProgramID;

                _repository.UpdateProgram(
                    program.ProgramID, _coachId,
                    name, description);
            }
            else
            {
                _repository.AddProgram(
                    _coachId, name, description);
            }

            RefreshPrograms(selectedId);
            RefreshAssignments();

        }, "Workout program saved.");
    }

    private void NewProgram(
        object? sender, RoutedEventArgs e)
    {
        ClearProgramForm();
        RefreshProgramExercises();
        TrainingStatus.Text = "Enter a new workout program.";
    }

    private void ClearProgramForm()
    {
        ProgramList.SelectedItem = null;
        ProgramNameInput.Text = "";
        ProgramDescriptionInput.Text = "";
    }

    private void DeleteProgram(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (ProgramList.SelectedItem is not WorkoutProgram program)
                throw new InvalidOperationException(
                    "Select a program first.");

            _repository.DeleteProgram(
                program.ProgramID, _coachId);

            RefreshPrograms();
            RefreshAssignments();

        }, "Workout program deleted.");
    }

    // PROGRAM EXERCISES

    private void RefreshProgramExercises()
    {
        if (ProgramList.SelectedItem is WorkoutProgram program)
        {
            ProgramExerciseList.ItemsSource =
                _repository.GetProgramExercises(
                    program.ProgramID, _coachId);
        }
        else
        {
            ProgramExerciseList.ItemsSource =
                Array.Empty<ProgramExercise>();
        }
    }

    private void AddProgramExercise(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (ProgramList.SelectedItem is not WorkoutProgram program)
                throw new InvalidOperationException(
                    "Select a workout program first.");

            if (ExercisePicker.SelectedItem is not Exercise exercise)
                throw new InvalidOperationException(
                    "Select an exercise first.");

            int day = Number(DayInput, "Day");
            int order = Number(OrderInput, "Order");
            int sets = Number(SetsInput, "Sets");
            int reps = Number(RepsInput, "Reps");
            int rest = Number(RestInput, "Rest", true);

            _repository.AddProgramExercise(
                program.ProgramID,
                exercise.ExerciseID,
                _coachId,
                day, order, sets, reps, rest);

            RefreshProgramExercises();

            if (order < int.MaxValue)
                OrderInput.Text = (order + 1).ToString();

        }, "Exercise added to program.");
    }

    private void RemoveProgramExercise(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (ProgramExerciseList.SelectedItem
                is not ProgramExercise exercise)
                throw new InvalidOperationException(
                    "Select a program exercise first.");

            _repository.RemoveProgramExercise(
                exercise.ProgramExerciseID, _coachId);

            RefreshProgramExercises();

        }, "Exercise removed from program.");
    }

    // CLIENT ASSIGNMENTS

    private void RefreshAssignments()
    {
        AssignmentList.ItemsSource =
            _repository.GetAssignments(_coachId);

        AssignmentList.SelectedItem = null;
        AssignmentDetails.Text = "";
    }

    private void AssignmentSelected(
        object? sender, SelectionChangedEventArgs e)
    {
        if (AssignmentList.SelectedItem is ProgramAssignment assignment)
        {
            StatusPicker.SelectedItem = assignment.Status;

            AssignmentDetails.Text =
                $"Client: {assignment.ClientName}\n" +
                $"Program: {assignment.ProgramName}\n" +
                $"Start: {assignment.StartDate}\n" +
                $"End: {assignment.EndDate ?? "Not specified"}\n" +
                $"Status: {assignment.Status}";
        }
    }

    private void AssignProgram(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (ClientPicker.SelectedItem is not ClientChoice client)
                throw new InvalidOperationException(
                    "Select a client.");

            if (ProgramPicker.SelectedItem is not WorkoutProgram program)
                throw new InvalidOperationException(
                    "Select a program.");

            string start = Required(
                StartDateInput, "Start date");

            string? end = Optional(EndDateInput);

            DateOnly startDate = ParseDate(start);

            if (end != null && ParseDate(end) < startDate)
                throw new InvalidOperationException(
                    "End date cannot precede start date.");

            string status =
                StatusPicker.SelectedItem as string ?? "Active";

            _repository.AssignProgram(
                client.ClientID,
                program.ProgramID,
                _coachId,
                start, end, status);

            RefreshAssignments();

        }, "Program assigned to client.");
    }

    private void UpdateAssignment(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (AssignmentList.SelectedItem
                is not ProgramAssignment assignment)
                throw new InvalidOperationException(
                    "Select an assignment.");

            string status =
                StatusPicker.SelectedItem as string ?? "Active";

            _repository.UpdateAssignmentStatus(
                assignment.AssignmentID, _coachId, status);

            RefreshAssignments();

        }, "Assignment status updated.");
    }

    private void DeleteAssignment(
        object? sender, RoutedEventArgs e)
    {
        Run(() =>
        {
            if (AssignmentList.SelectedItem
                is not ProgramAssignment assignment)
                throw new InvalidOperationException(
                    "Select an assignment.");

            _repository.DeleteAssignment(
                assignment.AssignmentID, _coachId);

            RefreshAssignments();

        }, "Assignment deleted.");
    }

    // VALIDATION AND ERROR HANDLING

    private static string Required(
        TextBox input, string label)
    {
        string value = input.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                $"{label} is required.");

        return value;
    }

    private static string? Optional(TextBox input)
    {
        string? value = input.Text?.Trim();

        return string.IsNullOrWhiteSpace(value)
            ? null
            : value;
    }

    private static int Number(
        TextBox input, string label,
        bool allowZero = false)
    {
        int minimum = allowZero ? 0 : 1;

        if (!int.TryParse(input.Text, out int value)
            || value < minimum)
        {
            throw new InvalidOperationException(
                $"{label} must be an integer of at least {minimum}.");
        }

        return value;
    }

    private static DateOnly ParseDate(string value)
    {
        if (!DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            throw new InvalidOperationException(
                "Use the date format YYYY-MM-DD.");
        }

        return date;
    }

    private void Run(Action action, string successMessage)
    {
        try
        {
            action();
            TrainingStatus.Text = successMessage;
        }
        catch (SqliteException ex)
            when (ex.SqliteErrorCode == 19)
        {
            TrainingStatus.Text =
                "Database constraint: the record may be in use " +
                "or the entered values may conflict with existing data.";
        }
        catch (Exception ex)
        {
            TrainingStatus.Text = ex.Message;
        }
    }
}
