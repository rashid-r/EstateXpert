using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    partial class PropertyManagementMainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Color Palette is now defined in PropertyManagementMainForm.cs

        // --- Controls ---
        private Panel pnlSidebar;
        private Panel pnlHeader;
        protected Panel pnlMainContent;
        private Panel pnlRightSidebar;
        private FlowLayoutPanel pnlPropertyCards;
        private BunifuTextBox txtSearch;

        // Header Controls
        private Label lblHeaderTitle;
        private IconPictureBox btnNotifications;
        private IconPictureBox btnUserAvatar;
        private Label lblUserName;

        // Window Controls
        private IconPictureBox btnMinimize;
        private IconPictureBox btnMaximize;
        private IconPictureBox btnClose;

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
            this.Text = "EstateXpert Property Hub";

            // Full Screen Settings
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrBackground;
            this.DoubleBuffered = true;

            // Build Layout (Order is important for Docking)
            BuildSidebar();
            BuildRightSidebar(); // Updated logic here
            BuildHeader();
            BuildMainContent();
            BuildWindowControls();
        }

        // --- 1. Sidebar with Emblem ---
        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = clrSidebar,
                Padding = new Padding(0)
            };

            // LOGO SECTION
            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.Transparent };

            var iconEmblem = new IconPictureBox
            {
                IconChar = IconChar.BuildingUser,
                IconColor = clrPrimary,
                IconSize = 40,
                Size = new Size(40, 40),
                Location = new Point(20, 25),
                BackColor = Color.Transparent
            };

            var lblLogo = new Label
            {
                Text = "EstateXpert",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(65, 28)
            };

            pnlLogo.Controls.Add(iconEmblem);
            pnlLogo.Controls.Add(lblLogo);

            var pnlNav = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            
            // Store navigation buttons in the form's dictionary
            var form = (PropertyManagementMainForm)this;
            form._navButtons["AI Tools"] = CreateNavButton("AI Tools", IconChar.Brain, false, "AI Tools");
            form._navButtons["My Profile"] = CreateNavButton("My Profile", IconChar.User, false, "My Profile");
            form._navButtons["Scheduled Visits"] = CreateNavButton("Scheduled Visits", IconChar.CalendarCheck, false, "Scheduled Visits");
            form._navButtons["Wishlist"] = CreateNavButton("Wishlist", IconChar.Heart, false, "My Wishlist");
            form._navButtons["Browse Properties"] = CreateNavButton("Browse Properties", IconChar.Search, true, "Browse Properties");
            
            pnlNav.Controls.Add(form._navButtons["AI Tools"]);
            pnlNav.Controls.Add(form._navButtons["My Profile"]);
            pnlNav.Controls.Add(form._navButtons["Scheduled Visits"]);
            pnlNav.Controls.Add(form._navButtons["Wishlist"]);
            pnlNav.Controls.Add(form._navButtons["Browse Properties"]);

            // LOGOUT BUTTON AT BOTTOM - Styled like AdminDashboard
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

            // Logout click event handler - Same as AdminDashboard
            EventHandler logoutHandler = (s, e) => 
            {
                var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Clear user data before closing
                    var form = (PropertyManagementMainForm)this;
                    form._currentUser = null;
                    
                    // Close this form - LoginForm will handle showing itself when dashboard closes
                    form.Close();
                }
            };
            
            btnLogout.Click += logoutHandler;
            logoutIcon.Click += logoutHandler;
            lblLogout.Click += logoutHandler;

            btnLogout.Controls.Add(logoutIcon);
            btnLogout.Controls.Add(lblLogout);
            pnlLogout.Controls.Add(btnLogout);

            pnlSidebar.Controls.Add(pnlNav);
            pnlSidebar.Controls.Add(pnlLogout);
            pnlSidebar.Controls.Add(pnlLogo);

            this.Controls.Add(pnlSidebar);
        }

        // --- 2. Main Content (Tab Container) ---
        private void BuildMainContent()
        {
            pnlMainContent = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground };
            this.Controls.Add(pnlMainContent);
            pnlMainContent.BringToFront();
        }


        // --- 3. Right Sidebar (FIXED OVERLAP & LAYOUT) ---
        private void BuildRightSidebar()
        {
            pnlRightSidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 320,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // A. Bottom Section (Profile & Upgrade) - DOCKED BOTTOM so it stays put
            var pnlProfileContainer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                BackColor = Color.White
            };

            var lblProfileHeader = new Label { Text = "My Profile", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 5), AutoSize = true };
            var lblPlan = new Label { Text = "Current Plan: Free User", Font = new Font("Segoe UI", 10F), ForeColor = clrTextGray, Location = new Point(0, 35), AutoSize = true };

            var btnUpgrade = new BunifuButton
            {
                Text = "Upgrade to Vendor ($299/yr)",
                Size = new Size(280, 50),
                Location = new Point(0, 70),
                BackColor1 = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpgrade.Click += (s, e) =>
            {
                MessageBox.Show("Upgrade feature coming soon!", "Upgrade to Vendor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            pnlProfileContainer.Controls.AddRange(new Control[] { lblProfileHeader, lblPlan, btnUpgrade });

            // B. Top Section (Content) - DOCKED FILL to take up remaining space above profile
            // This prevents overlap. Content will scroll if window is too short.
            var pnlScrollableTop = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true, // Enables scrolling for this section only
                Padding = new Padding(0, 0, 0, 10)
            };

            // 1. Quick Actions
            var lblQuick = new Label { Text = "Quick Actions & AI Tools", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = clrTextDark, Dock = DockStyle.Top, Height = 40 };

            // 2. AI Tools Grid
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 140, FlowDirection = FlowDirection.LeftToRight };
            pnlTools.Controls.Add(CreateAITool("AI Price", IconChar.Brain));
            pnlTools.Controls.Add(CreateAITool("Property\nReport", IconChar.FileAlt));

            // 3. Recent Activity
            var pnlActivity = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(0, 10, 0, 0) };
            var lblActTitle = new Label { Text = "Recent Activity", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = clrTextDark, Dock = DockStyle.Top, Height = 30 };

            var pnlFeedback = new Panel { Dock = DockStyle.Top, Height = 60, Cursor = Cursors.Hand };
            var iconEdit = new IconPictureBox { IconChar = IconChar.PenToSquare, IconColor = clrPrimary, IconSize = 16, Location = new Point(0, 5), Size = new Size(20, 20), Cursor = Cursors.Hand };
            var lblFeedbackText = new Label { Text = "Add Feedback on recent visit to\n[Property Name]", Font = new Font("Segoe UI", 9F, FontStyle.Regular), ForeColor = clrTextGray, Location = new Point(25, 5), AutoSize = true, Cursor = Cursors.Hand };

            // Add click handler to open feedback dialog
            Action openFeedback = () =>
            {
                var form = (PropertyManagementMainForm)this;
                // Find the most recent visit or show a dialog to select
                var recentVisit = form.ScheduledVisits?.FirstOrDefault();
                if (recentVisit != null)
                {
                    var feedbackForm = new EstateXpert.Presentation.Forms.SubForms.PropertyManagement.AddFeedbackDialog(recentVisit);
                    feedbackForm.ShowDialog(form);
                }
                else
                {
                    var feedbackForm = new EstateXpert.Presentation.Forms.SubForms.PropertyManagement.AddFeedbackDialog();
                    feedbackForm.ShowDialog(form);
                }
            };

            pnlFeedback.Click += (s, e) => openFeedback();
            iconEdit.Click += (s, e) => openFeedback();
            lblFeedbackText.Click += (s, e) => openFeedback();

            // Hover effect
            pnlFeedback.MouseEnter += (s, e) => { pnlFeedback.BackColor = Color.FromArgb(249, 250, 251); };
            pnlFeedback.MouseLeave += (s, e) => { pnlFeedback.BackColor = Color.Transparent; };

            pnlFeedback.Controls.AddRange(new Control[] { iconEdit, lblFeedbackText });
            pnlActivity.Controls.AddRange(new Control[] { pnlFeedback, lblActTitle });

            // Add Items to Scrollable Top Panel (Order: Add Top-most items last if using Dock.Top, OR just add in order if using Flow or careful Docking)
            // Strategy: Add Activity (Bottom of top section), then Tools, then Header.
            // Or simpler: Just set Locations if not using Dock inside the scrollable panel?
            // Best approach: Add to pnlScrollableTop using Dock.Top in Reverse Order of appearance.

            pnlScrollableTop.Controls.Add(pnlActivity); // Appears at bottom of top section
            pnlScrollableTop.Controls.Add(pnlTools);    // Appears Middle
            pnlScrollableTop.Controls.Add(lblQuick);    // Appears Top

            // Add Sections to Main Sidebar
            pnlRightSidebar.Controls.Add(pnlScrollableTop);   // Takes Top space
            pnlRightSidebar.Controls.Add(pnlProfileContainer);// Takes Bottom space

            this.Controls.Add(pnlRightSidebar);
        }

        private Panel CreateAITool(string text, IconChar icon)
        {
            var pnl = new Panel { Size = new Size(85, 100), Margin = new Padding(0, 10, 5, 0), BackColor = Color.FromArgb(249, 250, 251), Cursor = Cursors.Hand };
            var ico = new IconPictureBox { IconChar = icon, IconColor = clrPrimary, IconSize = 28, Location = new Point(28, 15), Cursor = Cursors.Hand };
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 8F, FontStyle.Bold), TextAlign = ContentAlignment.TopCenter, Dock = DockStyle.Bottom, Height = 45, Cursor = Cursors.Hand };
            
            // Add click handlers
            Action onClick = () =>
            {
                if (text.Contains("Price"))
                {
                    MessageBox.Show("AI Price Suggester feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (text.Contains("Report"))
                {
                    MessageBox.Show("Property Report feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            
            pnl.Click += (s, e) => onClick();
            ico.Click += (s, e) => onClick();
            lbl.Click += (s, e) => onClick();
            
            // Hover effect
            pnl.MouseEnter += (s, e) => pnl.BackColor = Color.FromArgb(240, 241, 242);
            pnl.MouseLeave += (s, e) => pnl.BackColor = Color.FromArgb(249, 250, 251);
            
            pnl.Controls.Add(ico);
            pnl.Controls.Add(lbl);
            return pnl;
        }

        // --- 4. Header & Responsive Window Controls ---
        private void BuildHeader()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(20) };
            lblHeaderTitle = new Label { Text = "EstateXpert Property Hub", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = clrTextDark, AutoSize = true, Location = new Point(20, 25) };

            txtSearch = new BunifuTextBox { PlaceholderText = "Search Properties (City, Type, Price)", Size = new Size(400, 40), BorderRadius = 20, BorderColorIdle = Color.FromArgb(229, 231, 235), FillColor = Color.White, ForeColor = clrTextDark, TextMarginLeft = 10 };
            txtSearch.TextChanged += (s, e) => ((PropertyManagementMainForm)this).FilterProperties();

            btnNotifications = new IconPictureBox { IconChar = IconChar.Bell, IconColor = clrTextGray, IconSize = 24, Size = new Size(30, 30), Cursor = Cursors.Hand };
            btnUserAvatar = new IconPictureBox { IconChar = IconChar.UserCircle, IconColor = clrPrimary, IconSize = 32, Size = new Size(32, 32), Cursor = Cursors.Hand };
            lblUserName = new Label { Text = "", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, AutoSize = true, Cursor = Cursors.Hand };

            // Make user avatar and name clickable to show profile
            PropertyManagementMainForm form = this;
            btnUserAvatar.Click += (s, e) => form.SwitchToTab("My Profile");
            lblUserName.Click += (s, e) => form.SwitchToTab("My Profile");

            pnlHeader.Controls.AddRange(new Control[] { lblHeaderTitle, txtSearch, btnNotifications, btnUserAvatar, lblUserName });

            // Responsive Logic
            pnlHeader.Resize += (s, e) => {
                // 1. Center Search
                txtSearch.Location = new Point((pnlHeader.Width - txtSearch.Width) / 2, 20);

                // 2. Adjust User Controls relative to Window Controls
                int rightEdge = pnlHeader.Width - 140; // Leave 140px for Min/Max/Close
                btnUserAvatar.Location = new Point(rightEdge - 40, 24);
                lblUserName.Location = new Point(rightEdge - 120, 28);
                btnNotifications.Location = new Point(rightEdge - 160, 25);
            };

            this.Controls.Add(pnlHeader);
        }

        private void BuildWindowControls()
        {
            // Initial Creation
            btnMinimize = CreateWinControl(IconChar.WindowMinimize, 120);
            btnMaximize = CreateWinControl(IconChar.WindowRestore, 80); // Start with Restore icon since we are Maximized
            btnClose = CreateWinControl(IconChar.Xmark, 40);

            // Events
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            // Toggle Logic for Square Button
            btnMaximize.Click += (s, e) => {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    btnMaximize.IconChar = IconChar.Square; // Change to Square when normal
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    btnMaximize.IconChar = IconChar.WindowRestore; // Change to Restore icon when maximized
                }
            };

            btnClose.Click += (s, e) => System.Windows.Forms.Application.Exit();

            pnlHeader.Controls.AddRange(new Control[] { btnMinimize, btnMaximize, btnClose });
        }

        private IconPictureBox CreateWinControl(IconChar icon, int rightOffset)
        {
            var btn = new IconPictureBox
            {
                IconChar = icon,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(30, 30),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right // Crucial for responsiveness
            };
            btn.Location = new Point(this.Width - rightOffset, 15);

            // Ensure position updates on resize specifically (Backup to Anchor)
            pnlHeader.Resize += (s, e) => btn.Left = pnlHeader.Width - rightOffset;

            // Hover
            btn.MouseEnter += (s, e) => btn.IconColor = (icon == IconChar.Xmark) ? Color.Red : clrPrimary;
            btn.MouseLeave += (s, e) => btn.IconColor = Color.Gray;

            return btn;
        }

        private Panel CreateNavButton(string text, IconChar icon, bool isActive, string tabName)
        {
            // Remove blue highlight - always use transparent background
            var btnPanel = new Panel { Dock = DockStyle.Top, Height = 55, Cursor = Cursors.Hand, BackColor = Color.Transparent };
            // Remove the white indicator bar for active state
            // if (isActive) btnPanel.Controls.Add(new Panel { Width = 4, Dock = DockStyle.Left, BackColor = Color.White });

            // Keep text and icon styling but without blue background
            var ico = new IconPictureBox { IconChar = icon, IconColor = isActive ? Color.White : Color.FromArgb(156, 163, 175), IconSize = 20, Size = new Size(30, 55), SizeMode = PictureBoxSizeMode.CenterImage, Location = new Point(20, 0), BackColor = Color.Transparent };
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular), ForeColor = isActive ? Color.White : Color.FromArgb(156, 163, 175), AutoSize = true, Location = new Point(55, 17) };

            btnPanel.Controls.Add(ico);
            btnPanel.Controls.Add(lbl);
            
            // Store tab name in Tag for reference
            btnPanel.Tag = tabName;
            
            // Wire up click event
            btnPanel.Click += (s, e) => ((PropertyManagementMainForm)this).SwitchToTab(tabName);
            ico.Click += (s, e) => ((PropertyManagementMainForm)this).SwitchToTab(tabName);
            lbl.Click += (s, e) => ((PropertyManagementMainForm)this).SwitchToTab(tabName);

            // Hover effect - same for all buttons (no blue highlight)
            btnPanel.MouseEnter += (s, e) => 
            { 
                btnPanel.BackColor = Color.FromArgb(30, 50, 70); // Dark gray hover, not blue
                lbl.ForeColor = Color.White; 
                ico.IconColor = Color.White; 
            };
            btnPanel.MouseLeave += (s, e) => 
            { 
                btnPanel.BackColor = Color.Transparent; // Always transparent, no blue
                lbl.ForeColor = isActive ? Color.White : Color.FromArgb(156, 163, 175); 
                ico.IconColor = isActive ? Color.White : Color.FromArgb(156, 163, 175); 
            };
            
            return btnPanel;
        }

        #endregion
    }
}