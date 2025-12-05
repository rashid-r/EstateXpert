using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Admin
{
    public partial class CommissionManagementForm : Form
    {
        private Color clrBackground = Color.FromArgb(241, 245, 249);
        private Color clrCardBg = Color.White;
        private Color clrTextPrimary = Color.FromArgb(15, 23, 42);
        private Color clrTextSecondary = Color.FromArgb(100, 116, 139);
        private Color clrPrimary = Color.FromArgb(59, 130, 246);

        private ComboBox cmbStatusFilter;
        private FlowLayoutPanel pnlCommissionGrid;
        private List<CommissionData> _commissions = new List<CommissionData>();

        public CommissionManagementForm()
        {
            InitializeComponent();
            LoadMockData();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }

        private void BuildUI()
        {
            this.BackColor = clrBackground;
            this.Padding = new Padding(20);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "Commission Management", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = clrTextPrimary, Location = new Point(0, 10), AutoSize = true };

            // Filter
            var lblFilter = new Label { Text = "Filter by Status:", Font = new Font("Segoe UI", 10F), ForeColor = clrTextPrimary, Location = new Point(0, 45), AutoSize = true };
            cmbStatusFilter = new ComboBox
            {
                Size = new Size(200, 30),
                Location = new Point(120, 42),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cmbStatusFilter.Items.AddRange(new[] { "All", "Pending", "Paid", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;

            pnlHeader.Controls.Add(cmbStatusFilter);
            pnlHeader.Controls.Add(lblFilter);
            pnlHeader.Controls.Add(lblTitle);

            // Commission Grid
            pnlCommissionGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Responsive resize
            pnlCommissionGrid.Resize += (s, e) => ResizeCommissionCards();

            this.Controls.Add(pnlCommissionGrid);
            this.Controls.Add(pnlHeader);

            LoadCommissionCards();
        }

        private void LoadMockData()
        {
            _commissions = new List<CommissionData>
            {
                new CommissionData { Id = 1, AgentName = "John Doe", PropertyTitle = "Luxury Villa", Amount = 50000, Status = "Pending", Date = DateTime.Now.AddDays(-5) },
                new CommissionData { Id = 2, AgentName = "Jane Smith", PropertyTitle = "Modern Apartment", Amount = 35000, Status = "Paid", Date = DateTime.Now.AddDays(-10) },
                new CommissionData { Id = 3, AgentName = "Sarah Connor", PropertyTitle = "Seaside Bungalow", Amount = 75000, Status = "Pending", Date = DateTime.Now.AddDays(-2) },
                new CommissionData { Id = 4, AgentName = "Mike Johnson", PropertyTitle = "City Center Flat", Amount = 25000, Status = "Paid", Date = DateTime.Now.AddDays(-15) },
                new CommissionData { Id = 5, AgentName = "Bob Wilson", PropertyTitle = "Cozy Cottage", Amount = 40000, Status = "Cancelled", Date = DateTime.Now.AddDays(-20) }
            };
        }

        private void LoadCommissionCards()
        {
            pnlCommissionGrid.Controls.Clear();
            pnlCommissionGrid.SuspendLayout();

            string filter = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            var filtered = filter == "All"
                ? _commissions
                : _commissions.Where(c => c.Status == filter).ToList();

            foreach (var commission in filtered)
            {
                pnlCommissionGrid.Controls.Add(CreateCommissionCard(commission));
            }

            pnlCommissionGrid.ResumeLayout();
            ResizeCommissionCards();
        }

        private Panel CreateCommissionCard(CommissionData commission)
        {
            var card = new Panel
            {
                Size = new Size(400, 150),
                Margin = new Padding(0, 0, 20, 20),
                MinimumSize = new Size(350, 150),
                MaximumSize = new Size(450, 150),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(15)
            };

            // Agent Info
            var lblAgent = new Label
            {
                Text = commission.AgentName,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(0, 5),
                AutoSize = true
            };

            var lblProperty = new Label
            {
                Text = commission.PropertyTitle,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 30),
                AutoSize = true
            };

            // Amount
            var lblAmount = new Label
            {
                Text = $"₹{commission.Amount:N0}",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrPrimary,
                Location = new Point(0, 60),
                AutoSize = true
            };

            // Date
            var lblDate = new Label
            {
                Text = commission.Date.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(0, 90),
                AutoSize = true
            };

            // Status Badge
            var statusBadge = CreateStatusBadge(commission.Status);
            statusBadge.Location = new Point(card.Width - 100, 10);
            statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // View Details Button
            var btnDetails = new BunifuButton
            {
                Text = "View Details",
                Size = new Size(120, 35),
                Location = new Point(card.Width - 130, 100),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDetails.Click += (s, e) =>
            {
                var details = new CommissionDetailsDialog(commission);
                details.ShowDialog(this);
            };

            roundedCard.Controls.Add(btnDetails);
            roundedCard.Controls.Add(statusBadge);
            roundedCard.Controls.Add(lblDate);
            roundedCard.Controls.Add(lblAmount);
            roundedCard.Controls.Add(lblProperty);
            roundedCard.Controls.Add(lblAgent);
            card.Controls.Add(roundedCard);

            return card;
        }

        private Panel CreateStatusBadge(string status)
        {
            Color bg, txt;
            switch (status)
            {
                case "Paid":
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

            var p = new Panel { Size = new Size(80, 28), BackColor = Color.Transparent };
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

        private void ResizeCommissionCards()
        {
            if (pnlCommissionGrid == null) return;
            int availableWidth = pnlCommissionGrid.ClientSize.Width;
            if (availableWidth <= 0) return;

            int cardCount = pnlCommissionGrid.Controls.Count;
            if (cardCount == 0) return;

            int minCardWidth = 350;
            int maxCardWidth = 450;
            int margin = 20;

            int cardsPerRow = Math.Max(1, Math.Min(3, (availableWidth + margin) / (minCardWidth + margin)));
            int totalMargin = (cardsPerRow - 1) * margin;
            int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

            foreach (Control card in pnlCommissionGrid.Controls)
            {
                if (card is Panel)
                {
                    card.Width = cardWidth;
                }
            }
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCommissionCards();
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

        private class CommissionData
        {
            public int Id { get; set; }
            public string AgentName { get; set; }
            public string PropertyTitle { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
            public DateTime Date { get; set; }
        }

        private class RoundedPanel : Panel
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
    }
}

