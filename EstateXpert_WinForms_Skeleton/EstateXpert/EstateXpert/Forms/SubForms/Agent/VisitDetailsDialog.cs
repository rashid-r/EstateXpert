using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Agent
{
    public partial class VisitDetailsDialog : Form
    {
        private EstateXpert.Domain.Entities.Visit _visit;

        public VisitDetailsDialog(EstateXpert.Domain.Entities.Visit visit)
        {
            _visit = visit ?? throw new ArgumentNullException(nameof(visit));
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(700, 600);
            this.Text = "Visit Details";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(30);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
            var lblTitle = new Label 
            { 
                Text = "Visit Details", 
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(15, 23, 42), 
                Location = new Point(0, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Details Panel
            var pnlDetails = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0, 10, 0, 10) };
            pnlDetails.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(pnlDetails.ClientRectangle, 15))
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);
            };

            int yPos = 20;

            // Property Section
            var lblPropTitle = new Label { Text = "Property Information", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 30;
            var lblProperty = new Label { Text = $"Property: {_visit.PropertyTitle ?? "N/A"}", Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };
            yPos += 25;
            // Visit entity doesn't have Address currently, so we use a placeholder or remove it. Keeping placeholder as "N/A" for safety.
            var lblAddress = new Label { Text = "Address: See Property Details", Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };
            yPos += 40;

            // Buyer Section
            var lblBuyerTitle = new Label { Text = "Buyer Information", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 30;
            var lblBuyerName = new Label { Text = $"Name: {_visit.BuyerFullName ?? _visit.BuyerName ?? "N/A"}", Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };
            yPos += 25;
            var lblBuyerPhone = new Label { Text = $"Phone: {_visit.BuyerPhone ?? "N/A"}", Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };
            yPos += 40;

            // Visit Section
            var lblVisitTitle = new Label { Text = "Visit Information", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 30;
            var lblScheduledDate = new Label { Text = "Scheduled Date: " + (_visit.ScheduledDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "N/A"), Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };
            yPos += 25;
            var lblStatus = new Label { Text = $"Status: {_visit.Status}", Font = new Font("Segoe UI", 10F), Location = new Point(0, yPos), AutoSize = true };

            pnlDetails.Controls.Add(lblStatus);
            pnlDetails.Controls.Add(lblScheduledDate);
            pnlDetails.Controls.Add(lblVisitTitle);
            pnlDetails.Controls.Add(lblBuyerPhone);
            pnlDetails.Controls.Add(lblBuyerName);
            pnlDetails.Controls.Add(lblBuyerTitle);
            pnlDetails.Controls.Add(lblAddress);
            pnlDetails.Controls.Add(lblProperty);
            pnlDetails.Controls.Add(lblPropTitle);

            // Close Button
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.Transparent };
            var btnClose = new BunifuButton
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(600, 5),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            pnlFooter.Controls.Add(btnClose);

            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlDetails);
            this.Controls.Add(pnlHeader);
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

