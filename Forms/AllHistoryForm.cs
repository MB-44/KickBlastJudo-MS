using KickBlastJudo.Data;
using KickBlastJudo.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class AllHistoryForm : Form
    {
        private readonly DatabaseManager dbManager;
        private DataGridView? dgvHistory;
        private Label? lblTitle;
        private Button? btnClose;
        private Button? btnExport;
        private Button? btnRefresh;
        private TextBox? txtSearch;
        private Label? lblSearch;

        public AllHistoryForm()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
            LoadAllHistory();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "All Athlete History - KickBlast Judo";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(1140, 620),
                Location = new Point(25, 20),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Size = new Size(1140, 620),
                Location = new Point(28, 23)
            };
            this.Controls.Add(shadowPanel);

            // Title with improved styling
            lblTitle = new Label
            {
                Text = "ALL ATHLETE CHANGE HISTORY",
                Location = new Point(50, 20),
                Size = new Size(1040, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };


            // Create DataGridView with modern styling
            dgvHistory = new DataGridView
            {
                Location = new Point(50, 110),
                Size = new Size(1040, 400),
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(240, 240, 240),
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Font = new Font("Segoe UI", 10), 
                    BackColor = Color.White, 
                    ForeColor = Color.FromArgb(64, 64, 64),
                    SelectionBackColor = Color.FromArgb(220, 235, 252),
                    SelectionForeColor = Color.FromArgb(64, 64, 64)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                    BackColor = Color.FromArgb(0, 123, 255), 
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                },
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle 
                { 
                    BackColor = Color.FromArgb(248, 248, 248) 
                }
            };

            // Add columns with styling
            dgvHistory.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Athlete ID", DataPropertyName = "AthleteID", Width = 90 },
                new DataGridViewTextBoxColumn { HeaderText = "Athlete Name", DataPropertyName = "FullName", Width = 150 },
                new DataGridViewTextBoxColumn { HeaderText = "Changed By", DataPropertyName = "ChangedBy", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "Field Name", DataPropertyName = "FieldName", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "Old Value", DataPropertyName = "OldValue", Width = 150 },
                new DataGridViewTextBoxColumn { HeaderText = "New Value", DataPropertyName = "NewValue", Width = 150 },
                new DataGridViewTextBoxColumn { HeaderText = "Change Date", DataPropertyName = "ChangeDate", Width = 150 },
                new DataGridViewTextBoxColumn { HeaderText = "Change Type", DataPropertyName = "ChangeType", Width = 120 }
            });

            // Style the grid
            dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.RowTemplate.Height = 30;

            // Create Refresh button
            btnRefresh = new Button
            {
                Text = "REFRESH",
                Location = new Point(500, 520),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (sender, e) => { LoadAllHistory(); };

            // Hover effects for refresh button
            btnRefresh.MouseEnter += (sender, e) => 
            {
                btnRefresh.BackColor = Color.FromArgb(33, 136, 56);
            };
            btnRefresh.MouseLeave += (sender, e) => 
            {
                btnRefresh.BackColor = Color.FromArgb(40, 167, 69);
            };

            // Create Export button
            btnExport = new Button
            {
                Text = "EXPORT TO CSV",
                Location = new Point(630, 520),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            // Hover effects for export button
            btnExport.MouseEnter += (sender, e) => 
            {
                btnExport.BackColor = Color.FromArgb(84, 91, 98);
            };
            btnExport.MouseLeave += (sender, e) => 
            {
                btnExport.BackColor = Color.FromArgb(108, 117, 125);
            };

            // Create Close button
            btnClose = new Button
            {
                Text = "CLOSE",
                Location = new Point(780, 520),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (sender, e) => { this.Close(); };

            // Hover effects for close button
            btnClose.MouseEnter += (sender, e) => 
            {
                btnClose.BackColor = Color.FromArgb(0, 86, 210);
            };
            btnClose.MouseLeave += (sender, e) => 
            {
                btnClose.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] { lblTitle, dgvHistory, btnRefresh, btnExport, btnClose });

            // Add main panel to form
            this.Controls.Add(mainPanel);

            // Bring main panel to front
            mainPanel.BringToFront();
        }

        private void LoadAllHistory()
        {
            try
            {
                if (dgvHistory == null) return;

                var historyList = dbManager.GetAllHistory();
                dgvHistory.DataSource = historyList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void BtnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    Title = "Export All History to CSV",
                    FileName = $"AllAthleteHistory_{DateTime.Now:yyyyMMddHHmmss}.csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (dgvHistory == null) return;

                    // Simple CSV export implementation
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        // Write headers
                        writer.WriteLine("Athlete ID,Athlete Name,Changed By,Field Name,Old Value,New Value,Change Date,Change Type");
                        
                        // Write data
                        foreach (DataGridViewRow row in dgvHistory.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                writer.WriteLine(
                                    $"\"{row.Cells[0].Value}\"," +
                                    $"\"{row.Cells[1].Value}\"," +
                                    $"\"{row.Cells[2].Value}\"," +
                                    $"\"{row.Cells[3].Value}\"," +
                                    $"\"{row.Cells[4].Value}\"," +
                                    $"\"{row.Cells[5].Value}\"," +
                                    $"\"{row.Cells[6].Value}\"," +
                                    $"\"{row.Cells[7].Value}\""
                                );
                            }
                        }
                    }

                    MessageBox.Show($"All history exported successfully to {saveFileDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // RoundedPanel class for rounded corners (same as in AthleteHistoryForm)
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
    }
}