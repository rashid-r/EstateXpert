using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using EstateXpert.Presentation.Forms.SubForms.Agent;
using EstateXpert.Presentation.Utilities;
using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    public partial class AgentDashboardMainForm : Form
    {
        // Color Palette
        protected Color clrSidebar = Color.FromArgb(30, 35, 48);
        protected Color clrBackground = Color.FromArgb(241, 245, 249);
        protected Color clrCardBg = Color.White;
        protected Color clrTextPrimary = Color.FromArgb(15, 23, 42);
        protected Color clrTextSecondary = Color.FromArgb(100, 116, 139);
        protected Color clrAccentBlue = Color.FromArgb(37, 99, 235);
        protected Color clrAccentGreen = Color.FromArgb(34, 197, 94);

        // Tab Panels
        private Panel pnlDashboard;
        private Panel pnlMyTasks;
        private Panel pnlVisitSchedule;
        private Panel pnlCommissionPipeline;
        private Panel pnlSettings;
        private Panel pnlHelp;

        // Current active tab
        private Panel? _activeTab;
        private Panel? _activeNavButton;
        internal Dictionary<string, Panel> _navButtons = new Dictionary<string, Panel>(); // Store navigation buttons by tab name

        // Mock Data
        private List<VisitData> _visits = new List<VisitData>();
        private List<CommissionData> _commissions = new List<CommissionData>();

        private readonly IVisitService _visitService;

        public AgentDashboardMainForm(IVisitService visitService)
        {
            _visitService = visitService;
            InitializeComponent();
            Load += AgentDashboardMainForm_Load;
            Resize += AgentDashboardMainForm_Resize;
        }

        private void AgentDashboardMainForm_Load(object sender, EventArgs e)
        {
            LoadMockData();
            SwitchToTab("Dashboard");
        }

        private void AgentDashboardMainForm_Resize(object sender, EventArgs e)
        {
            if (_activeTab == pnlDashboard || _activeTab == pnlMyTasks)
            {
                ResizeKPICards();
            }
        }

        private async void LoadMockData()
        {
            try
            {
                if (_visitService != null)
                {
                    var visits = await _visitService.GetAllVisitsAsync();
                    _visits = visits.Select(v => new VisitData
                    {
                        VisitId = v.VisitId,
                        PropertyTitle = v.PropertyTitle ?? "Property",
                        BuyerName = v.BuyerFullName ?? v.BuyerName ?? "Client",
                        BuyerPhone = v.BuyerPhone ?? "",
                        ScheduledDate = v.ScheduledDate ?? DateTime.Now,
                        Status = v.Status ?? "Scheduled",
                        Address = "N/A"
                    }).ToList();
                }
            }
            catch
            {
                // Fallback to mock data on error
                _visits = new List<VisitData>
                {
                    new VisitData { VisitId = 1, PropertyTitle = "Luxury Villa in Kochi", BuyerName = "John Doe", BuyerPhone = "9876543210", ScheduledDate = DateTime.Now.AddHours(2), Status = "Completed", Address = "123 Main St, Kochi" },
                    new VisitData { VisitId = 2, PropertyTitle = "Modern Apartment", BuyerName = "Jane Smith", BuyerPhone = "9876543211", ScheduledDate = DateTime.Now.AddHours(5), Status = "Completed", Address = "456 Park Ave, Trivandrum" },
                    new VisitData { VisitId = 3, PropertyTitle = "Seaside Bungalow", BuyerName = "Bob Johnson", BuyerPhone = "9876543212", ScheduledDate = DateTime.Now.AddHours(8), Status = "Scheduled", Address = "789 Beach Rd, Calicut" },
                    new VisitData { VisitId = 4, PropertyTitle = "City Center Flat", BuyerName = "Alice Brown", BuyerPhone = "9876543213", ScheduledDate = DateTime.Now.AddHours(10), Status = "Scheduled", Address = "321 Downtown, Kochi" },
                    new VisitData { VisitId = 5, PropertyTitle = "Garden View House", BuyerName = "Charlie Wilson", BuyerPhone = "9876543214", ScheduledDate = DateTime.Now.AddHours(12), Status = "Scheduled", Address = "555 Garden Lane, Kochi" }
                };

                _commissions = new List<CommissionData>
                {
                    new CommissionData { CommissionId = 1, PropertyTitle = "Luxury Villa in Kochi", Amount = 50000, Status = "Pending", Date = DateTime.Now.AddDays(-5) },
                    new CommissionData { CommissionId = 2, PropertyTitle = "Modern Apartment", Amount = 35000, Status = "Paid", Date = DateTime.Now.AddDays(-3) },
                    new CommissionData { CommissionId = 3, PropertyTitle = "Seaside Bungalow", Amount = 75000, Status = "Pending", Date = DateTime.Now.AddDays(-2) },
                    new CommissionData { CommissionId = 4, PropertyTitle = "City Center Flat", Amount = 25000, Status = "Paid", Date = DateTime.Now.AddDays(-1) },
                    new CommissionData { CommissionId = 5, PropertyTitle = "Garden View House", Amount = 40000, Status = "Paid", Date = DateTime.Now.AddDays(-7) }
                };
            }
        }

        public void SwitchToTab(string tabName)
        {
            if (pnlMainContent == null) return;

            // Hide all tabs
            if (pnlDashboard != null) pnlDashboard.Visible = false;
            if (pnlMyTasks != null) pnlMyTasks.Visible = false;
            if (pnlVisitSchedule != null) pnlVisitSchedule.Visible = false;
            if (pnlCommissionPipeline != null) pnlCommissionPipeline.Visible = false;
            if (pnlSettings != null) pnlSettings.Visible = false;
            if (pnlHelp != null) pnlHelp.Visible = false;

            // Show selected tab
            switch (tabName)
            {
                case "Dashboard":
                    if (pnlDashboard == null) BuildDashboardTab();
                    if (!pnlMainContent.Controls.Contains(pnlDashboard))
                        pnlMainContent.Controls.Add(pnlDashboard);
                    pnlDashboard.Visible = true;
                    pnlDashboard.BringToFront();
                    pnlDashboard.Dock = DockStyle.Fill;
                    _activeTab = pnlDashboard;
                    ResizeKPICards();
                    break;
                case "My Tasks":
                    if (pnlMyTasks == null) BuildMyTasksTab();
                    if (!pnlMainContent.Controls.Contains(pnlMyTasks))
                        pnlMainContent.Controls.Add(pnlMyTasks);
                    pnlMyTasks.Visible = true;
                    pnlMyTasks.BringToFront();
                    pnlMyTasks.Dock = DockStyle.Fill;
                    _activeTab = pnlMyTasks;
                    ResizeKPICards();
                    break;
                case "Visit Schedule":
                    if (pnlVisitSchedule == null) BuildVisitScheduleTab();
                    if (!pnlMainContent.Controls.Contains(pnlVisitSchedule))
                        pnlMainContent.Controls.Add(pnlVisitSchedule);
                    pnlVisitSchedule.Visible = true;
                    pnlVisitSchedule.BringToFront();
                    pnlVisitSchedule.Dock = DockStyle.Fill;
                    _activeTab = pnlVisitSchedule;
                    break;
                case "Commission Pipeline":
                    if (pnlCommissionPipeline == null) BuildCommissionPipelineTab();
                    if (!pnlMainContent.Controls.Contains(pnlCommissionPipeline))
                        pnlMainContent.Controls.Add(pnlCommissionPipeline);
                    pnlCommissionPipeline.Visible = true;
                    pnlCommissionPipeline.BringToFront();
                    pnlCommissionPipeline.Dock = DockStyle.Fill;
                    _activeTab = pnlCommissionPipeline;
                    break;
                case "Settings":
                    if (pnlSettings == null) BuildSettingsTab();
                    if (!pnlMainContent.Controls.Contains(pnlSettings))
                        pnlMainContent.Controls.Add(pnlSettings);
                    pnlSettings.Visible = true;
                    pnlSettings.BringToFront();
                    pnlSettings.Dock = DockStyle.Fill;
                    _activeTab = pnlSettings;
                    break;
                case "Help":
                    if (pnlHelp == null) BuildHelpTab();
                    if (!pnlMainContent.Controls.Contains(pnlHelp))
                        pnlMainContent.Controls.Add(pnlHelp);
                    pnlHelp.Visible = true;
                    pnlHelp.BringToFront();
                    pnlHelp.Dock = DockStyle.Fill;
                    _activeTab = pnlHelp;
                    break;
            }

            UpdateActiveNavButton(tabName);
        }

        private void UpdateActiveNavButton(string tabName)
        {
            try
            {
                // Update all navigation buttons
                foreach (var kvp in _navButtons)
                {
                    var btnPanel = kvp.Value;
                    bool isActive = kvp.Key == tabName || (kvp.Key == "Reports" && tabName == "Commission Pipeline");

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

        private void BuildDashboardTab()
        {
            pnlDashboard = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 20, 30, 30), AutoScroll = true };

            // Section Title
            var lblSectionTitle = new Label
            {
                Text = "My Tasks & Performance",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            // KPI Cards Strip
            var pnlKPIStrip = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 200,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = false,
                Margin = new Padding(0, 0, 0, 30),
                BackColor = Color.Transparent
            };
            pnlKPIStrip.Tag = "KPIStrip";

            int visitsToday = _visits.Count(v => v.ScheduledDate.Date == DateTime.Now.Date);
            int completedVisits = _visits.Count(v => v.ScheduledDate.Date == DateTime.Now.Date && v.Status == "Completed");
            int remainingVisits = visitsToday - completedVisits;
            int pendingActions = _visits.Count(v => v.Status == "Pending");
            decimal totalEarnings = _commissions.Where(c => c.Status == "Paid" && c.Date.Month == DateTime.Now.Month && c.Date.Year == DateTime.Now.Year).Sum(c => c.Amount);

            pnlKPIStrip.Controls.Add(CreateModernKPICard("Visits Today", visitsToday.ToString(), $"{completedVisits} Completed, {remainingVisits} Remaining", IconChar.Calendar, "👣"));
            pnlKPIStrip.Controls.Add(CreateModernKPICard("Pending Actions", pendingActions.ToString(), "Feedback Required", IconChar.Clock, "⏰"));
            pnlKPIStrip.Controls.Add(CreateModernKPICard("MTD Earnings", $"${totalEarnings:N0}", "", IconChar.MoneyBillWave, "💰", true));

            pnlKPIStrip.Resize += (s, e) => ResizeKPICards();

            // Bottom Section - Two columns with flexible height
            var pnlBottomSection = new Panel 
            { 
                Dock = DockStyle.Fill, 
                BackColor = Color.Transparent, 
                Padding = new Padding(0, 20, 0, 0) 
            };

            // Left: Visit Schedule Table
            var todayVisits = _visits.Where(v => v.ScheduledDate.Date == DateTime.Now.Date).Take(5).ToList();
            if (todayVisits.Count == 0)
            {
                // Add some sample visits for today if none exist
                todayVisits = _visits.Take(5).ToList();
            }
            var pnlVisitScheduleCard = CreateTableCard("Visit Schedule (Today)", todayVisits);
            pnlVisitScheduleCard.Dock = DockStyle.Left;
            pnlVisitScheduleCard.Width = (int)(pnlBottomSection.Width * 0.65); // 65% of available width
            pnlVisitScheduleCard.MinimumSize = new Size(600, 350);

            // Right: Performance Overview
            var pnlPerformanceCard = CreatePerformanceCard();
            pnlPerformanceCard.Dock = DockStyle.Fill;
            pnlPerformanceCard.Margin = new Padding(15, 0, 0, 0);
            pnlPerformanceCard.MinimumSize = new Size(300, 350);

            pnlBottomSection.Controls.Add(pnlPerformanceCard);
            pnlBottomSection.Controls.Add(pnlVisitScheduleCard);
            
            // Handle resize to maintain proportions
            pnlBottomSection.Resize += (s, e) =>
            {
                if (pnlVisitScheduleCard != null && pnlBottomSection.Width > 0)
                {
                    int newWidth = Math.Max(600, (int)(pnlBottomSection.Width * 0.65));
                    pnlVisitScheduleCard.Width = newWidth;
                }
            };
            
            // Add controls in correct order (bottom to top for Dock.Top)
            pnlDashboard.Controls.Add(pnlBottomSection);
            pnlDashboard.Controls.Add(pnlKPIStrip);
            pnlDashboard.Controls.Add(lblSectionTitle);
        }

        private void BuildMyTasksTab()
        {
            pnlMyTasks = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 20, 30, 30), AutoScroll = true };

            // Section Title
            var lblSectionTitle = new Label
            {
                Text = "My Tasks",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            // Tasks List
            var pnlTasksList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            // Add task items
            var taskItems = new[]
            {
                ("Complete visit feedback for Luxury Villa", "High Priority", "Due: Today"),
                ("Schedule follow-up with John Doe", "Medium Priority", "Due: Tomorrow"),
                ("Update property listing for Modern Apartment", "Low Priority", "Due: This Week")
            };

            foreach (var (title, priority, due) in taskItems)
            {
                var taskCard = CreateTaskCard(title, priority, due);
                pnlTasksList.Controls.Add(taskCard);
            }

            pnlMyTasks.Controls.Add(pnlTasksList);
            pnlMyTasks.Controls.Add(lblSectionTitle);
        }

        private Panel CreateTaskCard(string title, string priority, string due)
        {
            var card = new Panel
            {
                Size = new Size(800, 80),
                Margin = new Padding(0, 0, 0, 15),
                MinimumSize = new Size(700, 80),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblPriority = new Label
            {
                Text = priority,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 30),
                AutoSize = true
            };

            var lblDue = new Label
            {
                Text = due,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrAccentBlue,
                Location = new Point(500, 30),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            roundedCard.Controls.Add(lblDue);
            roundedCard.Controls.Add(lblPriority);
            roundedCard.Controls.Add(lblTitle);
            card.Controls.Add(roundedCard);

            return card;
        }

        private void ResizeKPICards()
        {
            Panel activePanel = _activeTab == pnlDashboard ? pnlDashboard : pnlMyTasks;
            if (activePanel == null || !activePanel.Visible) return;
            
            foreach (Control ctrl in activePanel.Controls)
            {
                if (ctrl is FlowLayoutPanel flp && flp.Tag?.ToString() == "KPIStrip")
                {
                    int availableWidth = flp.ClientSize.Width;
                    if (availableWidth <= 0) return;

                    int cardCount = flp.Controls.Count;
                    if (cardCount == 0) return;

                    int minCardWidth = 250;
                    int maxCardWidth = 350;
                    int margin = 20;

                    int cardsPerRow = Math.Max(1, Math.Min(3, (availableWidth + margin) / (minCardWidth + margin)));
                    int totalMargin = (cardsPerRow - 1) * margin;
                    int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

                    foreach (Control card in flp.Controls)
                    {
                        if (card is Panel)
                        {
                            card.Width = cardWidth;
                        }
                    }
                }
            }
        }

        private Panel CreateModernKPICard(string title, string value, string sub, IconChar icon, string emoji, bool hasChart = false)
        {
            var card = new Panel
            {
                Size = new Size(350, 180),
                Margin = new Padding(0, 0, 20, 20),
                MinimumSize = new Size(300, 180),
                MaximumSize = new Size(400, 180),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(44, 62, 80),
                CornerRadius = 15,
                Padding = new Padding(25)
            };

            // Emoji/Icon at top right
            var lblEmoji = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI", 32F),
                AutoSize = true,
                Location = new Point(260, 10),
                BackColor = Color.Transparent
            };

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 10),
                AutoSize = true
            };

            // Large Value
            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = hasChart ? clrAccentGreen : Color.White,
                Location = new Point(0, 50),
                AutoSize = true
            };

            // Subtitle
            var lblSub = new Label
            {
                Text = sub,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(0, 125),
                AutoSize = true
            };

            // Add chart icon if needed
            if (hasChart)
            {
                var chartIcon = new IconPictureBox
                {
                    IconChar = IconChar.ChartLine,
                    IconColor = Color.FromArgb(120, 144, 156),
                    IconSize = 60,
                    Size = new Size(80, 60),
                    Location = new Point(220, 80),
                    BackColor = Color.Transparent
                };
                roundedCard.Controls.Add(chartIcon);
            }

            roundedCard.Controls.Add(lblSub);
            roundedCard.Controls.Add(lblValue);
            roundedCard.Controls.Add(lblTitle);
            roundedCard.Controls.Add(lblEmoji);
            card.Controls.Add(roundedCard);

            return card;
        }

        private Panel CreateTableCard(string title, List<VisitData> visits)
        {
            var card = new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                Size = new Size(660, 40),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lblTitle);

            // Table Container
            var tableContainer = new Panel 
            { 
                Location = new Point(0, 50), 
                Size = new Size(660, 320),
                BackColor = Color.Transparent, 
                AutoScroll = true 
            };
            
            int yPos = 0;

            // Header Row
            var headerRow = new Panel 
            { 
                Location = new Point(0, yPos), 
                Size = new Size(640, 40), 
                BackColor = Color.FromArgb(248, 249, 250) 
            };
            headerRow.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, headerRow.Width - 1, headerRow.Height - 1);
            };
            AddTableLabel(headerRow, "Time", 10, true);
            AddTableLabel(headerRow, "Client Name", 100, true);
            AddTableLabel(headerRow, "Property Address", 280, true);
            AddTableLabel(headerRow, "Type", 500, true);
            tableContainer.Controls.Add(headerRow);
            yPos += 40;

            // Data Rows
            foreach (var visit in visits)
            {
                var row = new Panel 
                { 
                    Location = new Point(0, yPos), 
                    Size = new Size(640, 55), 
                    BackColor = Color.White 
                };
                
                AddTableLabel(row, visit.ScheduledDate.ToString("h:mm tt"), 10, false);
                AddTableLabel(row, visit.BuyerName ?? "Client", 100, false);
                AddTableLabel(row, visit.Address ?? "Property Address", 280, false);

                // Action Buttons
                var btnDetails = CreateSmallButton("Details", 500);
                btnDetails.Click += (s, e) =>
                {
                    var details = new VisitDetailsDialog(visit);
                    details.ShowDialog(this);
                };
                
                var btnFeedback = CreateSmallButton("Feedback", 580, Color.FromArgb(44, 62, 80));
                btnFeedback.Click += (s, e) =>
                {
                    var feedback = new VisitFeedbackDialog(visit);
                    if (feedback.ShowDialog(this) == DialogResult.OK)
                    {
                        // Refresh if needed
                    }
                };
                
                row.Controls.Add(btnDetails);
                row.Controls.Add(btnFeedback);

                // Add border
                row.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                        e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                tableContainer.Controls.Add(row);
                yPos += 55;
            }

            card.Controls.Add(tableContainer);
            return card;
        }

        private void AddTableLabel(Panel parent, string text, int x, bool isHeader)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", isHeader ? 9F : 10F, isHeader ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = isHeader ? clrTextSecondary : clrTextPrimary,
                Location = new Point(x, isHeader ? 10 : 15),
                AutoSize = true
            });
        }

        private BunifuButton CreateSmallButton(string text, int x, Color? bgColor = null)
        {
            return new BunifuButton
            {
                Text = text,
                Size = new Size(70, 28),
                Location = new Point(x, 11),
                BackColor1 = bgColor ?? Color.FromArgb(248, 249, 250),
                ForeColor = bgColor != null ? Color.White : clrTextPrimary,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private Panel CreatePerformanceCard()
        {
            var card = new RoundedPanel
            {
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            // Title
            var lblTitle = new Label
            {
                Text = "Performance Overview",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };
            card.Controls.Add(lblTitle);

            // Table Container
            var tableContainer = new Panel 
            { 
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 10, 0, 0)
            };
            
            int yPos = 0;

            // Header
            var headerRow = new Panel 
            { 
                Location = new Point(0, yPos), 
                Height = 40, 
                BackColor = Color.FromArgb(248, 249, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            headerRow.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, headerRow.Width - 1, headerRow.Height - 1);
            };
            AddTableLabel(headerRow, "Time", 10, true);
            AddTableLabel(headerRow, "Pesh'name", 100, true);
            AddTableLabel(headerRow, "Type", 190, true);
            tableContainer.Controls.Add(headerRow);
            yPos += 40;

            // Sample data
            var performanceData = new[]
            {
                ("Pell Frant", "Avdvdoll", "157pm"),
                ("Pell Frant", "Oodyiiar", "2,6pm"),
                ("Pell Frant", "Avuoifoll", "2,9pm"),
                ("Pell Frant", "Copelor", "1.5pm")
            };

            foreach (var (client, prop, time) in performanceData)
            {
                var row = new Panel 
                { 
                    Location = new Point(0, yPos), 
                    Height = 55, 
                    BackColor = Color.White,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                
                AddTableLabel(row, client, 10, false);
                AddTableLabel(row, prop, 100, false);
                AddTableLabel(row, time, 190, false);

                row.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                        e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                tableContainer.Controls.Add(row);
                yPos += 55;
            }
            
            // Update header and row widths when container resizes
            tableContainer.Resize += (s, e) =>
            {
                int width = tableContainer.Width;
                foreach (Control ctrl in tableContainer.Controls)
                {
                    if (ctrl is Panel panel)
                    {
                        panel.Width = width;
                    }
                }
            };

            card.Controls.Add(tableContainer);
            return card;
        }

        private void BuildVisitScheduleTab()
        {
            pnlVisitSchedule = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 0, 30, 30), AutoScroll = true };

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "Visit Schedule", Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = clrTextPrimary, Location = new Point(0, 10), AutoSize = true };
            pnlHeader.Controls.Add(lblTitle);
            pnlVisitSchedule.Controls.Add(pnlHeader);

            // Visit Grid
            var pnlVisitGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            foreach (var visit in _visits.OrderBy(v => v.ScheduledDate))
            {
                pnlVisitGrid.Controls.Add(CreateVisitCard(visit));
            }

            pnlVisitGrid.Resize += (s, e) => ResizeVisitCards(pnlVisitGrid);
            pnlVisitSchedule.Controls.Add(pnlVisitGrid);
        }

        private Panel CreateVisitCard(VisitData visit)
        {
            var card = new Panel
            {
                Size = new Size(800, 120),
                Margin = new Padding(0, 0, 0, 15),
                MinimumSize = new Size(700, 120),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            // Property Info
            var lblProperty = new Label
            {
                Text = visit.PropertyTitle,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblAddress = new Label
            {
                Text = visit.Address,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 25),
                AutoSize = true
            };

            // Buyer Info
            var lblBuyer = new Label
            {
                Text = $"Buyer: {visit.BuyerName}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 50),
                AutoSize = true
            };

            var lblPhone = new Label
            {
                Text = $"Phone: {visit.BuyerPhone}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 70),
                AutoSize = true
            };

            // Date/Time
            var lblDateTime = new Label
            {
                Text = visit.ScheduledDate.ToString("MMM dd, yyyy hh:mm tt"),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrAccentBlue,
                Location = new Point(500, 0),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // Status Badge
            var statusBadge = CreateStatusBadge(visit.Status);
            statusBadge.Location = new Point(500, 30);
            statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Action Buttons
            var pnlActions = new FlowLayoutPanel
            {
                Location = new Point(500, 70),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true
            };

            var btnDetails = new BunifuButton
            {
                Text = "View Details",
                Size = new Size(100, 30),
                Margin = new Padding(0, 0, 10, 0),
                BackColor1 = clrAccentBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDetails.Click += (s, e) =>
            {
                var details = new VisitDetailsDialog(visit);
                details.ShowDialog(this);
            };

            var btnFeedback = new BunifuButton
            {
                Text = "Add Feedback",
                Size = new Size(120, 30),
                BackColor1 = clrAccentGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFeedback.Click += (s, e) =>
            {
                var feedback = new VisitFeedbackDialog(visit);
                if (feedback.ShowDialog(this) == DialogResult.OK)
                {
                    // Refresh visit list if needed
                }
            };

            pnlActions.Controls.Add(btnDetails);
            pnlActions.Controls.Add(btnFeedback);

            roundedCard.Controls.Add(pnlActions);
            roundedCard.Controls.Add(statusBadge);
            roundedCard.Controls.Add(lblDateTime);
            roundedCard.Controls.Add(lblPhone);
            roundedCard.Controls.Add(lblBuyer);
            roundedCard.Controls.Add(lblAddress);
            roundedCard.Controls.Add(lblProperty);
            card.Controls.Add(roundedCard);

            return card;
        }

        private void ResizeVisitCards(FlowLayoutPanel container)
        {
            int availableWidth = container.ClientSize.Width;
            if (availableWidth <= 0) return;

            int cardWidth = Math.Max(700, availableWidth - 40);

            foreach (Control card in container.Controls)
            {
                if (card is Panel)
                {
                    card.Width = cardWidth;
                }
            }
        }

        private void BuildCommissionPipelineTab()
        {
            pnlCommissionPipeline = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 0, 30, 30), AutoScroll = true };

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "Commission Pipeline", Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = clrTextPrimary, Location = new Point(0, 10), AutoSize = true };
            pnlHeader.Controls.Add(lblTitle);
            pnlCommissionPipeline.Controls.Add(pnlHeader);

            // Commission Grid
            var pnlCommissionGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            foreach (var commission in _commissions.OrderByDescending(c => c.Date))
            {
                pnlCommissionGrid.Controls.Add(CreateCommissionCard(commission));
            }

            pnlCommissionGrid.Resize += (s, e) => ResizeCommissionCards(pnlCommissionGrid);
            pnlCommissionPipeline.Controls.Add(pnlCommissionGrid);
        }

        private Panel CreateCommissionCard(CommissionData commission)
        {
            var card = new Panel
            {
                Size = new Size(800, 100),
                Margin = new Padding(0, 0, 0, 15),
                MinimumSize = new Size(700, 100),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(20)
            };

            // Property Title
            var lblProperty = new Label
            {
                Text = commission.PropertyTitle,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                AutoSize = true
            };

            // Amount
            var lblAmount = new Label
            {
                Text = $"₹{commission.Amount:N0}",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrAccentGreen,
                Location = new Point(0, 30),
                AutoSize = true
            };

            // Date
            var lblDate = new Label
            {
                Text = commission.Date.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 60),
                AutoSize = true
            };

            // Status Badge
            var statusBadge = CreateStatusBadge(commission.Status);
            statusBadge.Location = new Point(500, 30);
            statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            roundedCard.Controls.Add(statusBadge);
            roundedCard.Controls.Add(lblDate);
            roundedCard.Controls.Add(lblAmount);
            roundedCard.Controls.Add(lblProperty);
            card.Controls.Add(roundedCard);

            return card;
        }

        private void ResizeCommissionCards(FlowLayoutPanel container)
        {
            int availableWidth = container.ClientSize.Width;
            if (availableWidth <= 0) return;

            int cardWidth = Math.Max(700, availableWidth - 40);

            foreach (Control card in container.Controls)
            {
                if (card is Panel)
                {
                    card.Width = cardWidth;
                }
            }
        }

        private Panel CreateStatusBadge(string status)
        {
            Color bg, txt;
            switch (status)
            {
                case "Paid":
                case "Scheduled":
                    bg = Color.FromArgb(220, 252, 231);
                    txt = Color.FromArgb(22, 163, 74);
                    break;
                case "Pending":
                    bg = Color.FromArgb(254, 243, 199);
                    txt = Color.FromArgb(217, 119, 6);
                    break;
                default:
                    bg = Color.FromArgb(229, 231, 235);
                    txt = Color.FromArgb(75, 85, 99);
                    break;
            }

            var p = new Panel { Size = new Size(100, 28), BackColor = Color.Transparent };
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(p.ClientRectangle, 14))
                using (var brush = new SolidBrush(bg)) e.Graphics.FillPath(brush, path);
            };
            var l = new Label { Text = status, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = txt, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            p.Controls.Add(l);
            return p;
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

        // Data Classes
        private class VisitData
        {
            public int VisitId { get; set; }
            public string PropertyTitle { get; set; }
            public string BuyerName { get; set; }
            public string BuyerPhone { get; set; }
            public DateTime ScheduledDate { get; set; }
            public string Status { get; set; }
            public string Address { get; set; }
        }

        private class CommissionData
        {
            public int CommissionId { get; set; }
            public string PropertyTitle { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
            public DateTime Date { get; set; }
        }

        private void BuildSettingsTab()
        {
            pnlSettings = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(40), AutoScroll = true };

            // Title
            var lblTitle = new Label
            {
                Text = "Settings",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent
            };
            pnlSettings.Controls.Add(lblTitle);

            // Settings Cards Container
            var pnlCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            // Profile Settings Card
            var cardProfile = new RoundedPanel
            {
                Width = 800,
                Height = 150,
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(30),
                Margin = new Padding(0, 0, 0, 20)
            };

            var lblProfileTitle = new Label
            {
                Text = "Profile Settings",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblProfileDesc = new Label
            {
                Text = "Update your personal information and contact details",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 35),
                AutoSize = true
            };

            var btnEditProfile = new BunifuButton
            {
                Text = "Edit Profile",
                Size = new Size(150, 40),
                Location = new Point(0, 70),
                BackColor1 = clrAccentBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEditProfile.Click += (s, e) => MessageBox.Show("Profile editing feature coming soon!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cardProfile.Controls.Add(btnEditProfile);
            cardProfile.Controls.Add(lblProfileDesc);
            cardProfile.Controls.Add(lblProfileTitle);

            // Notification Settings Card
            var cardNotifications = new RoundedPanel
            {
                Width = 800,
                Height = 150,
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(30),
                Margin = new Padding(0, 0, 0, 20)
            };

            var lblNotifTitle = new Label
            {
                Text = "Notification Preferences",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblNotifDesc = new Label
            {
                Text = "Manage how you receive notifications for visits and commissions",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 35),
                AutoSize = true
            };

            var btnNotifSettings = new BunifuButton
            {
                Text = "Configure",
                Size = new Size(150, 40),
                Location = new Point(0, 70),
                BackColor1 = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNotifSettings.Click += (s, e) => MessageBox.Show("Notification settings coming soon!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cardNotifications.Controls.Add(btnNotifSettings);
            cardNotifications.Controls.Add(lblNotifDesc);
            cardNotifications.Controls.Add(lblNotifTitle);

            pnlCards.Controls.Add(cardProfile);
            pnlCards.Controls.Add(cardNotifications);
            pnlSettings.Controls.Add(pnlCards);
        }

        private void BuildHelpTab()
        {
            pnlHelp = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(40), AutoScroll = true };

            // Title
            var lblTitle = new Label
            {
                Text = "Help & Support",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.Transparent
            };
            pnlHelp.Controls.Add(lblTitle);

            // Help Cards Container
            var pnlCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 0)
            };

            // FAQ Card
            var cardFAQ = new RoundedPanel
            {
                Width = 800,
                Height = 180,
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(30),
                Margin = new Padding(0, 0, 0, 20)
            };

            var iconFAQ = new IconPictureBox
            {
                IconChar = IconChar.QuestionCircle,
                IconColor = clrAccentBlue,
                IconSize = 48,
                Size = new Size(48, 48),
                Location = new Point(0, 0)
            };

            var lblFAQTitle = new Label
            {
                Text = "Frequently Asked Questions",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(70, 5),
                AutoSize = true
            };

            var lblFAQDesc = new Label
            {
                Text = "Find answers to common questions about managing visits,\nsubmitting feedback, and tracking commissions.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextSecondary,
                Location = new Point(70, 40),
                AutoSize = true
            };

            var btnFAQ = new BunifuButton
            {
                Text = "View FAQs",
                Size = new Size(150, 40),
                Location = new Point(70, 100),
                BackColor1 = clrAccentBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFAQ.Click += (s, e) => MessageBox.Show("FAQ section coming soon!", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cardFAQ.Controls.Add(btnFAQ);
            cardFAQ.Controls.Add(lblFAQDesc);
            cardFAQ.Controls.Add(lblFAQTitle);
            cardFAQ.Controls.Add(iconFAQ);

            // Contact Support Card
            var cardSupport = new RoundedPanel
            {
                Width = 800,
                Height = 180,
                BackColor = Color.White,
                CornerRadius = 15,
                Padding = new Padding(30),
                Margin = new Padding(0, 0, 0, 20)
            };

            var iconSupport = new IconPictureBox
            {
                IconChar = IconChar.Headset,
                IconColor = clrAccentGreen,
                IconSize = 48,
                Size = new Size(48, 48),
                Location = new Point(0, 0)
            };

            var lblSupportTitle = new Label
            {
                Text = "Contact Support Team",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(70, 5),
                AutoSize = true
            };

            var lblSupportDesc = new Label
            {
                Text = "Need help? Our support team is available 24/7 to assist you.\nEmail: support@estatexpert.com | Phone: +1 (800) 123-4567",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextSecondary,
                Location = new Point(70, 40),
                AutoSize = true
            };

            var btnContact = new BunifuButton
            {
                Text = "Contact Us",
                Size = new Size(150, 40),
                Location = new Point(70, 100),
                BackColor1 = clrAccentGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnContact.Click += (s, e) => MessageBox.Show("Support contact form coming soon!", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cardSupport.Controls.Add(btnContact);
            cardSupport.Controls.Add(lblSupportDesc);
            cardSupport.Controls.Add(lblSupportTitle);
            cardSupport.Controls.Add(iconSupport);

            pnlCards.Controls.Add(cardFAQ);
            pnlCards.Controls.Add(cardSupport);
            pnlHelp.Controls.Add(pnlCards);
        }

        // Helper Class: RoundedPanel
        public class RoundedPanel : Panel
        {
            public int CornerRadius { get; set; } = 15;
            public RoundedPanel() { this.DoubleBuffered = true; this.SetStyle(ControlStyles.ResizeRedraw, true); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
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

        // Expose controls for Designer
        protected Panel pnlMainContent;
        protected Panel pnlSidebar;
    }
}
