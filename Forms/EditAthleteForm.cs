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
    public partial class EditAthleteForm : Form
    {
        private readonly Athlete _athlete;
        private readonly DatabaseManager _dbManager;
        private TextBox? txtName;
        private ComboBox? cmbTrainingPlan;
        private NumericUpDown? nudWeight;
        private ComboBox? cmbCompetitionCategory;
        private NumericUpDown? nudCompetitions;
        private NumericUpDown? nudCoachingHours;
        private Button? btnSave;
        private Button? btnCancel;

        public EditAthleteForm(Athlete athlete)
        {
            _athlete = athlete ?? throw new ArgumentNullException(nameof(athlete));
            _dbManager = new DatabaseManager();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Edit Athlete - KickBlast Judo";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(440, 480),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Size = new Size(440, 480),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Title with improved styling
            Label lblTitle = new Label
            {
                Text = "EDIT ATHLETE DETAILS",
                Location = new Point(50, 20),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtitle
            Label lblSubtitle = new Label
            {
                Text = $"Editing: {_athlete.Name}",
                Location = new Point(50, 50),
                Size = new Size(340, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Load name icon
            PictureBox nameIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 90)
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
                Debug.WriteLine($"[EditAthleteForm] Error loading name icon: {ex.Message}");
                nameIcon.Image = CreateFallbackNameIcon();
            }

            // Name textbox with modern styling
            txtName = new TextBox
            {
                Location = new Point(60, 90),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(64, 64, 64),
                Text = _athlete.Name
            };

            Panel nameUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(320, 1),
                Location = new Point(60, 120)
            };

            // Training plan combo box with modern styling
            Label lblTrainingPlan = new Label
            {
                Text = "Training Plan",
                Location = new Point(60, 130),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            cmbTrainingPlan = new ComboBox
            {
                Location = new Point(60, 150),
                Size = new Size(320, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbTrainingPlan.Items.AddRange(new string[] { "Beginner", "Intermediate", "Elite" });
            cmbTrainingPlan.SelectedItem = _athlete.TrainingPlan ?? "Beginner";

            // Weight numeric up down with modern styling
            Label lblWeight = new Label
            {
                Text = "Current Weight (kg)",
                Location = new Point(60, 190),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudWeight = new NumericUpDown
            {
                Location = new Point(60, 210),
                Size = new Size(150, 30),
                Minimum = 1,
                Maximum = 200,
                DecimalPlaces = 1,
                Increment = 0.5m,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                Value = Math.Max(1, Math.Min(200, _athlete.CurrentWeight))
            };

            Panel weightUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(60, 240)
            };

            // Competition category combo box with modern styling
            Label lblCategory = new Label
            {
                Text = "Competition Category",
                Location = new Point(230, 190),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            cmbCompetitionCategory = new ComboBox
            {
                Location = new Point(230, 210),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbCompetitionCategory.Items.AddRange(new string[] { "No Competition", "Flyweight", "Lightweight", "Light-Middleweight", "Middleweight", "Light-Heavyweight", "Heavyweight" });
            cmbCompetitionCategory.SelectedItem = _athlete.CompetitionCategory ?? "Flyweight";

            // Competitions numeric up down with modern styling
            Label lblCompetitions = new Label
            {
                Text = "Competitions This Month",
                Location = new Point(60, 260),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudCompetitions = new NumericUpDown
            {
                Location = new Point(60, 280),
                Size = new Size(150, 30),
                Minimum = 0,
                Maximum = 10,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                Value = _athlete.CompetitionsThisMonth
            };

            Panel competitionsUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(60, 310)
            };

            // Coaching hours numeric up down with modern styling
            Label lblCoaching = new Label
            {
                Text = "Private Coaching Hours",
                Location = new Point(230, 260),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(64, 64, 64)
            };

            nudCoachingHours = new NumericUpDown
            {
                Location = new Point(230, 280),
                Size = new Size(150, 30),
                Minimum = 0,
                Maximum = 5,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                Value = _athlete.PrivateCoachingHours
            };

            Panel coachingUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(150, 1),
                Location = new Point(230, 310)
            };

            // Create Save button with modern styling
            btnSave = new Button
            {
                Text = "SAVE CHANGES",
                Location = new Point(230, 350),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += async (sender, e) => await BtnSave_Click(sender, e);

            // Hover effects for save button
            btnSave.MouseEnter += (sender, e) =>
            {
                btnSave.BackColor = Color.FromArgb(0, 86, 210);
            };
            btnSave.MouseLeave += (sender, e) =>
            {
                btnSave.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Create Cancel button
            btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(60, 350),
                Size = new Size(150, 40),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(108, 117, 125),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(108, 117, 125);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.Click += (sender, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            btnCancel.MouseEnter += (sender, e) =>
            {
                btnCancel.BackColor = Color.FromArgb(248, 249, 250);
            };
            btnCancel.MouseLeave += (sender, e) =>
            {
                btnCancel.BackColor = Color.White;
            };

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] {
        lblTitle, lblSubtitle,
        nameIcon, txtName, nameUnderline,
        lblTrainingPlan, cmbTrainingPlan,
        lblWeight, nudWeight, weightUnderline,
        lblCategory, cmbCompetitionCategory,
        lblCompetitions, nudCompetitions, competitionsUnderline,
        lblCoaching, nudCoachingHours, coachingUnderline,
        btnSave, btnCancel
    });

            // ==========================================
            // NEW: Connect the training plan event handler
            // ==========================================
            cmbTrainingPlan.SelectedIndexChanged += CmbTrainingPlan_SelectedIndexChanged;
            CmbTrainingPlan_SelectedIndexChanged(this, EventArgs.Empty); // Trigger on load

            // Add main panel to form
            this.Controls.Add(mainPanel);
            this.AcceptButton = btnSave; // Allow Enter key to trigger save
            this.CancelButton = btnCancel; // Allow Escape key to trigger cancel

            // Bring main panel to front
            mainPanel.BringToFront();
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

        private async Task BtnSave_Click(object? sender, EventArgs e)
        {
            if (btnSave == null || txtName == null || cmbTrainingPlan == null || nudWeight == null ||
                cmbCompetitionCategory == null || nudCompetitions == null || nudCoachingHours == null)
            {
                MessageBox.Show("An error occurred: form components are not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                btnSave.Enabled = false;
                btnSave.Text = "SAVING...";

                _athlete.Name = name;
                _athlete.TrainingPlan = trainingPlan;
                _athlete.CurrentWeight = currentWeight;
                _athlete.CompetitionCategory = competitionCategory;
                _athlete.CompetitionsThisMonth = competitionsThisMonth;
                _athlete.PrivateCoachingHours = privateCoachingHours;

                // Log the values being sent
                Debug.WriteLine($"[EditAthleteForm.BtnSave_Click] Updating athlete (ID: {_athlete.AthleteID}): " +
                                $"Name={_athlete.Name}, TrainingPlan={_athlete.TrainingPlan}, " +
                                $"CurrentWeight={_athlete.CurrentWeight}, CompetitionCategory={_athlete.CompetitionCategory}, " +
                                $"CompetitionsThisMonth={_athlete.CompetitionsThisMonth}, PrivateCoachingHours={_athlete.PrivateCoachingHours}");

                await Task.Run(() => _dbManager.UpdateAthlete(_athlete));
                MessageBox.Show("Athlete updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Busy)
            {
                MessageBox.Show("The database is currently busy. Please try again.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EditAthleteForm.BtnSave_Click] Error updating athlete (ID: {_athlete.AthleteID}): {ex.Message}\nStack Trace: {ex.StackTrace}");
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btnSave != null)
                {
                    btnSave.Enabled = true;
                    btnSave.Text = "SAVE CHANGES";
                }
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