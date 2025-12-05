using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using EstateXpert.Presentation.Forms.SubForms.Admin; // Ensure this namespace matches your sub-forms
using EstateXpert.Presentation.Utilities;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    public partial class AdminDashboardMainForm : Form
    {
        // Color Palette
        protected Color clrSidebar = Color.FromArgb(30, 41, 59);
        protected Color clrBackground = Color.FromArgb(241, 245, 249);
        protected Color clrCardBg = Color.White;
        protected Color clrTextPrimary = Color.FromArgb(15, 23, 42);
        protected Color clrTextSecondary = Color.FromArgb(100, 116, 139);
        protected Color clrAccentGreen = Color.FromArgb(16, 185, 129);
        protected Color clrAccentBlue = Color.FromArgb(59, 130, 246);
        protected Color clrAccentDarkBlue = Color.FromArgb(30, 58, 138);

        // Tab Panels
        private Panel pnlAnalyticsOverview;
        private Panel pnlUserManagement;
        private Panel pnlCommissionManagement;
        private Panel pnlReportsHub;
        private Panel pnlDearth;
        private Panel pnlOncors;

        // Current active tab
        private Panel? _activeTab;
        private Panel? _activeNavButton;
        internal Dictionary<string, Panel> _navButtons = new Dictionary<string, Panel>(); // Store navigation buttons by tab name

        public AdminDashboardMainForm()
        {
            InitializeComponent();
            Load += AdminDashboardMainForm_Load;
            Resize += AdminDashboardMainForm_Resize;
        }

        // --- Logic & Events ---

        private void AdminDashboardMainForm_Load(object sender, EventArgs e)
        {
            SwitchToTab("Analytics Overview");
        }

        private void AdminDashboardMainForm_Resize(object sender, EventArgs e)
        {
            if (_activeTab == pnlAnalyticsOverview) ResizeAnalyticsCharts();
        }

        public void SwitchToTab(string tabName)
        {
            if (pnlMainContent == null) return;

            // Update active navigation button
            UpdateActiveNavButton(tabName);

            // Hide all tabs
            if (pnlAnalyticsOverview != null) pnlAnalyticsOverview.Visible = false;
            if (pnlUserManagement != null) pnlUserManagement.Visible = false;
            if (pnlCommissionManagement != null) pnlCommissionManagement.Visible = false;
            if (pnlReportsHub != null) pnlReportsHub.Visible = false;
            if (pnlDearth != null) pnlDearth.Visible = false;
            if (pnlOncors != null) pnlOncors.Visible = false;

            // Show selected tab
            switch (tabName)
            {
                case "Dearth":
                    if (pnlDearth == null) BuildDearthTab();
                    if (!pnlMainContent.Controls.Contains(pnlDearth))
                        pnlMainContent.Controls.Add(pnlDearth);
                    pnlDearth.Visible = true;
                    pnlDearth.BringToFront();
                    pnlDearth.Dock = DockStyle.Fill;
                    _activeTab = pnlDearth;
                    break;
                case "Oncors":
                    if (pnlOncors == null) BuildOncorsTab();
                    if (!pnlMainContent.Controls.Contains(pnlOncors))
                        pnlMainContent.Controls.Add(pnlOncors);
                    pnlOncors.Visible = true;
                    pnlOncors.BringToFront();
                    pnlOncors.Dock = DockStyle.Fill;
                    _activeTab = pnlOncors;
                    break;
                case "Analytics Overview":
                    if (pnlAnalyticsOverview == null) BuildAnalyticsOverviewTab();
                    if (!pnlMainContent.Controls.Contains(pnlAnalyticsOverview))
                        pnlMainContent.Controls.Add(pnlAnalyticsOverview);
                    pnlAnalyticsOverview.Visible = true;
                    pnlAnalyticsOverview.BringToFront();
                    pnlAnalyticsOverview.Dock = DockStyle.Fill;
                    _activeTab = pnlAnalyticsOverview;
                    ResizeAnalyticsCharts();
                    break;
                case "User Management":
                    if (pnlUserManagement == null) BuildUserManagementTab();
                    if (!pnlMainContent.Controls.Contains(pnlUserManagement))
                        pnlMainContent.Controls.Add(pnlUserManagement);
                    pnlUserManagement.Visible = true;
                    pnlUserManagement.BringToFront();
                    pnlUserManagement.Dock = DockStyle.Fill;
                    _activeTab = pnlUserManagement;
                    break;
                case "Commission Management":
                    if (pnlCommissionManagement == null) BuildCommissionManagementTab();
                    if (!pnlMainContent.Controls.Contains(pnlCommissionManagement))
                        pnlMainContent.Controls.Add(pnlCommissionManagement);
                    pnlCommissionManagement.Visible = true;
                    pnlCommissionManagement.BringToFront();
                    pnlCommissionManagement.Dock = DockStyle.Fill;
                    _activeTab = pnlCommissionManagement;
                    break;
                case "Reports Hub":
                    if (pnlReportsHub == null) BuildReportsHubTab();
                    if (!pnlMainContent.Controls.Contains(pnlReportsHub))
                        pnlMainContent.Controls.Add(pnlReportsHub);
                    pnlReportsHub.Visible = true;
                    pnlReportsHub.BringToFront();
                    pnlReportsHub.Dock = DockStyle.Fill;
                    _activeTab = pnlReportsHub;
                    break;
            }

            UpdateActiveNavButton(tabName);
        }

        // --- Analytics Tab ---
        private void BuildAnalyticsOverviewTab()
        {
            pnlAnalyticsOverview = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 10, 30, 30), AutoScroll = true };

            // Add content panels in correct order (top to bottom)
            var pnlTopRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 300,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = false,
                Margin = new Padding(0, 0, 0, 20),
                BackColor = Color.Transparent,
                Tag = "TopRow"
            };

            pnlTopRow.Controls.Add(CreateChartCard("Total Revenue (YTD)", "$69,900", new CustomAreaChart { Dock = DockStyle.Fill, Height = 200 }));
            pnlTopRow.Controls.Add(CreateChartCard("Property Type Distribution", "", new CustomDonutChart { Dock = DockStyle.Fill, Height = 200 }));
            pnlTopRow.Controls.Add(CreateActivityCard());
            pnlAnalyticsOverview.Controls.Add(pnlTopRow);

            var pnlBottomRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 300,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = false,
                BackColor = Color.Transparent,
                Tag = "BottomRow"
            };

            pnlBottomRow.Controls.Add(CreateUserTableCard());
            pnlBottomRow.Controls.Add(CreateChartCard("Commission Overview", "", new CustomBarChart { Dock = DockStyle.Fill, Height = 200 }));
            pnlBottomRow.Controls.Add(CreateHealthCard());
            pnlAnalyticsOverview.Controls.Add(pnlBottomRow);

            pnlTopRow.Resize += (s, e) => ResizeChartCards(pnlTopRow);
            pnlBottomRow.Resize += (s, e) => ResizeChartCards(pnlBottomRow);
        }

        // --- User Management Tab ---
        private void BuildUserManagementTab()
        {
            pnlUserManagement = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground };
            var userManagementForm = new UserManagementForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill, Visible = true };
            pnlUserManagement.Controls.Add(userManagementForm);
            userManagementForm.Show();
        }

        // --- Commission Management Tab ---
        private void BuildCommissionManagementTab()
        {
            pnlCommissionManagement = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground };
            var commissionForm = new CommissionManagementForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill, Visible = true };
            pnlCommissionManagement.Controls.Add(commissionForm);
            commissionForm.Show();
        }

        // --- Reports Hub Tab ---
        private void BuildReportsHubTab()
        {
            pnlReportsHub = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 10, 30, 30), AutoScroll = true };

            var pnlReports = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = false,
                Padding = new Padding(0, 10, 0, 0)
            };

            pnlReports.Controls.Add(CreateReportCard("Sales Report", "Monthly sales performance", IconChar.ChartLine, () => new SalesReportDialog().ShowDialog(this)));
            pnlReports.Controls.Add(CreateReportCard("Commission Report", "Agent payout breakdown", IconChar.MoneyBillWave, () => new CommissionReportDialog().ShowDialog(this)));
            pnlReports.Controls.Add(CreateReportCard("Commission Calculator", "Calculate agent splits", IconChar.Calculator, () => new CommissionCalculatorDialog().ShowDialog(this)));
            pnlReports.Controls.Add(CreateReportCard("Commission Details", "View transaction details", IconChar.FileInvoice, () => new CommissionDetailsDialog().ShowDialog(this)));

            pnlReports.Resize += (s, e) => ResizeReportCards(pnlReports);

            pnlReportsHub.Controls.Add(pnlReports);
        }

        // --- Helper Methods (Resizing, Card Creation) ---
        private void ResizeAnalyticsCharts()
        {
            if (pnlAnalyticsOverview == null || !pnlAnalyticsOverview.Visible) return;
            foreach (Control ctrl in pnlAnalyticsOverview.Controls)
            {
                if (ctrl is FlowLayoutPanel flp && (flp.Tag?.ToString() == "TopRow" || flp.Tag?.ToString() == "BottomRow"))
                    ResizeChartCards(flp);
            }
        }

        private void ResizeChartCards(FlowLayoutPanel container)
        {
            int availableWidth = container.ClientSize.Width;
            if (availableWidth <= 0) return;
            int cardCount = container.Controls.Count;
            if (cardCount == 0) return;

            int minCardWidth = 300;
            int maxCardWidth = 400;
            int margin = 20;

            int cardsPerRow = Math.Max(1, Math.Min(3, (availableWidth + margin) / (minCardWidth + margin)));
            int totalMargin = (cardsPerRow - 1) * margin;
            int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

            foreach (Control card in container.Controls)
            {
                if (card is Panel wrapper) wrapper.Width = cardWidth;
            }
        }

        private void ResizeReportCards(FlowLayoutPanel container)
        {
            int availableWidth = container.ClientSize.Width;
            if (availableWidth <= 0) return;
            int cardCount = container.Controls.Count;
            if (cardCount == 0) return;

            int minCardWidth = 250;
            int maxCardWidth = 300;
            int margin = 20;

            int cardsPerRow = Math.Max(1, Math.Min(4, (availableWidth + margin) / (minCardWidth + margin)));
            int totalMargin = (cardsPerRow - 1) * margin;
            int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

            foreach (Control card in container.Controls)
            {
                if (card is Panel) card.Width = cardWidth;
            }
        }

        private Panel CreateChartCard(string title, string badgeValue, Control chartControl)
        {
            var wrapper = new Panel
            {
                Size = new Size(350, 280),
                Margin = new Padding(0, 0, 20, 20),
                MinimumSize = new Size(300, 280),
                MaximumSize = new Size(400, 280),
                BackColor = Color.Transparent
            };
            var card = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(15)
            };

            var hdr = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 11F, FontStyle.Bold), AutoSize = true, Location = new Point(0, 5) };
            hdr.Controls.Add(lblTitle);

            if (!string.IsNullOrEmpty(badgeValue))
            {
                var badge = new RoundedPanel { Size = new Size(80, 30), BackColor = clrAccentGreen, CornerRadius = 8, Location = new Point(card.Width - 100, 0), Anchor = AnchorStyles.Top | AnchorStyles.Right };
                var lblVal = new Label { Text = badgeValue, ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.Transparent };
                badge.Controls.Add(lblVal);
                hdr.Controls.Add(badge);
            }

            card.Controls.Add(chartControl);
            card.Controls.Add(hdr);
            wrapper.Controls.Add(card);
            return wrapper;
        }

        private Panel CreateActivityCard()
        {
            var wrapper = new Panel { Size = new Size(350, 280), Margin = new Padding(0, 0, 20, 20), MinimumSize = new Size(300, 280), MaximumSize = new Size(400, 280) };
            var card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = clrCardBg, CornerRadius = 15, Padding = new Padding(15) };
            var lblTitle = new Label { Text = "Recent Activity Feed", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.Transparent };

            AddActivityItem(flow, IconChar.Home, "New Listing Added", "9 pm", Color.Orange);
            AddActivityItem(flow, IconChar.User, "Agent: Sarah J.", "0:34 pm", clrAccentBlue);
            AddActivityItem(flow, IconChar.Comment, "Agent: Dulle", "0:14 pm", Color.Brown);
            AddActivityItem(flow, IconChar.ChartLine, "Agent: Varah J.", "0:07 pm", clrSidebar);
            AddActivityItem(flow, IconChar.Check, "System Update", "0:06 pm", clrAccentGreen);

            card.Controls.Add(flow);
            card.Controls.Add(lblTitle);
            wrapper.Controls.Add(card);
            return wrapper;
        }

        private void AddActivityItem(FlowLayoutPanel parent, IconChar icon, string text, string time, Color color)
        {
            var pnl = new Panel { Width = 300, Height = 50, Margin = new Padding(0, 0, 0, 5) };
            var icoBg = new RoundedPanel { Size = new Size(36, 36), BackColor = color, CornerRadius = 10, Location = new Point(0, 5) };
            var ico = new IconPictureBox { IconChar = icon, IconColor = Color.White, BackColor = Color.Transparent, Size = new Size(20, 20), IconSize = 20, Dock = DockStyle.Fill, Padding = new Padding(8) };
            ico.SizeMode = PictureBoxSizeMode.CenterImage;
            icoBg.Controls.Add(ico);

            var lblText = new Label { Text = text, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(45, 5), AutoSize = true };
            var lblTime = new Label { Text = time, Font = new Font("Segoe UI", 8F), ForeColor = Color.Gray, Location = new Point(240, 5), AutoSize = true };

            pnl.Controls.Add(icoBg);
            pnl.Controls.Add(lblText);
            pnl.Controls.Add(lblTime);
            parent.Controls.Add(pnl);
        }

        private Panel CreateUserTableCard()
        {
            var wrapper = new Panel { Size = new Size(350, 280), Margin = new Padding(0, 0, 20, 20), MinimumSize = new Size(300, 280), MaximumSize = new Size(400, 280) };
            var card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = clrCardBg, CornerRadius = 15, Padding = new Padding(15) };
            var lblTitle = new Label { Text = "User Management Quick View", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, AutoScroll = true, BackColor = Color.Transparent };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

            table.Controls.Add(new Label { Text = "Name", Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Color.Gray }, 0, 0);
            table.Controls.Add(new Label { Text = "Role", Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Color.Gray }, 1, 0);
            table.Controls.Add(new Label { Text = "Status", Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Color.Gray }, 2, 0);

            AddUserRow(table, 1, "John Doe", "Agent", "Active");
            AddUserRow(table, 2, "Jane Smith", "Vendor", "Active");
            AddUserRow(table, 3, "Admin User", "Admin", "Active");
            AddUserRow(table, 4, "Mike Johnson", "Vendor", "Active");

            card.Controls.Add(table);
            card.Controls.Add(lblTitle);
            wrapper.Controls.Add(card);
            return wrapper;
        }

        private void AddUserRow(TableLayoutPanel table, int row, string name, string role, string status)
        {
            var pnlName = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0) };
            var avatar = new IconPictureBox { IconChar = IconChar.UserCircle, IconColor = Color.Gray, Size = new Size(24, 24) };
            var lblName = new Label { Text = name, AutoSize = true, Padding = new Padding(0, 4, 0, 0) };
            pnlName.Controls.Add(avatar);
            pnlName.Controls.Add(lblName);

            table.Controls.Add(pnlName, 0, row);
            table.Controls.Add(new Label { Text = role, AutoSize = true, Padding = new Padding(0, 5, 0, 5) }, 1, row);
            table.Controls.Add(new Label { Text = status, AutoSize = true, Padding = new Padding(0, 5, 0, 5) }, 2, row);
        }

        private Panel CreateHealthCard()
        {
            var wrapper = new Panel { Size = new Size(350, 280), Margin = new Padding(0, 0, 20, 20), MinimumSize = new Size(300, 280), MaximumSize = new Size(400, 280) };
            var card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = clrCardBg, CornerRadius = 15, Padding = new Padding(15) };
            var lblTitle = new Label { Text = "System Health", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, BackColor = Color.Transparent };

            AddHealthItem(flow, "Server Load");
            AddHealthItem(flow, "Database");
            AddHealthItem(flow, "API Services");

            card.Controls.Add(flow);
            card.Controls.Add(lblTitle);
            wrapper.Controls.Add(card);
            return wrapper;
        }

        private void AddHealthItem(FlowLayoutPanel parent, string text)
        {
            var pnl = new Panel { Width = 250, Height = 40 };
            var ico = new IconPictureBox { IconChar = IconChar.CheckCircle, IconColor = clrAccentGreen, Size = new Size(24, 24), Location = new Point(0, 5) };
            var lbl = new Label { Text = text, Location = new Point(30, 8), AutoSize = true };
            pnl.Controls.Add(ico);
            pnl.Controls.Add(lbl);
            parent.Controls.Add(pnl);
        }

        private Panel CreateReportCard(string title, string description, IconChar icon, Action onClick)
        {
            var card = new Panel
            {
                Size = new Size(280, 180),
                Margin = new Padding(0, 0, 20, 20),
                MinimumSize = new Size(250, 180),
                MaximumSize = new Size(300, 180),
                Cursor = Cursors.Hand
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            var iconBox = new IconPictureBox
            {
                IconChar = icon,
                IconColor = clrAccentBlue,
                IconSize = 40,
                Size = new Size(50, 50),
                Location = new Point(0, 0),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 60),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 90),
                AutoSize = true,
                MaximumSize = new Size(240, 0)
            };

            card.Click += (s, e) => onClick();
            roundedCard.Click += (s, e) => onClick();
            iconBox.Click += (s, e) => onClick();
            lblTitle.Click += (s, e) => onClick();
            lblDesc.Click += (s, e) => onClick();

            roundedCard.Controls.Add(lblDesc);
            roundedCard.Controls.Add(lblTitle);
            roundedCard.Controls.Add(iconBox);
            card.Controls.Add(roundedCard);

            card.MouseEnter += (s, e) => roundedCard.BackColor = Color.FromArgb(250, 250, 250);
            card.MouseLeave += (s, e) => roundedCard.BackColor = clrCardBg;

            return card;
        }

        // --- Custom Chart Controls (FIXED) ---
        public class CustomAreaChart : Control
        {
            public CustomAreaChart()
            {
                this.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                this.BackColor = Color.Transparent;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width <= 0 || Height <= 0) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var points = new PointF[]
                {
                    new PointF(0, Height),
                    new PointF(0, Height * 0.8f),
                    new PointF(Width * 0.2f, Height * 0.6f),
                    new PointF(Width * 0.4f, Height * 0.65f),
                    new PointF(Width * 0.6f, Height * 0.3f),
                    new PointF(Width * 0.8f, Height * 0.4f),
                    new PointF(Width, Height * 0.1f),
                    new PointF(Width, Height)
                };

                using (var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(100, 16, 185, 129), Color.Transparent, 90))
                {
                    g.FillPolygon(brush, points);
                }
                using (var pen = new Pen(Color.FromArgb(16, 185, 129), 3))
                {
                    g.DrawLines(pen, points);
                }
            }
        }

        public class CustomDonutChart : Control
        {
            public CustomDonutChart()
            {
                this.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                this.BackColor = Color.Transparent;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width <= 40 || Height <= 40) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int size = Math.Min(Width, Height) - 40;
                var rect = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
                float thickness = size * 0.25f;

                using (var pen1 = new Pen(Color.FromArgb(30, 41, 59), thickness))
                using (var pen2 = new Pen(Color.FromArgb(59, 130, 246), thickness))
                using (var pen3 = new Pen(Color.FromArgb(203, 213, 225), thickness))
                {
                    g.DrawArc(pen1, rect, 0, 200);
                    g.DrawArc(pen2, rect, 200, 110);
                    g.DrawArc(pen3, rect, 310, 50);
                }

                var font = new Font("Segoe UI", 8);
                var brush = Brushes.Gray;
                g.DrawString("� Res  � Com  � Land", font, brush, Width / 2 - 45, Height - 20);
            }
        }

        public class CustomBarChart : Control
        {
            public CustomBarChart()
            {
                this.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                this.BackColor = Color.Transparent;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (Width <= 0 || Height <= 0) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                float[] values = { 0.4f, 0.7f, 0.3f, 0.9f, 0.5f, 0.8f, 0.4f, 0.6f };
                float barWidth = Width / (values.Length * 2f);
                float gap = barWidth;

                using (var brushNormal = new SolidBrush(Color.FromArgb(30, 41, 59)))
                using (var brushHighlight = new SolidBrush(Color.FromArgb(59, 130, 246)))
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        float h = Height * values[i];
                        float x = gap + (i * (barWidth + gap));
                        float y = Height - h;

                        var b = (i == 3 || i == 5) ? brushHighlight : brushNormal;
                        g.FillRectangle(b, x, y, barWidth, h);
                    }
                }
            }
        }

        // --- Helper Class: RoundedPanel ---
        public class RoundedPanel : Panel
        {
            public int CornerRadius { get; set; } = 15;
            public RoundedPanel()
            {
                this.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                this.BackColor = Color.Transparent;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                // Do NOT call base.OnPaint if you want full control or transparency
                // base.OnPaint(e); 
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = this.ClientRectangle; rect.Width--; rect.Height--;
                using (var path = GetRoundedPath(rect, CornerRadius))
                using (var brush = new SolidBrush(this.BackColor)) { e.Graphics.FillPath(brush, path); }
            }
            private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                float r = radius;
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseFigure(); return path;
            }
        }

        private void BuildDearthTab()
        {
            pnlDearth = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(40), AutoScroll = true };

            var lblTitle = new Label
            {
                Text = "Dearth Section",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent
            };

            var lblInfo = new Label
            {
                Text = "This section is under development.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = clrTextSecondary,
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };

            pnlDearth.Controls.Add(lblInfo);
            pnlDearth.Controls.Add(lblTitle);
        }

        private void BuildOncorsTab()
        {
            pnlOncors = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(40), AutoScroll = true };

            var lblTitle = new Label
            {
                Text = "Oncors Settings",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent
            };

            var lblInfo = new Label
            {
                Text = "Configure application settings here.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = clrTextSecondary,
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };

            pnlOncors.Controls.Add(lblInfo);
            pnlOncors.Controls.Add(lblTitle);
        }

        /// <summary>
        /// Updates the active navigation button styling based on the selected tab.
        /// </summary>
        private void UpdateActiveNavButton(string tabName)
        {
            try
            {
                // Update all navigation buttons
                foreach (var kvp in _navButtons)
                {
                    var btnPanel = kvp.Value;
                    bool isActive = kvp.Key == tabName;

                    // Find the icon and label controls
                    var ico = btnPanel.Controls.OfType<IconPictureBox>().FirstOrDefault();
                    var lbl = btnPanel.Controls.OfType<Label>().FirstOrDefault();

                    if (ico != null && lbl != null)
                    {
                        // Update styling based on active state - no blue background, just bold/white
                        lbl.Font = new Font("Segoe UI", 11F, isActive ? FontStyle.Bold : FontStyle.Regular);
                        lbl.ForeColor = isActive ? Color.White : Color.FromArgb(200, 210, 220);
                        ico.IconColor = isActive ? Color.White : Color.FromArgb(160, 174, 192);
                        
                        // Remove blue background - always transparent
                        btnPanel.BackColor = Color.Transparent;
                        
                        // Remove any active indicator bars
                        var indicatorBar = btnPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Left && p.Width == 4);
                        if (indicatorBar != null)
                        {
                            btnPanel.Controls.Remove(indicatorBar);
                            indicatorBar.Dispose();
                        }
                    }
                }

                _activeNavButton = _navButtons.ContainsKey(tabName) ? _navButtons[tabName] : null;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Active Nav Button", isCritical: false);
            }
        }
    }
}