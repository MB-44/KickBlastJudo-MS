using KickBlastJudo.Data;
using KickBlastJudo.Models;
using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class AddAthleteForm : Form
    {
        private readonly DatabaseManager _dbManager;
        private TextBox? txtName;
        private ComboBox? cmbTrainingPlan;
        private NumericUpDown? nudWeight;
        private ComboBox? cmbCompetitionCategory;
        private NumericUpDown? nudCompetitions;
        private NumericUpDown? nudCoachingHours;
        private Button? btnSave;

        public AddAthleteForm()
        {
            _dbManager = new DatabaseManager();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Add Athlete - KickBlast Judo";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(440, 480),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(220, 220, 220),
                Size = new Size(440, 480),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            Label lblTitle = new Label
            {
                Text = "ADD NEW ATHLETE",
                Location = new Point(30, 25),
                Size = new Size(380, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            RoundedPanel inputPanel = new RoundedPanel(10)
            {
                Location = new Point(30, 80),
                Size = new Size(380, 320),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            Label lblName = new Label
            {
                Text = "Athlete Name",
                Location = new Point(20, 20),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            txtName = new RoundedTextBox(5)
            {
                Location = new Point(150, 20),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Padding = new Padding(8, 5, 8, 5)
            };

            Label lblTrainingPlan = new Label
            {
                Text = "Training Plan",
                Location = new Point(20, 60),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            cmbTrainingPlan = new RoundedComboBox(5)
            {
                Location = new Point(150, 60),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White
            };
            cmbTrainingPlan.Items.AddRange(new string[] { "Beginner", "Intermediate", "Elite" });
            cmbTrainingPlan.SelectedIndex = 0;

            Label lblWeight = new Label
            {
                Text = "Weight (kg)",
                Location = new Point(20, 100),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            nudWeight = new RoundedNumericUpDown(5)
            {
                Location = new Point(150, 100),
                Size = new Size(120, 25),
                Minimum = 1,
                Maximum = 200,
                DecimalPlaces = 1,
                Increment = 0.5m,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblCategory = new Label
            {
                Text = "Competition Category",
                Location = new Point(20, 140),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            cmbCompetitionCategory = new RoundedComboBox(5)
            {
                Location = new Point(150, 140),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White
            };
            cmbCompetitionCategory.Items.AddRange(new string[] { "No Competition", "Flyweight", "Lightweight", "Light-Middleweight", "Middleweight", "Light-Heavyweight", "Heavyweight" });
            cmbCompetitionCategory.SelectedIndex = 0;

            Label lblCompetitions = new Label
            {
                Text = "Competitions/Month",
                Location = new Point(20, 180),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            nudCompetitions = new RoundedNumericUpDown(5)
            {
                Location = new Point(150, 180),
                Size = new Size(120, 25),
                Minimum = 0,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblCoaching = new Label
            {
                Text = "Coaching Hours",
                Location = new Point(20, 220),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            nudCoachingHours = new RoundedNumericUpDown(5)
            {
                Location = new Point(150, 220),
                Size = new Size(120, 25),
                Minimum = 0,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            inputPanel.Controls.AddRange(new Control[] {
        lblName, txtName, lblTrainingPlan, cmbTrainingPlan, lblWeight, nudWeight,
        lblCategory, cmbCompetitionCategory, lblCompetitions, nudCompetitions,
        lblCoaching, nudCoachingHours
    });
            cmbTrainingPlan.SelectedIndexChanged += CmbTrainingPlan_SelectedIndexChanged;
            CmbTrainingPlan_SelectedIndexChanged(this, EventArgs.Empty);

            RoundedButton btnSave = new RoundedButton(5)
            {
                Text = "SAVE ATHLETE",
                Location = new Point(30, 410),
                Size = new Size(380, 40),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += async (sender, e) => await BtnSave_Click(sender, e);

            btnSave.MouseEnter += (sender, e) =>
            {
                btnSave.BackColor = Color.FromArgb(33, 136, 56);
            };
            btnSave.MouseLeave += (sender, e) =>
            {
                btnSave.BackColor = Color.FromArgb(40, 167, 69);
            };

            mainPanel.Controls.AddRange(new Control[] { lblTitle, inputPanel, btnSave });

            this.Controls.Add(mainPanel);

            mainPanel.BringToFront();
        }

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

        
        public class RoundedTextBox : TextBox
        {
            private int borderRadius = 5;

            public RoundedTextBox(int borderRadius = 5)
            {
                this.borderRadius = borderRadius;
                this.BorderStyle = BorderStyle.None;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height);
                using (GraphicsPath path = CreateRoundedRectangle(bounds, borderRadius))
                {
                    this.Region = new Region(path);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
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

        public class RoundedComboBox : ComboBox
        {
            private int borderRadius = 5;

            public RoundedComboBox(int borderRadius = 5)
            {
                this.borderRadius = borderRadius;
                this.FlatStyle = FlatStyle.Flat;
                this.DrawMode = DrawMode.OwnerDrawFixed;
            }

            protected override void OnDrawItem(DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                
                e.DrawBackground();
                string text = this.Items[e.Index]?.ToString() ?? string.Empty;
                Font font = e.Font ?? this.Font;
                using (SolidBrush brush = new SolidBrush(e.ForeColor))
                {
                    e.Graphics.DrawString(text, font, brush, e.Bounds);
                }
                e.DrawFocusRectangle();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height);
                using (GraphicsPath path = CreateRoundedRectangle(bounds, borderRadius))
                {
                    this.Region = new Region(path);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
                
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 100, 100)))
                {
                    e.Graphics.FillPolygon(brush, new Point[] { 
                        new Point(this.Width - 15, this.Height / 2 - 2), 
                        new Point(this.Width - 10, this.Height / 2 + 3), 
                        new Point(this.Width - 5, this.Height / 2 - 2) 
                    });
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

        public class RoundedNumericUpDown : NumericUpDown
        {
            private int borderRadius = 5;

            public RoundedNumericUpDown(int borderRadius = 5)
            {
                this.borderRadius = borderRadius;
                this.BorderStyle = BorderStyle.None;
                this.Controls[0].Visible = false; // Hide the default buttons
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle bounds = new Rectangle(0, 0, this.Width, this.Height);
                using (GraphicsPath path = CreateRoundedRectangle(bounds, borderRadius))
                {
                    this.Region = new Region(path);
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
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

        private async Task BtnSave_Click(object? sender, EventArgs e)
        {
            if (txtName == null || cmbTrainingPlan == null || nudWeight == null || cmbCompetitionCategory == null || nudCompetitions == null || nudCoachingHours == null)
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
            
            
            int existingUserId = await Task.Run(() => _dbManager.GetUserIdByUsername(name));
            if (existingUserId > 0)
                {
                    MessageBox.Show("Username already exists. Please choose a different username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            try
            {
                if (sender is Button button) button.Enabled = false;

                var user = new User
                {
                    Username = name,
                    Password = Security.HashPassword("defaultPassword"),
                    Role = "Client"
                };

                var athlete = new Athlete
                {
                    Name = name,
                    TrainingPlan = trainingPlan,
                    CurrentWeight = currentWeight,
                    CompetitionCategory = competitionCategory,
                    CompetitionsThisMonth = competitionsThisMonth,
                    PrivateCoachingHours = privateCoachingHours
                };

                await Task.Run(() => _dbManager.SaveAthlete(athlete, user));
                MessageBox.Show("Athlete added successfully! The default password is 'defaultPassword'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Busy)
            {
                MessageBox.Show("The database is currently busy. Please try again.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sender is Button button) button.Enabled = true;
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