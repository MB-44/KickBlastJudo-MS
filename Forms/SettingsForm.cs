using KickBlastJudo.Data;
using KickBlastJudo.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly DatabaseManager _dbManager;
        private NumericUpDown nudBeginnerFee = null!;
        private NumericUpDown nudIntermediateFee = null!;
        private NumericUpDown nudEliteFee = null!;
        private NumericUpDown nudCoachingRate = null!;
        private NumericUpDown nudCompetitionFee = null!;
        private NumericUpDown nudWeeksPerMonth = null!;
        private Button btnSavePrices = null!;

        public SettingsForm()
        {
            _dbManager = new DatabaseManager();
            InitializeComponent();
            LoadPrices();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Update Prices - KickBlast Judo";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(440, 430),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(220, 220, 220),
                Size = new Size(440, 430),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Header with improved styling
            Label lblTitle = new Label
            {
                Text = "PRICING SETTINGS",
                Location = new Point(30, 25),
                Size = new Size(380, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Create input panel with rounded corners
            RoundedPanel inputPanel = new RoundedPanel(10)
            {
                Location = new Point(30, 80),
                Size = new Size(380, 280),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Create and style input controls
            Label lblBeginner = new Label 
            { 
                Text = "Beginner Weekly Fee", 
                Location = new Point(20, 20), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudBeginnerFee = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 20), 
                Size = new Size(120, 25), 
                Minimum = 0, 
                Maximum = 1000, 
                DecimalPlaces = 2, 
                Increment = 0.5m, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblIntermediate = new Label 
            { 
                Text = "Intermediate Weekly Fee", 
                Location = new Point(20, 60), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudIntermediateFee = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 60), 
                Size = new Size(120, 25), 
                Minimum = 0, 
                Maximum = 1000, 
                DecimalPlaces = 2, 
                Increment = 0.5m, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblElite = new Label 
            { 
                Text = "Elite Weekly Fee", 
                Location = new Point(20, 100), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudEliteFee = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 100), 
                Size = new Size(120, 25), 
                Minimum = 0, 
                Maximum = 1000, 
                DecimalPlaces = 2, 
                Increment = 0.5m, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblCoaching = new Label 
            { 
                Text = "Coaching Hourly Rate", 
                Location = new Point(20, 140), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudCoachingRate = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 140), 
                Size = new Size(120, 25), 
                Minimum = 0, 
                Maximum = 500, 
                DecimalPlaces = 2, 
                Increment = 0.5m, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblCompetition = new Label 
            { 
                Text = "Competition Entry Fee", 
                Location = new Point(20, 180), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudCompetitionFee = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 180), 
                Size = new Size(120, 25), 
                Minimum = 0, 
                Maximum = 1000, 
                DecimalPlaces = 2, 
                Increment = 0.5m, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            Label lblWeeks = new Label 
            { 
                Text = "Weeks Per Month", 
                Location = new Point(20, 220), 
                Size = new Size(150, 25), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            
            nudWeeksPerMonth = new RoundedNumericUpDown(5) 
            { 
                Location = new Point(200, 220), 
                Size = new Size(120, 25), 
                Minimum = 1, 
                Maximum = 5, 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White
            };

            // Add controls to input panel
            inputPanel.Controls.AddRange(new Control[] { 
                lblBeginner, nudBeginnerFee, lblIntermediate, nudIntermediateFee, 
                lblElite, nudEliteFee, lblCoaching, nudCoachingRate, 
                lblCompetition, nudCompetitionFee, lblWeeks, nudWeeksPerMonth
            });

            // Create save button with rounded corners
            RoundedButton btnSavePrices = new RoundedButton(5)
            {
                Text = "SAVE CHANGES",
                Location = new Point(30, 370),
                Size = new Size(380, 40),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSavePrices.FlatAppearance.BorderSize = 0;
            btnSavePrices.Click += async (sender, e) => await BtnSavePrices_Click(sender, e);

            // Hover effects for save button
            btnSavePrices.MouseEnter += (sender, e) => 
            {
                btnSavePrices.BackColor = Color.FromArgb(33, 136, 56);
            };
            btnSavePrices.MouseLeave += (sender, e) => 
            {
                btnSavePrices.BackColor = Color.FromArgb(40, 167, 69);
            };

            // Add controls to main panel
            mainPanel.Controls.AddRange(new Control[] { lblTitle, inputPanel, btnSavePrices });

            // Add main panel to form
            this.Controls.Add(mainPanel);

            // Bring main panel to front
            mainPanel.BringToFront();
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

        // RoundedNumericUpDown class for rounded corners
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

        private void LoadPrices()
        {
            try
            {
                var prices = _dbManager.GetPrices();
                nudBeginnerFee.Value = prices.BeginnerWeeklyFee;
                nudIntermediateFee.Value = prices.IntermediateWeeklyFee;
                nudEliteFee.Value = prices.EliteWeeklyFee;
                nudCoachingRate.Value = prices.PrivateCoachingHourlyRate;
                nudCompetitionFee.Value = prices.CompetitionEntryFee;
                nudWeeksPerMonth.Value = prices.WeeksPerMonth;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SettingsForm.LoadPrices] Error: {ex.Message}");
                MessageBox.Show("Failed to load prices.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task BtnSavePrices_Click(object? sender, EventArgs e)
        {
            try
            {
                if (sender is Button button) button.Enabled = false;
                var prices = new Prices
                {
                    BeginnerWeeklyFee = nudBeginnerFee.Value,
                    IntermediateWeeklyFee = nudIntermediateFee.Value,
                    EliteWeeklyFee = nudEliteFee.Value,
                    PrivateCoachingHourlyRate = nudCoachingRate.Value,
                    CompetitionEntryFee = nudCompetitionFee.Value,
                    WeeksPerMonth = (int)nudWeeksPerMonth.Value
                };
                await Task.Run(() => _dbManager.UpdatePrices(prices));
                MessageBox.Show("Prices updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sender is Button button) button.Enabled = true;
                Debug.WriteLine("[SettingsForm.BtnSavePrices_Click] Method completed");
            }
        }
    }
}