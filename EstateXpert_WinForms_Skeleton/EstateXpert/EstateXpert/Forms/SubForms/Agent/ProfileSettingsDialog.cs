using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;
using EstateXpert.Domain.Entities;

namespace EstateXpert.Presentation.Forms.SubForms.Agent
{
    public partial class ProfileSettingsDialog : Form
    {
        // For now we don't strictly need the User object if we are just mocking the "Update" action, 
        // but it's good practice to take it.
        // private User _currentUser; 

        public ProfileSettingsDialog()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(500, 600);
            this.Text = "Edit Profile";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private BunifuTextBox txtFullName;
        private BunifuTextBox txtPhone;
        private BunifuTextBox txtEmail; // Read-only usually
        private BunifuTextBox txtBio;

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(30);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            var lblTitle = new Label 
            { 
                Text = "Edit Profile", 
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(15, 23, 42), 
                Location = new Point(0, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Form Content
            var pnlForm = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
             pnlForm.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(pnlForm.ClientRectangle, 15))
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);
            };

            int yPos = 20;

            // Full Name
            pnlForm.Controls.Add(CreateLabel("Full Name", yPos));
            yPos += 25;
            txtFullName = CreateTextBox("John Doe", yPos);
            pnlForm.Controls.Add(txtFullName);
            yPos += 50;

            // Phone
            pnlForm.Controls.Add(CreateLabel("Phone Number", yPos));
            yPos += 25;
            txtPhone = CreateTextBox("+91 9876543210", yPos);
            pnlForm.Controls.Add(txtPhone);
            yPos += 50;

            // Email (ReadOnly)
            pnlForm.Controls.Add(CreateLabel("Email Address", yPos));
            yPos += 25;
            txtEmail = CreateTextBox("agent@estatexpert.com", yPos);
            txtEmail.Enabled = false; // Prevent editing email
            pnlForm.Controls.Add(txtEmail);
            yPos += 50;

            // Bio
            pnlForm.Controls.Add(CreateLabel("About Me", yPos));
            yPos += 25;
            txtBio = CreateTextBox("Experienced real estate agent in Kochi...", yPos, 100);
            txtBio.Multiline = true;
            pnlForm.Controls.Add(txtBio);

            // Footer (Buttons)
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.Transparent };
            
            var btnSave = new BunifuButton
            {
                Text = "Save Changes",
                Size = new Size(150, 40),
                Location = new Point(this.Width - 200, 10),
                BackColor1 = Color.FromArgb(37, 99, 235), // Blue
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.Click += (s, e) => 
            {
                // Mock save functionality
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            var btnCancel = new BunifuButton
            {
                Text = "Cancel",
                Size = new Size(100, 40),
                Location = new Point(this.Width - 320, 10),
                BackColor1 = Color.FromArgb(229, 231, 235), // Gray
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();

            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);

            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlHeader);
        }

        private Label CreateLabel(string text, int y)
        {
            return new Label 
            { 
                Text = text, 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(20, y), 
                AutoSize = true 
            };
        }

        private BunifuTextBox CreateTextBox(string placeholder, int y, int height = 35)
        {
            return new BunifuTextBox
            {
                Text = placeholder,
                Size = new Size(380, height),
                Location = new Point(20, y),
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 10
            };
        }

        private GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            r.Width--; r.Height--;
            path.AddArc(r.X, r.Y, radius, radius, 180, 90);
            path.AddArc(r.Right - radius, r.Y, radius, radius, 270, 90);
            path.AddArc(r.Right - radius, r.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(r.X, r.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
