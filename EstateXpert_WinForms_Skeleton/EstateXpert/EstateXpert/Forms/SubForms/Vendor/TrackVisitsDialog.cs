using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Vendor
{
    public partial class TrackVisitsDialog : Form
    {
        private readonly IVisitService _visitService;
        private readonly Color clrPrimary = Color.FromArgb(59, 130, 246);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);
        private readonly Color clrBackground = Color.FromArgb(246, 247, 249);

        private Property _property;
        private List<Visit> _visits;

        public TrackVisitsDialog(Property property, IVisitService visitService)
        {
            _property = property ?? throw new ArgumentNullException(nameof(property));
            _visitService = visitService ?? throw new ArgumentNullException(nameof(visitService));
            _visits = new List<Visit>();
            InitializeComponent();
            SetupForm();
        }

        private async void SetupForm()
        {
            this.Text = "Track Visits";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrBackground;
            this.DoubleBuffered = true;

            await LoadVisits();
            BuildUI();
        }

        private async Task LoadVisits()
        {
            try
            {
                var allVisits = await _visitService.GetAllVisitsAsync();
                _visits = allVisits.Where(v => v.PropertyId == _property.PropertyId).ToList();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Load Visits", isCritical: false);
                _visits = new List<Visit>(); // Fallback to empty list
            }
        }

        private void BuildUI()
        {
            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = clrPrimary
            };

            var lblTitle = new Label
            {
                Text = $"Track Visits - {_property.Title}",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };

            var btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.White,
                IconSize = 20,
                Size = new Size(30, 30),
                Location = new Point(750, 15),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.Click += (s, e) => this.Close();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.White;

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnClose });

            // Content
            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = clrBackground,
                AutoScroll = true
            };

            // Grid Header
            var pnlGridHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            var lblBuyer = new Label { Text = "Buyer Name", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(15, 10), AutoSize = true };
            var lblPhone = new Label { Text = "Phone", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(200, 10), AutoSize = true };
            var lblDate = new Label { Text = "Scheduled Date", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(350, 10), AutoSize = true };
            var lblStatus = new Label { Text = "Status", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(550, 10), AutoSize = true };

            pnlGridHeader.Controls.AddRange(new Control[] { lblBuyer, lblPhone, lblDate, lblStatus });

            // Visits List
            var pnlVisits = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 10, 0, 0)
            };

            foreach (var visit in _visits)
            {
                pnlVisits.Controls.Add(CreateVisitRow(visit));
            }

            pnlContent.Controls.Add(pnlVisits);
            pnlContent.Controls.Add(pnlGridHeader);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateVisitRow(Visit visit)
        {
            var row = new Panel
            {
                Size = new Size(740, 60),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10)
            };

            row.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, row.Width - 1, row.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var lblBuyer = new Label
            {
                Text = visit.BuyerName ?? "N/A",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(15, 20),
                AutoSize = true
            };

            var lblPhone = new Label
            {
                Text = visit.BuyerPhone ?? "N/A",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextGray,
                Location = new Point(200, 20),
                AutoSize = true
            };

            var lblDate = new Label
            {
                Text = visit.ScheduledDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "Not scheduled",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextGray,
                Location = new Point(350, 20),
                AutoSize = true
            };

            var badge = CreateStatusBadge(visit.Status);
            badge.Location = new Point(550, 16);

            row.Controls.AddRange(new Control[] { lblBuyer, lblPhone, lblDate, badge });
            return row;
        }

        private Panel CreateStatusBadge(string status)
        {
            Color bg, txt;
            switch (status)
            {
                case "Confirmed":
                    bg = Color.FromArgb(220, 252, 231);
                    txt = Color.FromArgb(22, 163, 74);
                    break;
                case "Pending":
                    bg = Color.FromArgb(254, 243, 199);
                    txt = Color.FromArgb(217, 119, 6);
                    break;
                case "Completed":
                    bg = Color.FromArgb(219, 234, 254);
                    txt = Color.FromArgb(37, 99, 235);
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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

