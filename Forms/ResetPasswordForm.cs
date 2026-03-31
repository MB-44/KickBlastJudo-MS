using System;
using System.Drawing;
using System.Windows.Forms;
using KickBlastJudo.Data;

namespace KickBlastJudo.Forms
{
    public class ResetPasswordForm : Form
    {
        private readonly int _userId;
        private readonly DatabaseManager _dbManager;
        private TextBox txtNewPassword = null!;
        private TextBox txtConfirmPassword = null!;
        private AthleteDashboard.RoundedButton btnSubmit = null!;
        private AthleteDashboard.RoundedButton btnCancel = null!;

        public ResetPasswordForm(int userId)
        {
            _userId = userId;
            _dbManager = new DatabaseManager();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Reset Password";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            // Rounded panel for the form content
            var mainPanel = new AthleteDashboard.RoundedPanel(10)
            {
                BackColor = Color.FromArgb(248, 249, 250),
                Size = new Size(340, 240),
                Location = new Point(20, 20)
            };

            // Label for new password
            var lblNewPassword = new Label
            {
                Text = "New Password:",
                Location = new Point(20, 20),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };

            // TextBox for new password (masked)
            txtNewPassword = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                UseSystemPasswordChar = true
            };

            // Label for confirm password
            var lblConfirmPassword = new Label
            {
                Text = "Confirm Password:",
                Location = new Point(20, 90),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };

            // TextBox for confirm password (masked)
            txtConfirmPassword = new TextBox
            {
                Location = new Point(20, 120),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                UseSystemPasswordChar = true
            };

            // Submit button
            btnSubmit = new AthleteDashboard.RoundedButton(5)
            {
                Text = "SUBMIT",
                Location = new Point(20, 170),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += BtnSubmit_Click;

            // Cancel button
            btnCancel = new AthleteDashboard.RoundedButton(5)
            {
                Text = "CANCEL",
                Location = new Point(180, 170),
                Size = new Size(140, 40),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Add controls to the main panel
            mainPanel.Controls.AddRange(new Control[] { lblNewPassword, txtNewPassword, lblConfirmPassword, txtConfirmPassword, btnSubmit, btnCancel });

            // Add main panel to the form
            this.Controls.Add(mainPanel);
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    MessageBox.Show("New password cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtNewPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update password in the database
                _dbManager.ResetPassword(_userId, txtNewPassword.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting password: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}