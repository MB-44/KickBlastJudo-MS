using KickBlastJudo.Data;
using KickBlastJudo.Models;
using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly DatabaseManager _dbManager;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtName = null!;
        private ComboBox cmbTrainingPlan = null!;
        private NumericUpDown nudWeight = null!;
        private ComboBox cmbCompetitionCategory = null!;
        private NumericUpDown nudCompetitions = null!;
        private NumericUpDown nudCoachingHours = null!;
        private Button btnRegister = null!;
        private Button btnBack = null!;

        public RegisterForm()
        {
            _dbManager = new DatabaseManager();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Register - KickBlast Judo";
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(440, 580),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Size = new Size(440, 580),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Title with improved styling
            Label lblTitle = new Label
            {
                Text = "REGISTER NEW ATHLETE",
                Location = new Point(50, 30),
                Size = new Size(340, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtitle
            Label lblSubtitle = new Label
            {
                Text = "Create your athlete account",
                Location = new Point(50, 70),
                Size = new Size(340, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Load user icon
            PictureBox userIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 120)
            };

            try
            {
                string userIconPath = Path.Combine(Application.StartupPath, "Images", "user.png");
                if (File.Exists(userIconPath))
                {
                    userIcon.Image = Image.FromFile(userIconPath);
                }
                else
                {
                    userIcon.Image = CreateFallbackUserIcon();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RegisterForm] Error loading user icon: {ex.Message}");
                userIcon.Image = CreateFallbackUserIcon();
            }

            // Username textbox with modern styling
            txtUsername = new TextBox
            {
                Location = new Point(60, 120),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(64, 64, 64),
                PlaceholderText = "Enter your username"
            };

            Panel usernameUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(320, 1),
                Location = new Point(60, 150)
            };

            // Load password icon
            PictureBox passwordIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 170)
            };

            try
            {
                string passwordIconPath = Path.Combine(Application.StartupPath, "Images", "password.png");
                if (File.Exists(passwordIconPath))
                {
                    passwordIcon.Image = Image.FromFile(passwordIconPath);
                }
                else
                {
                    passwordIcon.Image = CreateFallbackPasswordIcon();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RegisterForm] Error loading password icon: {ex.Message}");
                passwordIcon.Image = CreateFallbackPasswordIcon();
            }

            // Password textbox with modern styling
            txtPassword = new TextBox
            {
                Location = new Point(60, 170),
                Size = new Size(290, 30),
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(64, 64, 64),
                PlaceholderText = "Enter your password"
            };

            // Add show/hide password toggle
            Button btnTogglePassword = new Button
            {
                Size = new Size(30, 30),
                Location = new Point(350, 170),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnTogglePassword.FlatAppearance.MouseDownBackColor = Color.Transparent;

            btnTogglePassword.Text = "👁";
            btnTogglePassword.Click += (s, e) => {
                txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            };
            btnTogglePassword.Font = new Font("Segoe UI", 10);

            Panel passwordUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(320, 1),
                Location = new Point(60, 200)
            };

            // Load name icon
            PictureBox nameIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 220)
            };

            try
            {
                string nameIconPath = Path.Combine(Application.StartupPath, "Images", "name.png");
                if (File.Exists(nameIconPath))
                {
                    nameIcon.Image = Image.FromFile(nameIconPath);
                }
                else
                {
                    nameIcon.Image = CreateFallbackNameIcon();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[RegisterForm] Error loading name icon: {ex.Message}");
                nameIcon.Image = CreateFallbackNameIcon();
            }

            // Name textbox with modern styling
            txtName = new TextBox
            {
                Location = new Point(60, 220),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(64, 64, 64),
                PlaceholderText = "Enter athlete name"
            };

            Panel nameUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(320, 1),
                Location = new Point(60, 250)
            };

            // Training plan combo box with modern styling
            Label lblTrainingPlan = new Label
            {
                Text = "Training Plan",
                Location = new Point(60, 270),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            cmbTrainingPlan = new ComboBox
            {
                Location = new Point(60, 290),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbTrainingPlan.Items.AddRange(new string[] { "Beginner", "Intermediate", "Elite" });
            cmbTrainingPlan.SelectedIndex = 0;

            // Weight numeric up down with modern styling
            Label lblWeight = new Label
            {
                Text = "Current Weight (kg)",
                Location = new Point(60, 330),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudWeight = new NumericUpDown
            {
                Location = new Point(60, 350),
                Size = new Size(150, 30),
                Minimum = 1,
                Maximum = 200,
                DecimalPlaces = 1,
                Increment = 0.5m,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };

            Panel weightUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(60, 380)
            };

            // Competition category combo box with modern styling
            Label lblCategory = new Label
            {
                Text = "Competition Category",
                Location = new Point(230, 330),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            cmbCompetitionCategory = new ComboBox
            {
                Location = new Point(230, 350),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbCompetitionCategory.Items.AddRange(new string[] { "No Competition", "Flyweight", "Lightweight", "Light-Middleweight", "Middleweight", "Light-Heavyweight", "Heavyweight" });
            cmbCompetitionCategory.SelectedIndex = 0;

            // Competitions numeric up down with modern styling
            Label lblCompetitions = new Label
            {
                Text = "Competitions This Month",
                Location = new Point(60, 400),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudCompetitions = new NumericUpDown
            {
                Location = new Point(60, 420),
                Size = new Size(150, 30),
                Minimum = 0,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };

            Panel competitionsUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(60, 450)
            };

            // Coaching hours numeric up down with modern styling
            Label lblCoaching = new Label
            {
                Text = "Private Coaching Hours",
                Location = new Point(230, 400),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudCoachingHours = new NumericUpDown
            {
                Location = new Point(230, 420),
                Size = new Size(150, 30),
                Minimum = 0,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };

            Panel coachingUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(230, 450)
            };

            // Create Register button with modern styling
            btnRegister = new Button
            {
                Text = "REGISTER",
                Location = new Point(230, 480),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += async (sender, e) => await BtnRegister_Click(sender, e);

            // Hover effects for register button
            btnRegister.MouseEnter += (sender, e) =>
            {
                btnRegister.BackColor = Color.FromArgb(0, 86, 210);
            };
            btnRegister.MouseLeave += (sender, e) =>
            {
                btnRegister.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Create Back button
            btnBack = new Button
            {
                Text = "BACK",
                Location = new Point(60, 480),
                Size = new Size(150, 40),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 123, 255),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(0, 123, 255);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.Click += (sender, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            btnBack.MouseEnter += (sender, e) =>
            {
                btnBack.BackColor = Color.FromArgb(245, 245, 255);
            };
            btnBack.MouseLeave += (sender, e) =>
            {
                btnBack.BackColor = Color.White;
            };

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] {
        lblTitle, lblSubtitle,
        userIcon, txtUsername, usernameUnderline,
        passwordIcon, txtPassword, btnTogglePassword, passwordUnderline,
        nameIcon, txtName, nameUnderline,
        lblTrainingPlan, cmbTrainingPlan,
        lblWeight, nudWeight, weightUnderline,
        lblCategory, cmbCompetitionCategory,
        lblCompetitions, nudCompetitions, competitionsUnderline,
        lblCoaching, nudCoachingHours, coachingUnderline,
        btnRegister, btnBack
    });

            // ==========================================
            // NEW: Connect the training plan event handler
            // ==========================================
            cmbTrainingPlan.SelectedIndexChanged += CmbTrainingPlan_SelectedIndexChanged;
            CmbTrainingPlan_SelectedIndexChanged(this, EventArgs.Empty); // Trigger on load

            // Add main panel to form
            this.Controls.Add(mainPanel);
            this.AcceptButton = btnRegister;

            // Bring main panel to front
            mainPanel.BringToFront();
        }

        private Image CreateFallbackUserIcon()
        {
            // Create a simple user icon programmatically
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(0, 123, 255), 2))
                {
                    g.DrawEllipse(pen, 2, 2, 16, 16);
                    g.DrawLine(pen, 6, 14, 14, 14);
                    g.DrawLine(pen, 10, 16, 10, 20);
                }
            }
            return bmp;
        }

        private Image CreateFallbackPasswordIcon()
        {
            // Create a simple lock icon programmatically
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(0, 123, 255), 2))
                {
                    g.DrawRectangle(pen, 4, 8, 12, 10);
                    g.DrawEllipse(pen, 7, 4, 6, 6);
                }
            }
            return bmp;
        }

        private Image CreateFallbackNameIcon()
        {
            // Create a simple name icon programmatically
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(0, 123, 255), 2))
                {
                    g.DrawLine(pen, 5, 5, 15, 5);  // Top line
                    g.DrawLine(pen, 5, 10, 15, 10); // Middle line
                    g.DrawLine(pen, 5, 15, 15, 15); // Bottom line
                }
            }
            return bmp;
        }

        // RoundedPanel class for rounded corners
        public class RoundedPanel : Panel
        {
            private int borderRadius = 10;

            public RoundedPanel(int borderRadius = 10)
            {
                this.borderRadius = borderRadius;
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height);
                using (GraphicsPath path = CreateRoundedRectangle(bounds, borderRadius))
                using (Pen pen = new Pen(this.Parent?.BackColor ?? this.BackColor, 2))
                {
                    this.Region = new Region(path);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            }

            private GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90);
                path.AddArc(bounds.X + bounds.Width - radius, bounds.Y, radius, radius, 270, 90);
                path.AddArc(bounds.X + bounds.Width - radius, bounds.Y + bounds.Height - radius, radius, radius, 0, 90);
                path.AddArc(bounds.X, bounds.Y + bounds.Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        private async Task BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            string name = txtName.Text.Trim();
            string? trainingPlan = cmbTrainingPlan.SelectedItem?.ToString();
            decimal currentWeight = nudWeight.Value;
            string? competitionCategory = cmbCompetitionCategory.SelectedItem?.ToString();
            int competitionsThisMonth = (int)nudCompetitions.Value;
            int privateCoachingHours = (int)nudCoachingHours.Value;

            // Validate input
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a valid athlete name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(trainingPlan))
            {
                MessageBox.Show("Please select a training plan.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (currentWeight <= 0)
            {
                MessageBox.Show("Please enter a valid weight greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(competitionCategory))
            {
                MessageBox.Show("Please select a competition category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trainingPlan == "Beginner" && competitionCategory != "No Competition")
            {
                MessageBox.Show("Beginner athletes cannot have a competition category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (privateCoachingHours > 5 && privateCoachingHours > 0)
            {
                MessageBox.Show("Maximum 5 hours of private coaching allowed per week.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trainingPlan == "Beginner" && competitionsThisMonth > 0)
            {
                MessageBox.Show("Beginner athletes cannot enter competitions.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            

            try
            {
                btnRegister.Enabled = false;
                btnRegister.Text = "PROCESSING...";

                // Check if username already exists
                int existingUserId = await Task.Run(() => _dbManager.GetUserIdByUsername(username));
                if (existingUserId > 0)
                {
                    MessageBox.Show("Username already exists. Please choose a different username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create a User object with hashed password
                var user = new User
                {
                    Username = username,
                    Password = Security.HashPassword(txtPassword.Text.Trim()),
                    Role = "Client"
                };

                // Create Athlete object
                var athlete = new Athlete
                {
                    UserID = 0,
                    AthleteID = 0,
                    Name = name,
                    TrainingPlan = trainingPlan,
                    CurrentWeight = currentWeight,
                    CompetitionCategory = competitionCategory,
                    CompetitionsThisMonth = competitionsThisMonth,
                    PrivateCoachingHours = privateCoachingHours
                };

                // Save the athlete to the database
                await Task.Run(() => _dbManager.SaveAthlete(athlete, user));

                // Success message
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (InvalidOperationException ex)
            {
                // Handle any other InvalidOperationException (e.g., from CreateUser)
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint)
            {
                // Handle database constraint errors (redundant but kept for robustness)
                MessageBox.Show("Username already exists. Please choose another username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // General error handling
                MessageBox.Show($"Registration failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable the register button and reset text
                btnRegister.Enabled = true;
                btnRegister.Text = "REGISTER";
            }
        }

        private void CmbTrainingPlan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isBeginner = cmbTrainingPlan?.SelectedItem?.ToString() == "Beginner";

            if (cmbCompetitionCategory != null)
            {
                cmbCompetitionCategory.Enabled = !isBeginner;
                if (isBeginner)
                {
                    cmbCompetitionCategory.SelectedItem = "No Competition";
                }
            }

            if (nudCompetitions != null)
            {
                nudCompetitions.Enabled = !isBeginner;
                if (isBeginner)
                {
                    nudCompetitions.Value = 0;
                }
            }
        }
    }
}