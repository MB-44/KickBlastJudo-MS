using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace KickBlastJudo.Data
{
    public class DatabaseInitializer
    {
        private readonly string dbFilePath = "KickBlastJudo.db";
        private readonly string sqlFilePath = "Data/KickBlastJudo.sql";
        private readonly string connectionString = "Data Source=KickBlastJudo.db;Version=3;";

        public void EnsureDatabaseCreated()
        {
            if (!File.Exists(dbFilePath))
            {
                try
                {
                    SQLiteConnection.CreateFile(dbFilePath);
                    RunSchemaScript();
                    MessageBox.Show("Database created and tables initialized successfully.", "Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database initialization failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (!TableExists("Users"))
            {
                try
                {
                    RunSchemaScript();
                    MessageBox.Show("Database tables initialized.", "Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Table initialization failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Debug.WriteLine("[DatabaseInitializer.EnsureDatabaseCreated] DB already initialized");
            }
        }

        private bool TableExists(string tableName)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new SQLiteCommand($"SELECT name FROM sqlite_master WHERE type='table' AND name=@name", connection))
                {
                    cmd.Parameters.AddWithValue("@name", tableName);
                    var result = cmd.ExecuteScalar();
                    var exists = result != null && result.ToString() == tableName;
                    return exists;
                }
            }
        }

        private void RunSchemaScript()
        {
            string sqlScript = File.ReadAllText(sqlFilePath);

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new SQLiteCommand(connection))
                {
                    string[] commands = sqlScript.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    int commandCount = 0;
                    foreach (string command in commands)
                    {
                        string trimmed = command.Trim();
                        if (!string.IsNullOrWhiteSpace(trimmed))
                        {
                            cmd.CommandText = trimmed;
                            cmd.ExecuteNonQuery();
                            commandCount++;
                        }
                    }
                }
            }
        }
    }
}
