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
    public partial class UserManagementForm : Form
    {
        private Color clrBackground = Color.FromArgb(241, 245, 249);
        private Color clrCardBg = Color.White;
        private Color clrTextPrimary = Color.FromArgb(15, 23, 42);
        private Color clrTextSecondary = Color.FromArgb(100, 116, 139);
        private Color clrPrimary = Color.FromArgb(59, 130, 246);

        private BunifuTextBox txtSearch;
        private FlowLayoutPanel pnlUserGrid;
        private List<UserData> _users = new List<UserData>();

        public UserManagementForm()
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
            var lblTitle = new Label { Text = "User Management", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = clrTextPrimary, Location = new Point(0, 10), AutoSize = true };

            // Search Bar
            txtSearch = new BunifuTextBox
            {
                PlaceholderText = "Search users by name, email, or role...",
                Size = new Size(400, 40),
                Location = new Point(0, 40),
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblTitle);

            // User Grid
            pnlUserGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Responsive resize
            pnlUserGrid.Resize += (s, e) => ResizeUserCards();

            this.Controls.Add(pnlUserGrid);
            this.Controls.Add(pnlHeader);

            LoadUserCards();
        }

        private void LoadMockData()
        {
            _users = new List<UserData>
            {
                new UserData { Id = 1, Name = "John Doe", Email = "john@example.com", Role = "Agent", Status = "Active" },
                new UserData { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Role = "Vendor", Status = "Active" },
                new UserData { Id = 3, Name = "Admin User", Email = "admin@example.com", Role = "Admin", Status = "Active" },
                new UserData { Id = 4, Name = "Mike Johnson", Email = "mike@example.com", Role = "Vendor", Status = "Inactive" },
                new UserData { Id = 5, Name = "Sarah Connor", Email = "sarah@example.com", Role = "Agent", Status = "Active" },
                new UserData { Id = 6, Name = "Bob Wilson", Email = "bob@example.com", Role = "User", Status = "Active" }
            };
        }

        private void LoadUserCards()
        {
            pnlUserGrid.Controls.Clear();
            pnlUserGrid.SuspendLayout();

            foreach (var user in _users)
            {
                pnlUserGrid.Controls.Add(CreateUserCard(user));
            }

            pnlUserGrid.ResumeLayout();
            ResizeUserCards();
        }

        private Panel CreateUserCard(UserData user)
        {
            var card = new Panel
            {
                Size = new Size(350, 120),
                Margin = new Padding(0, 0, 20, 20),
                MinimumSize = new Size(300, 120),
                MaximumSize = new Size(400, 120),
                BackColor = Color.Transparent
            };

            var roundedCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = clrCardBg,
                CornerRadius = 15,
                Padding = new Padding(15)
            };

            // Avatar
            var avatar = new IconPictureBox
            {
                IconChar = IconChar.UserCircle,
                IconColor = clrPrimary,
                IconSize = 40,
                Size = new Size(50, 50),
                Location = new Point(0, 0),
                BackColor = Color.Transparent
            };

            // User Info
            var lblName = new Label
            {
                Text = user.Name,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextPrimary,
                Location = new Point(60, 5),
                AutoSize = true
            };

            var lblEmail = new Label
            {
                Text = user.Email,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextSecondary,
                Location = new Point(60, 30),
                AutoSize = true
            };

            var lblRole = new Label
            {
                Text = user.Role,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = clrPrimary,
                Location = new Point(60, 55),
                AutoSize = true
            };

            // Status Badge
            var statusBadge = CreateStatusBadge(user.Status);
            statusBadge.Location = new Point(card.Width - 100, 10);
            statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            roundedCard.Controls.Add(statusBadge);
            roundedCard.Controls.Add(lblRole);
            roundedCard.Controls.Add(lblEmail);
            roundedCard.Controls.Add(lblName);
            roundedCard.Controls.Add(avatar);
            card.Controls.Add(roundedCard);

            return card;
        }

        private Panel CreateStatusBadge(string status)
        {
            bool isActive = status == "Active";
            Color bg = isActive ? Color.FromArgb(220, 252, 231) : Color.FromArgb(229, 231, 235);
            Color txt = isActive ? Color.FromArgb(22, 163, 74) : Color.FromArgb(75, 85, 99);

            var p = new Panel { Size = new Size(70, 28), BackColor = Color.Transparent };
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

        private void ResizeUserCards()
        {
            if (pnlUserGrid == null) return;
            int availableWidth = pnlUserGrid.ClientSize.Width;
            if (availableWidth <= 0) return;

            int cardCount = pnlUserGrid.Controls.Count;
            if (cardCount == 0) return;

            int minCardWidth = 300;
            int maxCardWidth = 400;
            int margin = 20;

            int cardsPerRow = Math.Max(1, Math.Min(4, (availableWidth + margin) / (minCardWidth + margin)));
            int totalMargin = (cardsPerRow - 1) * margin;
            int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

            foreach (Control card in pnlUserGrid.Controls)
            {
                if (card is Panel)
                {
                    card.Width = cardWidth;
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            var filtered = string.IsNullOrEmpty(searchText)
                ? _users
                : _users.Where(u => u.Name.ToLower().Contains(searchText) ||
                                   u.Email.ToLower().Contains(searchText) ||
                                   u.Role.ToLower().Contains(searchText)).ToList();

            pnlUserGrid.Controls.Clear();
            pnlUserGrid.SuspendLayout();

            foreach (var user in filtered)
            {
                pnlUserGrid.Controls.Add(CreateUserCard(user));
            }

            pnlUserGrid.ResumeLayout();
            ResizeUserCards();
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

        private class UserData
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }
            public string Status { get; set; }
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

