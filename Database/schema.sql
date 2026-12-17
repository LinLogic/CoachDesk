CREATE TABLE IF NOT EXISTS Users (
    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL COLLATE NOCASE UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL
    CHECK (Role IN ('Admin', 'Coach', 'Client')),
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Clients (
    ClientID INTEGER PRIMARY KEY AUTOINCREMENT,
    CoachUserID INTEGER NOT NULL,
    UserID INTEGER UNIQUE,
    FullName TEXT NOT NULL,
    Email TEXT,
    Phone TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (CoachUserID)
        REFERENCES Users(UserID)
        ON DELETE RESTRICT,

    FOREIGN KEY (UserID)
        REFERENCES Users(UserID)
        ON DELETE SET NULL,

    CHECK (UserID IS NULL OR UserID <> CoachUserID)
);

CREATE TABLE IF NOT EXISTS Exercises (
    ExerciseID INTEGER PRIMARY KEY AUTOINCREMENT,
    ExerciseName TEXT NOT NULL,
    MuscleGroup TEXT NOT NULL,
    Equipment TEXT,
    Description TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS WorkoutPrograms (
    ProgramID INTEGER PRIMARY KEY AUTOINCREMENT,
    CoachUserID INTEGER NOT NULL,
    ProgramName TEXT NOT NULL,
    Description TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (CoachUserID)
        REFERENCES Users(UserID)
        ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS ProgramExercises (
    ProgramExerciseID INTEGER PRIMARY KEY AUTOINCREMENT,
    ProgramID INTEGER NOT NULL,
    ExerciseID INTEGER NOT NULL,
    DayNumber INTEGER NOT NULL CHECK (DayNumber > 0),
    SortOrder INTEGER NOT NULL CHECK (SortOrder > 0),
    Sets INTEGER NOT NULL CHECK (Sets > 0),
    Reps INTEGER NOT NULL CHECK (Reps > 0),
    RestSeconds INTEGER NOT NULL DEFAULT 60
        CHECK (RestSeconds >= 0),
    Notes TEXT,

    FOREIGN KEY (ProgramID)
        REFERENCES WorkoutPrograms(ProgramID)
        ON DELETE CASCADE,

    FOREIGN KEY (ExerciseID)
        REFERENCES Exercises(ExerciseID)
        ON DELETE RESTRICT,

    UNIQUE (ProgramID, DayNumber, SortOrder)
);

CREATE TABLE IF NOT EXISTS ClientPrograms (
    AssignmentID INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientID INTEGER NOT NULL,
    ProgramID INTEGER NOT NULL,
    StartDate TEXT NOT NULL,
    EndDate TEXT,
    Status TEXT NOT NULL DEFAULT 'Active'
        CHECK (Status IN (
            'Planned',
            'Active',
            'Completed',
            'Cancelled'
        )),

    FOREIGN KEY (ClientID)
        REFERENCES Clients(ClientID)
        ON DELETE RESTRICT,

    FOREIGN KEY (ProgramID)
        REFERENCES WorkoutPrograms(ProgramID)
        ON DELETE RESTRICT,

    CHECK (EndDate IS NULL OR EndDate >= StartDate)
);