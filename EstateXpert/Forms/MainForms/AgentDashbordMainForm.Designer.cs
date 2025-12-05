using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    partial class AgentDashboardMainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.Text = "EstateXpert - Agent Portal";

            // Full Screen Settings
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrBackground;
            this.DoubleBuffered = true;

            // Build Layout
            BuildSidebar();
            BuildHeader();
            BuildMainContent();
        }

        // --- 1. Sidebar with Navigation ---
        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280, // Restored to original width for Agent form
                BackColor = clrSidebar,
                Padding = new Padding(0)
            };

            // NAVIGATION MENU - Container for menu items (moved down by 2.5 cm = ~94 pixels)
            var pnlMenuContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 94, 0, 0) // 2.5 cm = 94 pixels
            };

            // NAVIGATION MENU - FlowLayoutPanel for vertical listing
            var menuFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            // Store navigation buttons in the form's dictionary
            var form = (AgentDashboardMainForm)this;
            form._navButtons["Dashboard"] = CreateNavButton("Dashboard", IconChar.Home, true, "Dashboard");
            form._navButtons["My Tasks"] = CreateNavButton("My Tasks", IconChar.Tasks, false, "My Tasks");
            form._navButtons["Visit Schedule"] = CreateNavButton("Visit Schedule", IconChar.CalendarAlt, false, "Visit Schedule");
            form._navButtons["Reports"] = CreateNavButton("Reports", IconChar.ChartLine, false, "Commission Pipeline");
            form._navButtons["Settings"] = CreateNavButton("Settings", IconChar.Cog, false, "Settings");
            form._navButtons["Help & Support"] = CreateNavButton("Help & Support", IconChar.QuestionCircle, false, "Help");
            
            // Add navigation items vertically (Agent form - original items)
            menuFlow.Controls.Add(form._navButtons["Dashboard"]);
            menuFlow.Controls.Add(form._navButtons["My Tasks"]);
            menuFlow.Controls.Add(form._navButtons["Visit Schedule"]);
            menuFlow.Controls.Add(form._navButtons["Reports"]);
            menuFlow.Controls.Add(form._navButtons["Settings"]);
            menuFlow.Controls.Add(form._navButtons["Help & Support"]);

            pnlMenuContainer.Controls.Add(menuFlow);

            // LOGOUT BUTTON AT BOTTOM
            var pnlLogout = new Panel 
            { 
                Dock = DockStyle.Bottom, 
                Height = 60, 
                BackColor = Color.Transparent, 
                Padding = new Padding(0, 10, 0, 10) 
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
                Size = new Size(30, 50),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Location = new Point(15, 5),
                BackColor = Color.Transparent
            };

            var lblLogout = new Label
            {
                Text = "Logout",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(239, 68, 68),
                AutoSize = true,
                Location = new Point(50, 15)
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
                    // Close the form or navigate to login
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

            this.Controls.Add(pnlSidebar);
        }

        // --- 2. Right Content Area (Header + Main Content) ---
        private Panel pnlRightContent;
        private IconPictureBox btnMinimize, btnMaximize, btnClose;
        
        private void BuildMainContent()
        {
            // Create a right panel that contains both header and main content
            pnlRightContent = new Panel 
            { 
                Dock = DockStyle.Fill, 
                BackColor = clrBackground 
            };
            
            // Main Content Panel
            pnlMainContent = new Panel 
            { 
                Dock = DockStyle.Fill, 
                BackColor = clrBackground 
            };
            
            // Header Panel
            var pnlHeader = new Panel 
            { 
                Dock = DockStyle.Top, 
                Height = 80, 
                BackColor = clrBackground, 
                Padding = new Padding(30, 20, 30, 20) 
            };
            var lblHeaderTitle = new Label 
            { 
                Text = "AgentDashboard", 
                Font = new Font("Segoe UI", 22F, FontStyle.Bold), 
                ForeColor = clrTextPrimary, 
                AutoSize = true, 
                Location = new Point(30, 25) 
            };

            pnlHeader.Controls.Add(lblHeaderTitle);
            
            // WINDOW CONTROLS - Add to header panel (right side)
            BuildWindowControls(pnlHeader);
            
            // Add header and main content to right panel
            pnlRightContent.Controls.Add(pnlMainContent);
            pnlRightContent.Controls.Add(pnlHeader);
            
            // Add right panel to form
            this.Controls.Add(pnlRightContent);
            pnlRightContent.BringToFront();
        }

        // --- 3. Header (now part of BuildMainContent) ---
        private void BuildHeader()
        {
            // Header is now built in BuildMainContent
        }

        private void BuildWindowControls(Panel parentPanel)
        {
            // Close Button
            btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(40, 40),
                Location = new Point(parentPanel.Width - 40, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnClose.Click += (s, e) => this.Close();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.Gray;

            // Maximize Button
            btnMaximize = new IconPictureBox
            {
                IconChar = IconChar.WindowRestore,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(40, 40),
                Location = new Point(parentPanel.Width - 80, 10),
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

            // Minimize Button
            btnMinimize = new IconPictureBox
            {
                IconChar = IconChar.WindowMinimize,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(40, 40),
                Location = new Point(parentPanel.Width - 120, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMinimize.MouseEnter += (s, e) => btnMinimize.IconColor = clrAccentBlue;
            btnMinimize.MouseLeave += (s, e) => btnMinimize.IconColor = Color.Gray;

            parentPanel.Controls.AddRange(new Control[] { btnMinimize, btnMaximize, btnClose });

            // Responsive positioning for window controls
            parentPanel.Resize += (s, e) =>
            {
                int rightEdge = parentPanel.Width - 10;
                btnClose.Location = new Point(rightEdge - 40, 10);
                btnMaximize.Location = new Point(rightEdge - 80, 10);
                btnMinimize.Location = new Point(rightEdge - 120, 10);
            };
        }

        private Panel CreateNavButton(string text, IconChar icon, bool isActive, string tabName)
        {
            // Remove blue highlight - always use transparent background
            var btnPanel = new Panel
            {
                Height = 55,
                Width = 280, // Restored to original width for Agent form
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent, // Always transparent, no blue
                Tag = tabName,
                Margin = new Padding(0, 2, 0, 2)
            };

            // Remove blue indicator bar - no longer needed
            // if (isActive) { ... }

            var ico = new IconPictureBox
            {
                IconChar = icon,
                IconColor = isActive ? Color.White : Color.FromArgb(160, 174, 192), // White for active, gray for inactive
                IconSize = 22,
                Size = new Size(40, 55),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Location = new Point(15, 0), // Same position for all
                BackColor = Color.Transparent
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11F, isActive ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = isActive ? Color.White : Color.FromArgb(200, 210, 220),
                AutoSize = true,
                Location = new Point(55, 18), // Same position for all
                MaximumSize = new Size(250, 0) // Prevent text from going outside panel
            };

            btnPanel.Controls.Add(ico);
            btnPanel.Controls.Add(lbl);

            // Wire up click event
            if (!string.IsNullOrEmpty(tabName))
            {
                btnPanel.Click += (s, e) => SwitchToTab(tabName);
                ico.Click += (s, e) => SwitchToTab(tabName);
                lbl.Click += (s, e) => SwitchToTab(tabName);
            }

            // Hover effect - same for all buttons (no blue highlight)
            btnPanel.MouseEnter += (s, e) => 
            { 
                btnPanel.BackColor = Color.FromArgb(41, 50, 65); // Dark gray hover, not blue
                lbl.ForeColor = Color.White; 
                ico.IconColor = Color.White; 
            };
            btnPanel.MouseLeave += (s, e) => 
            { 
                btnPanel.BackColor = Color.Transparent; // Always transparent, no blue
                lbl.ForeColor = isActive ? Color.White : Color.FromArgb(200, 210, 220); 
                ico.IconColor = isActive ? Color.White : Color.FromArgb(160, 174, 192); 
            };

            return btnPanel;
        }

        #endregion
    }
}
