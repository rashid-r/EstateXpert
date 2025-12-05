using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    partial class VendorDashboardMainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Color Palette is now defined in VendorDashbordMainForm.cs
        // --- Controls ---
        private Panel pnlSidebar;
        protected Panel pnlMainContent;

        // Window Controls
        private IconPictureBox btnMinimize, btnMaximize, btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region UI Construction

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "EstateAdmin Pro";

            // Full Screen Settings
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrBackground;
            this.DoubleBuffered = true;

            // 1. Build Panels
            BuildSidebar();
            BuildMainContent();

            // 2. Add Controls to Form
            this.Controls.Add(pnlMainContent); // Add Content
            this.Controls.Add(pnlSidebar);     // Add Sidebar

            // 3. CRITICAL LAYOUT FIX
            // Send Sidebar to BACK so it gets docking priority (claims Left edge first)
            // Bring Content to FRONT so it fills only the *remaining* space
            pnlSidebar.SendToBack();
            pnlMainContent.BringToFront();
        }

        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = clrSidebar,
                Padding = new Padding(0)
            };

            // Logo Section
            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.Transparent };
            var ico = new IconPictureBox { IconChar = IconChar.BuildingShield, IconColor = Color.FromArgb(132, 204, 22), IconSize = 35, Location = new Point(25, 30), Size = new Size(35, 35) };
            var lblLogo = new Label { Text = "EstateAdmin Pro", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(65, 35) };
            pnlLogo.Controls.Add(ico);
            pnlLogo.Controls.Add(lblLogo);

            // Navigation
            var pnlNav = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            
            // Store navigation buttons in the form's dictionary
            var form = (VendorDashboardMainForm)this;
            form._navButtons["Help & Support"] = CreateNavButton("Help & Support", IconChar.QuestionCircle, false, "");
            form._navButtons["Settings"] = CreateNavButton("Settings", IconChar.Cog, false, "");
            form._navButtons["Messages"] = CreateNavButton("Messages", IconChar.Envelope, false, "");
            form._navButtons["Analytics"] = CreateNavButton("Analytics", IconChar.ChartLine, false, "");
            form._navButtons["My Listings"] = CreateNavButton("My Listings", IconChar.List, false, "My Listings");
            form._navButtons["Dashboard"] = CreateNavButton("Dashboard", IconChar.Home, true, "Overview");
            
            pnlNav.Controls.Add(form._navButtons["Help & Support"]);
            pnlNav.Controls.Add(form._navButtons["Settings"]);
            pnlNav.Controls.Add(form._navButtons["Messages"]);
            pnlNav.Controls.Add(form._navButtons["Analytics"]);
            pnlNav.Controls.Add(form._navButtons["My Listings"]);
            pnlNav.Controls.Add(form._navButtons["Dashboard"]);

            var btnPortal = CreateNavButton("Vendor Portal", IconChar.UserTie, false, "");
            btnPortal.Dock = DockStyle.Bottom;

            // Logout Button at Bottom
            var pnlLogout = new Panel 
            { 
                Dock = DockStyle.Bottom, 
                Height = 60, 
                BackColor = Color.Transparent,
                Padding = new Padding(10, 10, 10, 10)
            };

            var btnLogout = new Panel
            {
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                Margin = new Padding(10, 0, 10, 0)
            };

            var logoutIcon = new IconPictureBox
            {
                IconChar = IconChar.SignOutAlt,
                IconColor = Color.FromArgb(239, 68, 68), // Red color for logout
                IconSize = 20,
                Size = new Size(30, 30),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Location = new Point(20, 15),
                BackColor = Color.Transparent
            };

            var lblLogout = new Label
            {
                Text = "Logout",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(239, 68, 68),
                AutoSize = true,
                Location = new Point(55, 18)
            };

            // Hover effects for logout
            btnLogout.MouseEnter += (s, e) => 
            { 
                btnLogout.BackColor = Color.FromArgb(45, 55, 72); 
                lblLogout.ForeColor = Color.White; 
                logoutIcon.IconColor = Color.White; 
            };
            btnLogout.MouseLeave += (s, e) => 
            { 
                btnLogout.BackColor = Color.Transparent; 
                lblLogout.ForeColor = Color.FromArgb(239, 68, 68); 
                logoutIcon.IconColor = Color.FromArgb(239, 68, 68); 
            };

            // Logout click event handler
            EventHandler logoutHandler = (s, e) => 
            {
                var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            };
            
            btnLogout.Click += logoutHandler;
            logoutIcon.Click += logoutHandler;
            lblLogout.Click += logoutHandler;

            btnLogout.Controls.Add(logoutIcon);
            btnLogout.Controls.Add(lblLogout);
            pnlLogout.Controls.Add(btnLogout);

            pnlSidebar.Controls.Add(pnlNav);
            pnlSidebar.Controls.Add(btnPortal);
            pnlSidebar.Controls.Add(pnlLogout);
            pnlSidebar.Controls.Add(pnlLogo);
        }

        private void BuildMainContent()
        {
            pnlMainContent = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground };
            
            // Add header with window controls
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            var lblTitle = new Label { Text = "Vendor Dashboard", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(20, 15), AutoSize = true };
            BuildWindowControls(pnlHeader);
            pnlHeader.Controls.Add(lblTitle);
            pnlMainContent.Controls.Add(pnlHeader);
        }

        private void BuildWindowControls(Panel p)
        {
            btnClose = new IconPictureBox 
            { 
                IconChar = IconChar.Xmark, 
                IconColor = Color.Gray, 
                IconSize = 20,
                Size = new Size(30, 30), 
                Location = new Point(p.Width - 40, 10), 
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnClose.Click += (s, e) => System.Windows.Forms.Application.Exit();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.Gray;
            p.Controls.Add(btnClose);

            btnMaximize = new IconPictureBox 
            { 
                IconChar = IconChar.WindowRestore, 
                IconColor = Color.Gray, 
                IconSize = 20,
                Size = new Size(30, 30), 
                Location = new Point(p.Width - 70, 10), 
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnMaximize.Click += (s, e) =>
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    btnMaximize.IconChar = IconChar.Square;
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    btnMaximize.IconChar = IconChar.WindowRestore;
                }
            };
            btnMaximize.MouseEnter += (s, e) => btnMaximize.IconColor = clrPrimary;
            btnMaximize.MouseLeave += (s, e) => btnMaximize.IconColor = Color.Gray;
            p.Controls.Add(btnMaximize);

            btnMinimize = new IconPictureBox 
            { 
                IconChar = IconChar.WindowMinimize, 
                IconColor = Color.Gray, 
                IconSize = 20,
                Size = new Size(30, 30), 
                Location = new Point(p.Width - 100, 10), 
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMinimize.MouseEnter += (s, e) => btnMinimize.IconColor = clrPrimary;
            btnMinimize.MouseLeave += (s, e) => btnMinimize.IconColor = Color.Gray;
            p.Controls.Add(btnMinimize);

            // Responsive positioning
            p.Resize += (s, e) =>
            {
                btnClose.Left = p.Width - 40;
                btnMaximize.Left = p.Width - 70;
                btnMinimize.Left = p.Width - 100;
            };
        }

        private Panel CreateNavButton(string text, IconChar icon, bool active, string tabName)
        {
            // Remove blue highlight - always use transparent background
            var p = new Panel { Dock = DockStyle.Top, Height = 50, Cursor = Cursors.Hand, BackColor = Color.Transparent };
            // Remove blue indicator bar - no longer needed
            
            var i = new IconPictureBox 
            { 
                IconChar = icon, 
                IconColor = active ? Color.White : Color.Gray, 
                IconSize = 20, 
                Location = new Point(20, 15), 
                BackColor = Color.Transparent 
            };
            var l = new Label 
            { 
                Text = text, 
                ForeColor = active ? Color.White : Color.Gray, 
                Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular), 
                Location = new Point(55, 15), 
                AutoSize = true 
            };

            // Wire up click event
            if (!string.IsNullOrEmpty(tabName))
            {
                p.Click += (s, e) => ((VendorDashboardMainForm)this).SwitchToTab(tabName);
                i.Click += (s, e) => ((VendorDashboardMainForm)this).SwitchToTab(tabName);
                l.Click += (s, e) => ((VendorDashboardMainForm)this).SwitchToTab(tabName);
            }

            // Hover effect - same for all buttons (no blue highlight)
            p.MouseEnter += (s, e) => 
            { 
                p.BackColor = Color.FromArgb(30, 50, 70); // Dark gray hover, not blue
                l.ForeColor = Color.White; 
                i.IconColor = Color.White; 
            };
            p.MouseLeave += (s, e) => 
            { 
                p.BackColor = Color.Transparent; // Always transparent, no blue
                l.ForeColor = active ? Color.White : Color.Gray; 
                i.IconColor = active ? Color.White : Color.Gray; 
            };

            p.Controls.Add(i);
            p.Controls.Add(l);
            return p;
        }


        #endregion
    }
}