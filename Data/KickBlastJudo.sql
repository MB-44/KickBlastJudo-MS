PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
  UserID   INTEGER PRIMARY KEY AUTOINCREMENT,
  Username TEXT NOT NULL UNIQUE,
  Password TEXT NOT NULL,
  Role     TEXT NOT NULL CHECK(Role IN ('Admin', 'Client'))
);

CREATE TABLE IF NOT EXISTS Athletes (
  AthleteID             INTEGER PRIMARY KEY AUTOINCREMENT,
  UserID                INTEGER,
  Name                  TEXT NOT NULL,
  TrainingPlan          TEXT NOT NULL CHECK(TrainingPlan IN ('Beginner', 'Intermediate', 'Elite')),
  CurrentWeight         DECIMAL(5,1) NOT NULL,
  CompetitionCategory   TEXT,
  CompetitionsThisMonth INTEGER NOT NULL DEFAULT 0,
  PrivateCoachingHours  INTEGER NOT NULL DEFAULT 0,
  FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

CREATE TABLE IF NOT EXISTS AthleteHistory (
  HistoryID   INTEGER PRIMARY KEY AUTOINCREMENT,
  AthleteID   INTEGER NOT NULL,
  ChangedBy   TEXT NOT NULL,
  FieldName   TEXT NOT NULL,
  OldValue    TEXT,
  NewValue    TEXT,
  ChangeDate  DATETIME NOT NULL,
  ChangeType  TEXT NOT NULL,
  FullName    TEXT,  
  FOREIGN KEY (AthleteID) REFERENCES Athletes(AthleteID)
);

CREATE TABLE IF NOT EXISTS WeightCategories (
  CategoryID   INTEGER PRIMARY KEY AUTOINCREMENT,
  CategoryName TEXT NOT NULL UNIQUE,
  UpperLimit   INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS Prices (
  Id                          INTEGER PRIMARY KEY CHECK (Id = 1),
  BeginnerWeeklyFee           DECIMAL NOT NULL DEFAULT 250.00,
  IntermediateWeeklyFee       DECIMAL NOT NULL DEFAULT 300.00,
  EliteWeeklyFee              DECIMAL NOT NULL DEFAULT 350.00,
  PrivateCoachingHourlyRate   DECIMAL NOT NULL DEFAULT 90.50,
  CompetitionEntryFee         DECIMAL NOT NULL DEFAULT 220.00,
  WeeksPerMonth               INTEGER NOT NULL DEFAULT 4
);

INSERT OR IGNORE INTO WeightCategories (CategoryName, UpperLimit) VALUES
('Flyweight', 66),
('Lightweight', 73),
('Light-Middleweight', 81),
('Middleweight', 90),
('Light-Heavyweight', 100),
('Heavyweight', 999);

INSERT INTO Prices (Id, BeginnerWeeklyFee, IntermediateWeeklyFee, EliteWeeklyFee,
                    PrivateCoachingHourlyRate, CompetitionEntryFee, WeeksPerMonth)
SELECT 1, 250.00, 300.00, 350.00, 90.50, 220.00, 4
WHERE NOT EXISTS (SELECT 1 FROM Prices WHERE Id = 1);

INSERT OR IGNORE INTO Users (Username, Password, Role)
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin');

INSERT OR IGNORE INTO Users (Username, Password, Role)
VALUES ('athlete1', '75K3eLr+dx6JJFuJ7LwIpEpOFmwGZZkRiB84PURz6U8=', 'Client');

INSERT INTO Athletes (UserID, Name, TrainingPlan, CurrentWeight, CompetitionCategory, CompetitionsThisMonth, PrivateCoachingHours)
SELECT
  (SELECT UserID FROM Users WHERE Username = 'athlete1'),
  'John Doe', 'Intermediate', 75.5, 'Lightweight', 1, 2
WHERE NOT EXISTS (SELECT 1 FROM Athletes WHERE Name = 'John Doe');
