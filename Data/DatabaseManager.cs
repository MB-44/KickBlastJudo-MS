using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.Threading;
using KickBlastJudo.Models;
using KickBlastJudo.Data;

namespace KickBlastJudo.Data
{
    public class DatabaseManager
    {
        private readonly string connectionString = "Data Source=KickBlastJudo.db;Version=3;BusyTimeout=5000;";
        private readonly object _dbLock = new object();

        public void EnableWAL()
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        using (SQLiteCommand command = new SQLiteCommand("PRAGMA journal_mode=WAL;", connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.EnableWAL] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public void SaveAthlete(Athlete athlete, User user, int maxRetries = 3)
        {
            lock (_dbLock)
            {
                int existingUserId = GetUserIdByUsername(user.Username);

                if (existingUserId > 0)
                {
                    athlete.UserID = existingUserId;
                }
                else
                {
                    athlete.UserID = CreateUser(user);
                }

                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                        {
                            string query = @"
                                INSERT INTO Athletes (UserID, Name, TrainingPlan, CurrentWeight, CompetitionCategory, CompetitionsThisMonth, PrivateCoachingHours)
                                VALUES (@UserID, @Name, @TrainingPlan, @CurrentWeight, @CompetitionCategory, @CompetitionsThisMonth, @PrivateCoachingHours)";
                            using (SQLiteCommand command = new SQLiteCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@UserID", athlete.UserID == 0 ? (object)DBNull.Value : athlete.UserID);
                                command.Parameters.AddWithValue("@Name", athlete.Name);
                                command.Parameters.AddWithValue("@TrainingPlan", athlete.TrainingPlan);
                                command.Parameters.AddWithValue("@CurrentWeight", athlete.CurrentWeight);
                                command.Parameters.AddWithValue("@CompetitionCategory", string.IsNullOrEmpty(athlete.CompetitionCategory) ? (object)DBNull.Value : athlete.CompetitionCategory);
                                command.Parameters.AddWithValue("@CompetitionsThisMonth", athlete.CompetitionsThisMonth);
                                command.Parameters.AddWithValue("@PrivateCoachingHours", athlete.PrivateCoachingHours);

                                connection.Open();
                                command.ExecuteNonQuery();
                            }
                        }
                        return;
                    }
                    catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Busy && attempt < maxRetries)
                    {
                        Debug.WriteLine($"[DatabaseManager.SaveAthlete] Busy, retrying ({attempt}/{maxRetries}): {ex.Message}");
                        Thread.Sleep(100 * attempt);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[DatabaseManager.SaveAthlete] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                        throw;
                    }
                }
                throw new SQLiteException(SQLiteErrorCode.Busy, "Database is locked after multiple retries.");
            }
        }

        public int GetUserIdByUsername(string username)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT UserID FROM Users WHERE Username = @Username";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            var result = command.ExecuteScalar();
                            return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetUserIdByUsername] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public void UpdateAthlete(Athlete athlete, int maxRetries = 3)
        {
            if (athlete == null)
                throw new ArgumentNullException(nameof(athlete), "Athlete cannot be null.");
            if (athlete.AthleteID <= 0)
                throw new ArgumentException("AthleteID must be greater than 0.", nameof(athlete.AthleteID));
            if (string.IsNullOrWhiteSpace(athlete.Name))
                throw new ArgumentException("Athlete name cannot be empty.", nameof(athlete.Name));

            lock (_dbLock)
            {
                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                        {
                            connection.Open();
                            using (var transaction = connection.BeginTransaction())
                            {
                                try
                                {
                                    string? oldName = GetOldValue("Name", athlete.AthleteID, connection);
                                    string? oldTrainingPlan = GetOldValue("TrainingPlan", athlete.AthleteID, connection);
                                    string? oldWeight = GetOldValue("CurrentWeight", athlete.AthleteID, connection);

                                    string updateQuery = @"
                                        UPDATE Athletes 
                                        SET Name = @Name, 
                                        TrainingPlan = @TrainingPlan, 
                                        CurrentWeight = @CurrentWeight, 
                                        CompetitionCategory = @CompetitionCategory, 
                                        CompetitionsThisMonth = @CompetitionsThisMonth, 
                                        PrivateCoachingHours = @PrivateCoachingHours 
                                        WHERE AthleteID = @AthleteID";

                                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                    {
                                        updateCommand.Parameters.AddWithValue("@Name", athlete.Name);
                                        updateCommand.Parameters.AddWithValue("@TrainingPlan", athlete.TrainingPlan);
                                        updateCommand.Parameters.AddWithValue("@CurrentWeight", athlete.CurrentWeight);
                                        updateCommand.Parameters.AddWithValue("@CompetitionCategory", string.IsNullOrEmpty(athlete.CompetitionCategory) ? (object)DBNull.Value : athlete.CompetitionCategory);
                                        updateCommand.Parameters.AddWithValue("@CompetitionsThisMonth", athlete.CompetitionsThisMonth);
                                        updateCommand.Parameters.AddWithValue("@PrivateCoachingHours", athlete.PrivateCoachingHours);
                                        updateCommand.Parameters.AddWithValue("@AthleteID", athlete.AthleteID);

                                        int rowsAffected = updateCommand.ExecuteNonQuery();
                                        if (rowsAffected == 0)
                                            throw new InvalidOperationException($"No athlete found with AthleteID {athlete.AthleteID}.");
                                    }

                                    string historyQuery = @"
                                        INSERT INTO AthleteHistory (AthleteID, ChangedBy, ChangeDate, FieldName, OldValue, NewValue, ChangeType, FullName)
                                        VALUES (@AthleteID, @ChangedBy, @ChangeDate, @FieldName, @OldValue, @NewValue, @ChangeType, @FullName)";

                                    if (oldName != athlete.Name)
                                    {
                                        using (SQLiteCommand historyCommand = new SQLiteCommand(historyQuery, connection))
                                        {
                                            historyCommand.Parameters.AddWithValue("@AthleteID", athlete.AthleteID);
                                            historyCommand.Parameters.AddWithValue("@ChangedBy", "User");
                                            historyCommand.Parameters.AddWithValue("@ChangeDate", DateTime.Now);
                                            historyCommand.Parameters.AddWithValue("@FieldName", "Name");
                                            historyCommand.Parameters.AddWithValue("@OldValue", oldName ?? (object)DBNull.Value);
                                            historyCommand.Parameters.AddWithValue("@NewValue", athlete.Name);
                                            historyCommand.Parameters.AddWithValue("@ChangeType", "Update");
                                            historyCommand.Parameters.AddWithValue("@FullName", athlete.Name);
                                            historyCommand.ExecuteNonQuery();
                                        }
                                    }

                                    if (oldTrainingPlan != athlete.TrainingPlan)
                                    {
                                        using (SQLiteCommand historyCommand = new SQLiteCommand(historyQuery, connection))
                                        {
                                            historyCommand.Parameters.AddWithValue("@AthleteID", athlete.AthleteID);
                                            historyCommand.Parameters.AddWithValue("@ChangedBy", "User");
                                            historyCommand.Parameters.AddWithValue("@ChangeDate", DateTime.Now);
                                            historyCommand.Parameters.AddWithValue("@FieldName", "TrainingPlan");
                                            historyCommand.Parameters.AddWithValue("@OldValue", oldTrainingPlan ?? (object)DBNull.Value);
                                            historyCommand.Parameters.AddWithValue("@NewValue", athlete.TrainingPlan);
                                            historyCommand.Parameters.AddWithValue("@ChangeType", "Update");
                                            historyCommand.Parameters.AddWithValue("@FullName", athlete.Name);
                                            historyCommand.ExecuteNonQuery();
                                        }
                                    }

                                    if (oldWeight != athlete.CurrentWeight.ToString())
                                    {
                                        using (SQLiteCommand historyCommand = new SQLiteCommand(historyQuery, connection))
                                        {
                                            historyCommand.Parameters.AddWithValue("@AthleteID", athlete.AthleteID);
                                            historyCommand.Parameters.AddWithValue("@ChangedBy", "User");
                                            historyCommand.Parameters.AddWithValue("@ChangeDate", DateTime.Now);
                                            historyCommand.Parameters.AddWithValue("@FieldName", "CurrentWeight");
                                            historyCommand.Parameters.AddWithValue("@OldValue", oldWeight ?? (object)DBNull.Value);
                                            historyCommand.Parameters.AddWithValue("@NewValue", athlete.CurrentWeight);
                                            historyCommand.Parameters.AddWithValue("@ChangeType", "Update");
                                            historyCommand.Parameters.AddWithValue("@FullName", athlete.Name);
                                            historyCommand.ExecuteNonQuery();
                                        }
                                    }

                                    transaction.Commit();
                                    Debug.WriteLine($"[DatabaseManager.UpdateAthlete] Successfully updated athlete '{athlete.Name}' (AthleteID: {athlete.AthleteID}).");
                                }
                                catch
                                {
                                    transaction.Rollback();
                                    throw;
                                }
                            }
                        }
                        return;
                    }
                    catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Busy && attempt < maxRetries)
                    {
                        Debug.WriteLine($"[DatabaseManager.UpdateAthlete] Database busy, retrying ({attempt}/{maxRetries}) for AthleteID {athlete.AthleteID}: {ex.Message}");
                        Thread.Sleep(100 * attempt);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[DatabaseManager.UpdateAthlete] Error updating athlete '{athlete.Name}' (AthleteID: {athlete.AthleteID}): {ex.Message}\nStack Trace: {ex.StackTrace}");
                        throw;
                    }
                }
                throw new SQLiteException(SQLiteErrorCode.Busy, $"Database is locked after {maxRetries} retries for AthleteID {athlete.AthleteID}.");
            }
        }

        private string? GetOldValue(string fieldName, int athleteId, SQLiteConnection connection)
        {
            try
            {
                string query = $"SELECT {fieldName} FROM Athletes WHERE AthleteID = @AthleteID";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AthleteID", athleteId);
                    object? result = command.ExecuteScalar();
                    return result?.ToString();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DatabaseManager.GetOldValue] Error retrieving {fieldName} for AthleteID {athleteId}: {ex.Message}");
                throw;
            }
        }

        public void DeleteAthlete(int athleteId)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();

                        using (var transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                string getUserIdQuery = "SELECT UserID FROM Athletes WHERE AthleteID = @AthleteID";
                                int userId = 0;
                                using (SQLiteCommand getUserIdCommand = new SQLiteCommand(getUserIdQuery, connection))
                                {
                                    getUserIdCommand.Parameters.AddWithValue("@AthleteID", athleteId);
                                    var result = getUserIdCommand.ExecuteScalar();
                                    if (result != DBNull.Value)
                                    {
                                        userId = Convert.ToInt32(result);
                                    }
                                }

                                string deleteAthleteQuery = "DELETE FROM Athletes WHERE AthleteID = @AthleteID";
                                using (SQLiteCommand deleteAthleteCommand = new SQLiteCommand(deleteAthleteQuery, connection))
                                {
                                    deleteAthleteCommand.Parameters.AddWithValue("@AthleteID", athleteId);
                                    deleteAthleteCommand.ExecuteNonQuery();
                                }

                                if (userId > 0)
                                {
                                    string deleteUserQuery = "DELETE FROM Users WHERE UserID = @UserID";
                                    using (SQLiteCommand deleteUserCommand = new SQLiteCommand(deleteUserQuery, connection))
                                    {
                                        deleteUserCommand.Parameters.AddWithValue("@UserID", userId);
                                        deleteUserCommand.ExecuteNonQuery();
                                    }
                                }

                                transaction.Commit();
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.DeleteAthlete] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public List<AthleteHistory> GetAthleteHistory(int athleteId)
        {
            lock (_dbLock)
            {
                var historyList = new List<AthleteHistory>();
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        string query = "SELECT HistoryID, AthleteID, ChangedBy, FieldName, OldValue, NewValue, ChangeDate, ChangeType, FullName FROM AthleteHistory WHERE AthleteID = @AthleteID ORDER BY ChangeDate DESC";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@AthleteID", athleteId);
                            connection.Open();
                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    historyList.Add(new AthleteHistory
                                    {
                                        HistoryID = Convert.ToInt32(reader["HistoryID"]),
                                        AthleteID = Convert.ToInt32(reader["AthleteID"]),
                                        ChangedBy = reader["ChangedBy"]?.ToString() ?? string.Empty,
                                        FieldName = reader["FieldName"]?.ToString() ?? string.Empty,
                                        OldValue = reader["OldValue"]?.ToString() ?? string.Empty,
                                        NewValue = reader["NewValue"]?.ToString() ?? string.Empty,
                                        ChangeDate = Convert.ToDateTime(reader["ChangeDate"]),
                                        ChangeType = reader["ChangeType"]?.ToString() ?? string.Empty,
                                        FullName = reader["FullName"]?.ToString() ?? string.Empty
                                    });
                                }
                            }
                        }
                    }
                    return historyList;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetAthleteHistory] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public List<AthleteHistory> GetAllHistory()
        {
            lock (_dbLock)
            {
                var historyList = new List<AthleteHistory>();
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        string query = "SELECT * FROM AthleteHistory ORDER BY ChangeDate DESC";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            connection.Open();
                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    historyList.Add(new AthleteHistory
                                    {
                                        HistoryID = Convert.ToInt32(reader["HistoryID"]),
                                        AthleteID = Convert.ToInt32(reader["AthleteID"]),
                                        ChangedBy = reader["ChangedBy"]?.ToString() ?? string.Empty,
                                        FieldName = reader["FieldName"]?.ToString() ?? string.Empty,
                                        OldValue = reader["OldValue"]?.ToString() ?? string.Empty,
                                        NewValue = reader["NewValue"]?.ToString() ?? string.Empty,
                                        ChangeDate = Convert.ToDateTime(reader["ChangeDate"]),
                                        ChangeType = reader["ChangeType"]?.ToString() ?? string.Empty,
                                        FullName = reader["FullName"]?.ToString() ?? string.Empty
                                    });
                                }
                            }
                        }
                    }
                    return historyList;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetAllHistory] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public User? ValidateUser(string username, string password)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT * FROM Users WHERE Username = @Username";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string storedHash = reader["Password"]?.ToString() ?? string.Empty;
                                    string inputHash = Security.HashPassword(password);
                                    if (storedHash == inputHash)
                                    {
                                        return new User
                                        {
                                            Username = reader["Username"]?.ToString() ?? string.Empty,
                                            Password = storedHash,
                                            Role = reader["Role"]?.ToString() ?? string.Empty
                                        };
                                    }
                                }
                                return null;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.ValidateUser] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public int CreateUser(User user)
        {
            Debug.WriteLine($"[DatabaseManager.CreateUser] Attempting to create user '{user.Username}'.");

            if (user == null)
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username cannot be empty.", nameof(user.Username));
            if (string.IsNullOrWhiteSpace(user.Password))
                throw new ArgumentException("Password cannot be empty.", nameof(user.Password));

            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        Debug.WriteLine($"[DatabaseManager.CreateUser] Opening database connection for username '{user.Username}'.");
                        connection.Open();

                        string checkQuery = "SELECT UserID FROM Users WHERE Username = @Username";
                        using (SQLiteCommand checkCommand = new SQLiteCommand(checkQuery, connection))
                        {
                            checkCommand.Parameters.AddWithValue("@Username", user.Username);
                            object result = checkCommand.ExecuteScalar();
                            Debug.WriteLine($"[DatabaseManager.CreateUser] Check query executed for '{user.Username}'. Result: {(result == null ? "null" : result.ToString())}");

                            if (result != null) 
                            {
                                int existingUserId = Convert.ToInt32(result);
                                Debug.WriteLine($"[DatabaseManager.CreateUser] Username '{user.Username}' already exists with UserID {existingUserId}.");
                                return existingUserId; 
                            }
                        }

                        string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role); SELECT last_insert_rowid();";
                        using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@Username", user.Username);
                            insertCommand.Parameters.AddWithValue("@Password", user.Password);
                            insertCommand.Parameters.AddWithValue("@Role", user.Role ?? (object)DBNull.Value);
                            object newUserIdResult = insertCommand.ExecuteScalar();

                            if (newUserIdResult == null || Convert.ToInt64(newUserIdResult) <= 0)
                                throw new InvalidOperationException($"Failed to create user '{user.Username}': Invalid UserID returned.");

                            int userId = Convert.ToInt32(newUserIdResult);
                            Debug.WriteLine($"[DatabaseManager.CreateUser] Successfully created user '{user.Username}' with UserID {userId}.");
                            return userId;
                        }
                    }
                }
                catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    Debug.WriteLine($"[DatabaseManager.CreateUser] Constraint violation for username '{user.Username}': {ex.Message}");
                    throw new InvalidOperationException($"Username '{user.Username}' is already in use.", ex);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.CreateUser] Error creating user '{user.Username}': {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public void ResetPassword(int userId, string newPassword)
        {
            if (userId <= 0)
                throw new ArgumentException("UserID must be greater than 0.", nameof(userId));
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("New password cannot be empty.", nameof(newPassword));

            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string query = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Password", Security.HashPassword(newPassword));
                            command.Parameters.AddWithValue("@UserID", userId);
                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected == 0)
                                throw new InvalidOperationException($"No user found with UserID {userId}.");
                        }
                        Debug.WriteLine($"[DatabaseManager.ResetPassword] Successfully reset password for UserID {userId}.");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.ResetPassword] Error resetting password for UserID {userId}: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public Athlete? GetAthleteByUserId(string username)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        string query = @"
                            SELECT a.AthleteID,a.UserID, a.Name, a.TrainingPlan, a.CurrentWeight,
                            a.CompetitionCategory, a.CompetitionsThisMonth, a.PrivateCoachingHours
                            FROM Athletes a
                            JOIN Users u ON a.UserID = u.UserID
                            WHERE u.Username = @Username";

                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            connection.Open();
                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var athlete = new Athlete
                                    {
                                        AthleteID = Convert.ToInt32(reader["AthleteID"]),
                                        UserID = Convert.ToInt32(reader["UserID"]),
                                        Name = reader["Name"]?.ToString() ?? string.Empty,
                                        TrainingPlan = reader["TrainingPlan"]?.ToString() ?? string.Empty,
                                        CurrentWeight = Convert.ToDecimal(reader["CurrentWeight"]),
                                        CompetitionCategory = reader["CompetitionCategory"]?.ToString() ?? string.Empty,
                                        CompetitionsThisMonth = Convert.ToInt32(reader["CompetitionsThisMonth"]),
                                        PrivateCoachingHours = Convert.ToInt32(reader["PrivateCoachingHours"])
                                    };
                                    return athlete;
                                }
                                return null;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetAthleteByUserId] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public List<Athlete> GetAllAthletes()
        {
            lock (_dbLock)
            {
                var athletes = new List<Athlete>();
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        const string sql = @"
                        SELECT AthleteID, Name, TrainingPlan, CurrentWeight, CompetitionCategory, CompetitionsThisMonth, PrivateCoachingHours
                        FROM Athletes
                        ORDER BY AthleteID;";

                        using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                        {
                            using (SQLiteDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    athletes.Add(new Athlete
                                    {
                                        AthleteID = reader.GetInt32(reader.GetOrdinal("AthleteID")),
                                        Name = reader["Name"]?.ToString() ?? string.Empty,
                                        TrainingPlan = reader["TrainingPlan"]?.ToString() ?? string.Empty,
                                        CurrentWeight = Convert.ToDecimal(reader["CurrentWeight"]),
                                        CompetitionCategory = reader["CompetitionCategory"]?.ToString() ?? string.Empty,
                                        CompetitionsThisMonth = Convert.ToInt32(reader["CompetitionsThisMonth"]),
                                        PrivateCoachingHours = Convert.ToInt32(reader["PrivateCoachingHours"])
                                    });
                                }
                            }
                        }
                    }
                    return athletes;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetAllAthletes] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public Prices GetPrices()
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT * FROM Prices LIMIT 1";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var prices = new Prices
                                    {
                                        ID = Convert.ToInt32(reader["ID"]),
                                        BeginnerWeeklyFee = Convert.ToDecimal(reader["BeginnerWeeklyFee"]),
                                        IntermediateWeeklyFee = Convert.ToDecimal(reader["IntermediateWeeklyFee"]),
                                        EliteWeeklyFee = Convert.ToDecimal(reader["EliteWeeklyFee"]),
                                        PrivateCoachingHourlyRate = Convert.ToDecimal(reader["PrivateCoachingHourlyRate"]),
                                        CompetitionEntryFee = Convert.ToDecimal(reader["CompetitionEntryFee"]),
                                        WeeksPerMonth = Convert.ToInt32(reader["WeeksPerMonth"])
                                    };
                                    return prices;
                                }
                            }
                        }
                    }
                    return new Prices(); // Defaults
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetPrices] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public Athlete? GetAthleteByUserId(int userId)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        string query = @"
                        SELECT a.AthleteID, a.Name, a.TrainingPlan, a.CurrentWeight,
                        a.CompetitionCategory, a.CompetitionsThisMonth, a.PrivateCoachingHours
                        FROM Athletes a
                        WHERE a.UserID = @UserID";

                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@UserID", userId);
                            connection.Open();
                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var athlete = new Athlete
                                    {
                                        AthleteID = Convert.ToInt32(reader["AthleteID"]),
                                        UserID = userId,
                                        Name = reader["Name"]?.ToString() ?? string.Empty,
                                        TrainingPlan = reader["TrainingPlan"]?.ToString() ?? string.Empty,
                                        CurrentWeight = Convert.ToDecimal(reader["CurrentWeight"]),
                                        CompetitionCategory = reader["CompetitionCategory"]?.ToString() ?? string.Empty,
                                        CompetitionsThisMonth = Convert.ToInt32(reader["CompetitionsThisMonth"]),
                                        PrivateCoachingHours = Convert.ToInt32(reader["PrivateCoachingHours"])
                                    };
                                    return athlete;
                                }
                                return null;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.GetAthleteByUserId] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }

        public void UpdatePrices(Prices prices)
        {
            lock (_dbLock)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string query = @"
                            UPDATE Prices
                            SET BeginnerWeeklyFee = @BeginnerWeeklyFee,
                            IntermediateWeeklyFee = @IntermediateWeeklyFee,
                            EliteWeeklyFee = @EliteWeeklyFee,
                            PrivateCoachingHourlyRate = @PrivateCoachingHourlyRate,
                            CompetitionEntryFee = @CompetitionEntryFee,
                            WeeksPerMonth = @WeeksPerMonth
                            WHERE ID = 1";

                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@BeginnerWeeklyFee", prices.BeginnerWeeklyFee);
                            command.Parameters.AddWithValue("@IntermediateWeeklyFee", prices.IntermediateWeeklyFee);
                            command.Parameters.AddWithValue("@EliteWeeklyFee", prices.EliteWeeklyFee);
                            command.Parameters.AddWithValue("@PrivateCoachingHourlyRate", prices.PrivateCoachingHourlyRate);
                            command.Parameters.AddWithValue("@CompetitionEntryFee", prices.CompetitionEntryFee);
                            command.Parameters.AddWithValue("@WeeksPerMonth", prices.WeeksPerMonth);
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatabaseManager.UpdatePrices] Error: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }
    }
}