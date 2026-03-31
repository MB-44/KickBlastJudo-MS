using KickBlastJudo.Data;
using KickBlastJudo.Forms;
using KickBlastJudo.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.IO;
using System.Windows.Forms;

namespace KickBlastJudo.Forms
{
    public partial class LoginForm : Form
    {
        private DatabaseManager dbManager;
        private TextBox? txtUsername;
        private TextBox? txtPassword;

        public LoginForm()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "KickBlast Judo - Login";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // Main container panel with rounded corners
            RoundedPanel mainPanel = new RoundedPanel(15)
            {
                BackColor = Color.White,
                Size = new Size(400, 420),
                Location = new Point(40, 30),
                BorderStyle = BorderStyle.None
            };

            // Add subtle shadow effect
            Panel shadowPanel = new RoundedPanel(15)
            {
                BackColor = Color.FromArgb(240, 240, 240),
                Size = new Size(400, 420),
                Location = new Point(43, 33)
            };
            this.Controls.Add(shadowPanel);

            // Title with improved styling
            Label lblTitle = new Label
            {
                Text = "WELCOME TO KICKBLAST JUDO",
                Location = new Point(50, 40),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtitle
            Label lblSubtitle = new Label
            {
                Text = "Please sign in to continue",
                Location = new Point(50, 80),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Load user icon
            PictureBox userIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 140)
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
                    // Fallback icon if image not found
                    userIcon.Image = CreateFallbackUserIcon();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoginForm] Error loading user icon: {ex.Message}");
                userIcon.Image = CreateFallbackUserIcon();
            }

            // Username textbox with modern styling
            txtUsername = new TextBox
            {
                Location = new Point(60, 140),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(64, 64, 64),
                PlaceholderText = "Enter your username"
            };

            Panel usernameUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(280, 1),
                Location = new Point(60, 170)
            };

            // Load password icon
            PictureBox passwordIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(20, 20),
                Location = new Point(30, 200)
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
                    // Fallback icon if image not found
                    passwordIcon.Image = CreateFallbackPasswordIcon();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoginForm] Error loading password icon: {ex.Message}");
                passwordIcon.Image = CreateFallbackPasswordIcon();
            }

            // Password textbox with modern styling
            txtPassword = new TextBox
            {
                Location = new Point(60, 200),
                Size = new Size(250, 30), // Reduced width to accommodate toggle button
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
                Location = new Point(310, 200),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnTogglePassword.FlatAppearance.MouseDownBackColor = Color.Transparent;

            // Fallback text toggle
            btnTogglePassword.Text = "👁";
            btnTogglePassword.Click += (s, e) =>
            {
                if (txtPassword != null)
                {
                    txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
                }
            };
            btnTogglePassword.Font = new Font("Segoe UI", 10);

            Panel passwordUnderline = new Panel
            {
                BackColor = Color.LightGray,
                Size = new Size(280, 1),
                Location = new Point(60, 230)
            };

            // Create Login button with modern styling
            Button btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(60, 280),
                Size = new Size(280, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (sender, e) => BtnLogin_Click(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            // Hover effects for buttons
            btnLogin.MouseEnter += (sender, e) => 
            {
                btnLogin.BackColor = Color.FromArgb(0, 86, 210);
            };
            btnLogin.MouseLeave += (sender, e) => 
            {
                btnLogin.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Register button with modern styling
            Button btnRegister = new Button
            {
                Text = "CREATE ACCOUNT",
                Location = new Point(60, 330),
                Size = new Size(280, 40),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 123, 255),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(0, 123, 255);
            btnRegister.FlatAppearance.BorderSize = 1;
            btnRegister.Click += (sender, e) => BtnRegister_Click(sender, e);

            btnRegister.MouseEnter += (sender, e) => 
            {
                btnRegister.BackColor = Color.FromArgb(245, 245, 255);
            };
            btnRegister.MouseLeave += (sender, e) => 
            {
                btnRegister.BackColor = Color.White;
            };

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] { 
                lblTitle, lblSubtitle, userIcon, txtUsername, usernameUnderline,
                passwordIcon, txtPassword, btnTogglePassword, passwordUnderline, btnLogin, btnRegister
            });

            // Add main panel to form
            this.Controls.Add(mainPanel);
            this.AcceptButton = btnLogin; // Allow Enter key to trigger login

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

        // BtnLogin_Click and BtnRegister_Click methods remain the same as in the original code
        private void BtnLogin_Click(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username and password cannot be empty", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = dbManager.ValidateUser(username, password);

            if (user != null)
            {
                if (user.Role == "Admin")
                {
                    var adminDashboard = new AdminDashboard();
                    adminDashboard.Show();
                    this.Hide();
                }
                else if (user.Role == "Client")
                {
                    // Fetch athlete details based on the user
                    var athlete = dbManager.GetAthleteByUserId(user.Username);
                    if (athlete != null)
                    {
                        // Pass the Athlete object to AthleteDashboard
                        var athleteDashboard = new AthleteDashboard(athlete);
                        athleteDashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("No athlete data found for the user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid credentials", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            using var registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
    }
}