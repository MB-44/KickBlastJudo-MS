using KickBlastJudo.Data;
using KickBlastJudo.Forms;
using KickBlastJudo.Logic;
using KickBlastJudo.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class AthleteDashboard : Form
    {
        private Athlete _athlete;
        private readonly DatabaseManager dbManager;
        private readonly Calculator calculator;

        private Label lblHeader = null!;
        private Label lblOutput = null!;
        private Panel infoPanel = null!;
        private Label lblTrainingPlan = null!;
        private Label lblWeight = null!;
        private Label lblCategory = null!;
        private Label lblCompetitions = null!;

        public AthleteDashboard(Athlete athlete)
        {
            _athlete = athlete;
            dbManager = new DatabaseManager();
            calculator = new Calculator();
            InitializeComponent();
            LoadAthleteData();
            DisplayCosts();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Athlete Dashboard - KickBlast Judo";
            this.Size = new Size(750, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(690, 580),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Size = new Size(690, 580),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Header with improved styling
            this.lblHeader = new Label
            {
                Text = $"WELCOME, {_athlete.Name.ToUpper()}",
                Location = new Point(50, 30),
                Size = new Size(500, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Logout button in top-right corner
            RoundedButton btnLogout = new RoundedButton(5)
            {
                Text = "LOGOUT",
                Location = new Point(570, 30),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            // Hover effects for logout button
            btnLogout.MouseEnter += (sender, e) => 
            {
                btnLogout.BackColor = Color.FromArgb(200, 35, 51);
            };
            btnLogout.MouseLeave += (sender, e) => 
            {
                btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            };

            // Info panel with rounded corners
            infoPanel = new RoundedPanel(10)
            {
                Location = new Point(50, 80),
                Size = new Size(590, 160),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Load athlete icon
            PictureBox athleteIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(40, 40),
                Location = new Point(20, 20)
            };

            try
            {
                string athleteIconPath = Path.Combine(Application.StartupPath, "Images", "athlete.png");
                if (File.Exists(athleteIconPath))
                {
                    athleteIcon.Image = Image.FromFile(athleteIconPath);
                }
                else
                {
                    athleteIcon.Image = CreateFallbackAthleteIcon();
                }
            }
            catch (Exception)
            {
                // If loading the image fails for any reason, create a fallback icon.
                athleteIcon.Image = CreateFallbackAthleteIcon();
            }

            this.lblTrainingPlan = new Label
            {
                Text = $"Training Plan: {_athlete.TrainingPlan}",
                Location = new Point(70, 20),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            this.lblWeight = new Label
            {
                Text = $"Current Weight: {_athlete.CurrentWeight:F1} kg",
                Location = new Point(70, 50),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            this.lblCategory = new Label
            {
                Text = $"Competition Category: {_athlete.CompetitionCategory}",
                Location = new Point(70, 80),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            this.lblCompetitions = new Label
            {
                Text = $"Competitions This Month: {_athlete.CompetitionsThisMonth}",
                Location = new Point(70, 110),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            // Add controls to infoPanel
            infoPanel.Controls.AddRange(new Control[] { athleteIcon, this.lblTrainingPlan, this.lblWeight, this.lblCategory, this.lblCompetitions });

            // Button to update athlete details
            RoundedButton btnUpdateDetails = new RoundedButton(5)
            {
                Text = "UPDATE DETAILS",
                Location = new Point(50, 260),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdateDetails.FlatAppearance.BorderSize = 0;
            btnUpdateDetails.Click += BtnUpdateDetails_Click;

            // Hover effects for update button
            btnUpdateDetails.MouseEnter += (sender, e) => 
            {
                btnUpdateDetails.BackColor = Color.FromArgb(0, 86, 210);
            };
            btnUpdateDetails.MouseLeave += (sender, e) => 
            {
                btnUpdateDetails.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Button to view training fees
            // RoundedButton btnViewTrainingFees = new RoundedButton(5)
            // {
            //     Text = "VIEW TRAINING FEES",
            //     Location = new Point(250, 260),
            //     Size = new Size(180, 40),
            //     BackColor = Color.FromArgb(40, 167, 69),
            //     ForeColor = Color.White,
            //     FlatStyle = FlatStyle.Flat,
            //     Font = new Font("Segoe UI", 10, FontStyle.Bold),
            //     Cursor = Cursors.Hand
            // };
            // btnViewTrainingFees.FlatAppearance.BorderSize = 0;
            // btnViewTrainingFees.Click += BtnViewTrainingFees_Click;

            // // Hover effects for training fees button
            // btnViewTrainingFees.MouseEnter += (sender, e) => 
            // {
            //     btnViewTrainingFees.BackColor = Color.FromArgb(33, 136, 56);
            // };
            // btnViewTrainingFees.MouseLeave += (sender, e) => 
            // {
            //     btnViewTrainingFees.BackColor = Color.FromArgb(40, 167, 69);
            // };

            // Button for history
            RoundedButton btnViewHistory = new RoundedButton(5)
            {
                Text = "VIEW HISTORY",
                Location = new Point(450, 260),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnViewHistory.FlatAppearance.BorderSize = 0;
            btnViewHistory.Click += BtnViewHistory_Click;

            // Hover effects for history button
            btnViewHistory.MouseEnter += (sender, e) => 
            {
                btnViewHistory.BackColor = Color.FromArgb(84, 91, 98);
            };
            btnViewHistory.MouseLeave += (sender, e) => 
            {
                btnViewHistory.BackColor = Color.FromArgb(108, 117, 125);
            };

            // Button for resetting password
            RoundedButton btnResetPassword = new RoundedButton(5)
            {
                Text = "RESET PASSWORD",
                Location = new Point(50, 310),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.Click += BtnResetPassword_Click;

            // Hover effects for reset password button
            btnResetPassword.MouseEnter += (sender, e) => 
            {
                btnResetPassword.BackColor = Color.FromArgb(220, 160, 0);
            };
            btnResetPassword.MouseLeave += (sender, e) => 
            {
                btnResetPassword.BackColor = Color.FromArgb(255, 193, 7);
            };

            // Output panel with rounded corners 
            RoundedPanel outputPanel = new RoundedPanel(10)
            {
                Location = new Point(50, 360),
                Size = new Size(590, 200),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            this.lblOutput = new Label
            {
                Location = new Point(15, 15),
                Size = new Size(560, 170),
                Font = new Font("Consolas", 10),
                ForeColor = Color.FromArgb(64, 64, 64),
                TextAlign = ContentAlignment.TopLeft
            };

            outputPanel.Controls.Add(this.lblOutput);

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] { 
                this.lblHeader, btnLogout, infoPanel, btnUpdateDetails, btnViewHistory, btnResetPassword, outputPanel 
            });

            // Add main panel to form
            this.Controls.Add(mainPanel);

            // Bring main panel to front
            mainPanel.BringToFront();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            // Show confirmation dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?", 
                "Confirm Logout", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                // Close the current dashboard
                this.Hide();
                
                // Show the login form
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            Debug.WriteLine(_athlete.UserID);
            using var resetPasswordForm = new ResetPasswordForm(_athlete.UserID);
            if (resetPasswordForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Password reset successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private Image CreateFallbackAthleteIcon()
        {
            // Create a simple athlete icon programmatically
            Bitmap bmp = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 123, 255)))
                {
                    g.FillEllipse(brush, 5, 5, 30, 30);
                }
                using (Pen pen = new Pen(Color.White, 2))
                {
                    g.DrawLine(pen, 15, 20, 25, 20); 
                    g.DrawLine(pen, 20, 15, 20, 25); 
                    g.DrawEllipse(pen, 15, 10, 10, 10); 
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

        // RoundedButton class for rounded corners
        public class RoundedButton : Button
        {
            private int borderRadius = 5;

            public RoundedButton(int borderRadius = 5)
            {
                this.borderRadius = borderRadius;
                this.FlatStyle = FlatStyle.Flat;
                this.FlatAppearance.BorderSize = 0;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height);
                using (GraphicsPath path = CreateRoundedRectangle(bounds, borderRadius))
                {
                    this.Region = new Region(path);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    if (this.FlatStyle == FlatStyle.Flat)
                    {
                        using (Pen pen = new Pen(this.BackColor, 1))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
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

        private void LoadAthleteData()
        {
            // Refresh the labels with the current data
            this.lblHeader.Text = $"WELCOME, {_athlete.Name.ToUpper()}";
            this.lblTrainingPlan.Text = $"Training Plan: {_athlete.TrainingPlan}";
            this.lblWeight.Text = $"Current Weight: {_athlete.CurrentWeight:F1} kg";
            this.lblCategory.Text = $"Competition Category: {_athlete.CompetitionCategory}";
            this.lblCompetitions.Text = $"Competitions This Month: {_athlete.CompetitionsThisMonth}";
        }

        private void DisplayCosts()
        {
            try
            {
                var costs = calculator.CalculateTrainingCosts(_athlete);
                var weightStatus = calculator.CheckWeightCategory(_athlete);

                this.lblOutput.Text = $@"Monthly Fee Breakdown (Updated):
                Training Cost: {costs.TrainingCost:F2} LKR
                Coaching Cost: {costs.CoachingCost:F2} LKR
                Competition Cost: {costs.CompetitionCost:F2} LKR
                ----------------------------------------
                Total Cost: {costs.TotalCost:F2} LKR

                Weight Comparison:
                {weightStatus}";
            }
            catch (Exception ex)
            {
                this.lblOutput.Text = $"Error loading costs: {ex.Message}";
            }
        }

        private void BtnUpdateDetails_Click(object? sender, EventArgs e)
        {
            using var editForm = new EditAthleteForm(_athlete);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Fetch updated athlete from DB to ensure fresh data
                var updatedAthlete = dbManager.GetAthleteByUserId(_athlete.UserID);
                if (updatedAthlete != null)
                {
                    _athlete = updatedAthlete;
                }
                LoadAthleteData();  
                DisplayCosts();     
            }
        }

        private void BtnViewTrainingFees_Click(object? sender, EventArgs e)
        {
            DisplayCosts();
        }

        private void BtnViewHistory_Click(object? sender, EventArgs e)
        {
            using var historyForm = new AthleteHistoryForm(_athlete.AthleteID);
            historyForm.ShowDialog();
        }
    }
}
