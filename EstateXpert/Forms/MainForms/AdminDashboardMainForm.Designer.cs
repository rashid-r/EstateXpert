using System;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    partial class AdminDashboardMainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Controls
        private Panel pnlSidebar;
        protected Panel pnlMainContent;
        private IconPictureBox btnMinimize, btnMaximize, btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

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

            // Build Layout
            BuildSidebar();
            BuildMainContent();

            // Add Controls to Form
            this.Controls.Add(pnlMainContent);
            this.Controls.Add(pnlSidebar);

            // Layout priority
            pnlSidebar.SendToBack();
            pnlMainContent.BringToFront();
        }

        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 320, // Increased width to accommodate longer text
                BackColor = Color.FromArgb(30, 41, 59), // Darker, more modern blue
                Padding = new Padding(0)
            };

            // Navigation Menu Container (moved down by 2.5 cm = ~94 pixels)
            var pnlMenuContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 94, 0, 0) // 2.5 cm = 94 pixels
            };

            // Navigation Menu - Better styled FlowLayoutPanel
            var menu = new FlowLayoutPanel 
            { 
                Dock = DockStyle.Fill, 
                FlowDirection = FlowDirection.TopDown, 
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0), 
                BackColor = Color.Transparent 
            };
            
            // Store navigation buttons in the form's dictionary
            var form = (AdminDashboardMainForm)this;
            form._navButtons["Analytics Overview"] = CreateNavButton("Analytics Overview", IconChar.ChartLine, true, "Analytics Overview");
            form._navButtons["User Management"] = CreateNavButton("User Management", IconChar.Users, false, "User Management");
            form._navButtons["Commission Management"] = CreateNavButton("Commission Management", IconChar.MoneyBillWave, false, "Commission Management");
            form._navButtons["Reports Hub"] = CreateNavButton("Reports Hub", IconChar.FileAlt, false, "Reports Hub");
            form._navButtons["Settings"] = CreateNavButton("Settings", IconChar.Cog, false, "Settings");
            
            // Add navigation items with better icons
            menu.Controls.Add(form._navButtons["Analytics Overview"]);
            menu.Controls.Add(form._navButtons["User Management"]);
            menu.Controls.Add(form._navButtons["Commission Management"]);
            menu.Controls.Add(form._navButtons["Reports Hub"]);
            menu.Controls.Add(form._navButtons["Settings"]);

            pnlMenuContainer.Controls.Add(menu);

            // LOGOUT BUTTON AT BOTTOM - Better styled
            var pnlLogout = new Panel 
            { 
                Dock = DockStyle.Bottom, 
                Height = 70, 
                BackColor = Color.Transparent, 
                Padding = new Padding(15, 15, 15, 15) 
            };

            var btnLogout = new Panel
            {
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 10, 10, 10)
            };

            var logoutIcon = new IconPictureBox
            {
                IconChar = IconChar.SignOutAlt,
                IconColor = Color.FromArgb(239, 68, 68), // Red color for logout
                IconSize = 22,
                Size = new Size(32, 32),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Location = new Point(10, 9),
                BackColor = Color.Transparent
            };

            var lblLogout = new Label
            {
                Text = "Logout",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(239, 68, 68),
                AutoSize = true,
                Location = new Point(50, 14)
            };

            // Enhanced hover effects for logout
            btnLogout.MouseEnter += (s, e) => 
            { 
                btnLogout.BackColor = Color.FromArgb(239, 68, 68); 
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

            // Add controls to sidebar in correct order
            pnlSidebar.Controls.Add(pnlLogout);
            pnlSidebar.Controls.Add(pnlMenuContainer);
        }

        private Panel CreateNavButton(string text, IconChar icon, bool active, string tabName)
        {
            // Remove blue highlight - always use transparent background
            var p = new Panel 
            { 
                Height = 58, 
                Width = 320,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent, // Always transparent, no blue
                Tag = tabName,
                Margin = new Padding(0, 3, 0, 3)
            };

            // Remove blue indicator bar - no longer needed
            // if (active) { ... }

            var i = new IconPictureBox 
            { 
                IconChar = icon, 
                IconColor = active ? Color.White : Color.FromArgb(160, 174, 192), // White for active, gray for inactive
                IconSize = 22, 
                Location = new Point(20, 18), // Same position for all
                BackColor = Color.Transparent,
                Size = new Size(32, 32)
            };

            var l = new Label 
            { 
                Text = text, 
                ForeColor = active ? Color.White : Color.FromArgb(200, 210, 220), 
                Font = new Font("Segoe UI", 11F, active ? FontStyle.Bold : FontStyle.Regular), 
                Location = new Point(60, 20), // Same position for all
                AutoSize = true,
                MaximumSize = new Size(240, 0) // Prevent text from going outside panel
            };

            // Click handlers
            p.Click += (s, e) => SwitchToTab(tabName);
            i.Click += (s, e) => SwitchToTab(tabName);
            l.Click += (s, e) => SwitchToTab(tabName);

            // Hover effect - same for all buttons (no blue highlight)
            p.MouseEnter += (s, e) => 
            { 
                p.BackColor = Color.FromArgb(41, 50, 65); // Dark gray hover, not blue
                l.ForeColor = Color.White; 
                i.IconColor = Color.White; 
            };
            p.MouseLeave += (s, e) => 
            { 
                p.BackColor = Color.Transparent; // Always transparent, no blue
                l.ForeColor = active ? Color.White : Color.FromArgb(200, 210, 220); 
                i.IconColor = active ? Color.White : Color.FromArgb(160, 174, 192); 
            };

            // Store reference for active state management
            if (active) _activeNavButton = p;

            p.Controls.Add(i);
            p.Controls.Add(l);
            return p;
        }

        private void BuildMainContent()
        {
            pnlMainContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(226, 232, 240) };
            
            // Header with search and window controls
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(226, 232, 240) };
            
            // Search Box
            var pnlSearchContainer = new RoundedPanel
            {
                Size = new Size(280, 40),
                Location = new Point(30, 15),
                BackColor = Color.FromArgb(51, 65, 85),
                CornerRadius = 10,
                Padding = new Padding(10, 0, 0, 0)
            };
            
            var iconSearch = new IconPictureBox
            {
                IconChar = IconChar.MagnifyingGlass,
                IconColor = Color.FromArgb(148, 163, 184),
                IconSize = 18,
                Size = new Size(25, 40),
                Location = new Point(5, 0),
                BackColor = Color.Transparent
            };
            
            var txtSearch = new TextBox
            {
                Location = new Point(35, 10),
                Size = new Size(235, 20),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10F),
                Text = "Global Search"
            };
            txtSearch.GotFocus += (s, e) => { if (txtSearch.Text == "Global Search") txtSearch.Text = ""; txtSearch.ForeColor = Color.White; };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Global Search"; txtSearch.ForeColor = Color.FromArgb(148, 163, 184); } };
            
            pnlSearchContainer.Controls.Add(txtSearch);
            pnlSearchContainer.Controls.Add(iconSearch);
            
            // User Badge with Notification
            var pnlUserBadge = new Panel
            {
                Size = new Size(120, 40),
                Location = new Point(pnlHeader.Width - 340, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            
            var iconBell = new IconPictureBox
            {
                IconChar = IconChar.Bell,
                IconColor = Color.FromArgb(100, 116, 139),
                IconSize = 20,
                Size = new Size(25, 25),
                Location = new Point(0, 7),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            
            var badgeNotif = new RoundedPanel
            {
                Size = new Size(8, 8),
                BackColor = Color.Red,
                CornerRadius = 4,
                Location = new Point(18, 7)
            };
            
            var lblAdmin = new Label
            {
                Text = "Admin",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(35, 10),
                AutoSize = true
            };
            
            var iconUser = new IconPictureBox
            {
                IconChar = IconChar.UserCircle,
                IconColor = clrTextPrimary,
                IconSize = 28,
                Size = new Size(30, 30),
                Location = new Point(85, 5),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            
            pnlUserBadge.Controls.Add(iconUser);
            pnlUserBadge.Controls.Add(lblAdmin);
            pnlUserBadge.Controls.Add(badgeNotif);
            pnlUserBadge.Controls.Add(iconBell);
            
            BuildWindowControls(pnlHeader);
            pnlHeader.Controls.Add(pnlUserBadge);
            pnlHeader.Controls.Add(pnlSearchContainer);
            
            // Responsive positioning
            pnlHeader.Resize += (s, e) =>
            {
                pnlUserBadge.Left = pnlHeader.Width - 340;
            };
            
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
            btnMaximize.MouseEnter += (s, e) => btnMaximize.IconColor = clrAccentBlue;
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
            btnMinimize.MouseEnter += (s, e) => btnMinimize.IconColor = clrAccentBlue;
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
    }
}
