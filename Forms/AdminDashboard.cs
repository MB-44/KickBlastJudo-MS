using System.ComponentModel;
using KickBlastJudo.Data;
using KickBlastJudo.Forms;
using KickBlastJudo.Models;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class AdminDashboard : Form
    {
        private readonly DatabaseManager _dbManager;
        private DataGridView dgvAthletes = null!;
        private Button btnRefresh = null!;

        public AdminDashboard()
        {
            _dbManager = new DatabaseManager();
            InitializeComponent();
            PopulateAthletesList();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Admin Dashboard - KickBlast Judo";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(1040, 670),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(220, 220, 220),
                Size = new Size(1040, 670),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Header with improved styling
            Label lblTitle = new Label
            {
                Text = "ATHLETE MANAGEMENT",
                Location = new Point(30, 25),
                Size = new Size(800, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Logout button in top-right corner
            RoundedButton btnLogout = new RoundedButton(5)
            {
                Text = "LOGOUT",
                Location = new Point(880, 25),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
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

            // Create rounded panel for DataGridView
            RoundedPanel gridContainer = new RoundedPanel(10)
            {
                Location = new Point(30, 80),
                Size = new Size(980, 450),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            // Configure DataGridView with modern styling
            dgvAthletes = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(960, 430),
                ReadOnly = true,
                AutoGenerateColumns = true,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Font = new Font("Segoe UI", 9), 
                    Padding = new Padding(5),
                    SelectionBackColor = Color.FromArgb(240, 240, 240),
                    SelectionForeColor = Color.Black
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 248, 248)
                }
            };
            dgvAthletes.RowTemplate.Height = 40;

            // Style the column headers
            dgvAthletes.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle 
            { 
                Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                BackColor = Color.FromArgb(0, 123, 255), 
                ForeColor = Color.White,
                Padding = new Padding(5),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            // Add Delete column
            var btnDeleteColumn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    BackColor = Color.FromArgb(220, 53, 69), 
                    ForeColor = Color.White, 
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            // Add Edit column
            var btnEditColumn = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "Actions",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    BackColor = Color.FromArgb(0, 123, 255), 
                    ForeColor = Color.White, 
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            dgvAthletes.CellContentClick += DgvAthletes_CellContentClick;

            // Button panel for consistent styling
            Panel buttonPanel = new Panel
            {
                Location = new Point(30, 540),
                Size = new Size(980, 50),
                BackColor = Color.Transparent
            };

            // Create rounded buttons with consistent styling
            RoundedButton btnAddAthlete = new RoundedButton(5)
            {
                Text = "ADD ATHLETE",
                Location = new Point(0, 0),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddAthlete.FlatAppearance.BorderSize = 0;
            btnAddAthlete.Click += BtnAddAthlete_Click;

            RoundedButton btnRefresh = new RoundedButton(5)
            {
                Text = "REFRESH",
                Location = new Point(150, 0),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (sender, e) => PopulateAthletesList();

            RoundedButton btnUpdatePrices = new RoundedButton(5)
            {
                Text = "UPDATE PRICES",
                Location = new Point(300, 0),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdatePrices.FlatAppearance.BorderSize = 0;
            btnUpdatePrices.Click += (sender, e) => BtnUpdatePrices_Click(sender, e);

            RoundedButton btnAllHistory = new RoundedButton(5)
            {
                Text = "VIEW HISTORY",
                Location = new Point(450, 0),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(111, 66, 193),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAllHistory.FlatAppearance.BorderSize = 0;
            btnAllHistory.Click += (sender, e) => BtnAllHistory_Click(sender, e);

            // Add buttons to panel
            buttonPanel.Controls.AddRange(new Control[] { btnAddAthlete, btnRefresh, btnUpdatePrices, btnAllHistory });

            // Add controls to container panel
            gridContainer.Controls.Add(dgvAthletes);
            mainPanel.Controls.AddRange(new Control[] { lblTitle, btnLogout, gridContainer, buttonPanel });

            // Add main panel to form
            this.Controls.Add(mainPanel);

            // Bring main panel to front
            mainPanel.BringToFront();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            Debug.WriteLine("[AdminDashboard.BtnLogout_Click] Logging out admin");
            
            // Show confirmation dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?", 
                "Confirm Logout", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                Debug.WriteLine("[AdminDashboard.BtnLogout_Click] User confirmed logout");
                
                // Close the current dashboard
                this.Hide();
                
                // Show the login form
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                
            }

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

        private void PopulateAthletesList()
{
    try
    {
        var athletes = _dbManager.GetAllAthletes();
        var bindingList = new BindingList<Athlete>(athletes);
        
        // Remove any existing action columns to avoid duplication
        if (dgvAthletes.Columns.Contains("Edit"))
            dgvAthletes.Columns.Remove("Edit");
        if (dgvAthletes.Columns.Contains("Delete"))
            dgvAthletes.Columns.Remove("Delete");
        
        dgvAthletes.DataSource = null; // Clear existing data
        dgvAthletes.DataSource = bindingList;

        // ==========================================
        // 1. HIDE UNWANTED COLUMNS (UserID)
        // ==========================================
        if (dgvAthletes.Columns["UserID"] != null)
        {
            dgvAthletes.Columns["UserID"].Visible = false;
        }

        // ==========================================
        // 2. EXPAND HEADER VERTICALLY & HORIZONTALLY
        // ==========================================
        dgvAthletes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAthletes.ColumnHeadersHeight = 50; // Expands vertically
        dgvAthletes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Expands horizontally to fill empty space

        // Add action columns after binding data
        var btnEditColumn = new DataGridViewButtonColumn
        {
            Name = "Edit",
            HeaderText = "Actions",
            Text = "Edit",
            UseColumnTextForButtonValue = true,
            Width = 70, // Keep buttons fixed width while other columns expand
            DefaultCellStyle = new DataGridViewCellStyle 
            { 
                BackColor = Color.FromArgb(0, 123, 255), 
                ForeColor = Color.White, 
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        };

        var btnDeleteColumn = new DataGridViewButtonColumn
        {
            Name = "Delete",
            HeaderText = "",
            Text = "Delete",
            UseColumnTextForButtonValue = true,
            Width = 70, // Keep buttons fixed width
            DefaultCellStyle = new DataGridViewCellStyle 
            { 
                BackColor = Color.FromArgb(220, 53, 69), 
                ForeColor = Color.White, 
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        };

        dgvAthletes.Columns.Add(btnEditColumn);
        dgvAthletes.Columns.Add(btnDeleteColumn);

        // Configure standard columns
        if (dgvAthletes.Columns["AthleteID"] is DataGridViewColumn athleteIdColumn)
        {
            athleteIdColumn.HeaderText = "ID";
            athleteIdColumn.FillWeight = 40; // Makes the ID column smaller so other columns get more horizontal space
        }
        if (dgvAthletes.Columns["CurrentWeight"] is DataGridViewColumn currentWeightColumn)
            currentWeightColumn.DefaultCellStyle.Format = "N1";
        if (dgvAthletes.Columns["CompetitionsThisMonth"] is DataGridViewColumn compCol)
            compCol.HeaderText = "Comps/Month";
        if (dgvAthletes.Columns["PrivateCoachingHours"] is DataGridViewColumn coachCol)
            coachCol.HeaderText = "Coaching Hours";

        // ==========================================
        // 3. FIX THE GRAY HEADER GLITCH
        // ==========================================
        // WinForms sometimes ignores default styles on the first auto-generated column. 
        // This loop forces the custom styling onto every single header cell.
        foreach (DataGridViewColumn col in dgvAthletes.Columns)
        {
            col.HeaderCell.Style.BackColor = Color.FromArgb(0, 123, 255);
            col.HeaderCell.Style.ForeColor = Color.White;
            
            col.HeaderCell.Style.SelectionBackColor = Color.FromArgb(0, 123, 255);
            col.HeaderCell.Style.SelectionForeColor = Color.White;

            col.HeaderCell.Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            col.HeaderCell.Style.Padding = new Padding(5);
        }
                
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading athletes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

        private void DgvAthletes_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var editCol = dgvAthletes.Columns["Edit"] as DataGridViewButtonColumn;
            var deleteCol = dgvAthletes.Columns["Delete"] as DataGridViewButtonColumn;
            var athlete = dgvAthletes.Rows[e.RowIndex].DataBoundItem as Athlete;
            if (athlete == null) return;

            if (editCol != null && e.ColumnIndex == editCol.Index)
            {
                using var editForm = new EditAthleteForm(athlete);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    PopulateAthletesList();
                }
            }
            else if (deleteCol != null && e.ColumnIndex == deleteCol.Index)
            {
                if (MessageBox.Show($"Delete {athlete.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _dbManager.DeleteAthlete(athlete.AthleteID);
                        PopulateAthletesList();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[AdminDashboard.DgvAthletes_CellContentClick] Delete error: {ex.Message}");
                        MessageBox.Show("Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnAddAthlete_Click(object? sender, EventArgs e)
        {
            using var addForm = new AddAthleteForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                PopulateAthletesList();
            }
        }

        private void BtnUpdatePrices_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm();
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Prices updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAllHistory_Click(object? sender, EventArgs e)
        {
            using var allHistoryForm = new AllHistoryForm();
            allHistoryForm.ShowDialog();
        }
    }
}