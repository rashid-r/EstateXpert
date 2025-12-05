using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Admin
{
    public partial class CommissionDetailsDialog : Form
    {
        public CommissionDetailsDialog()
        {
            InitializeComponent();
            BuildUI(null);
        }

        public CommissionDetailsDialog(object commissionData)
        {
            InitializeComponent();
            BuildUI(commissionData);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(600, 500);
            this.Text = "Commission Details";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private void BuildUI(object commissionData)
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(30);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
            var lblTitle = new Label 
            { 
                Text = "Commission Transaction Details", 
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
            var lblAgent = new Label { Text = "Agent Name:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblAgentValue = new Label { Text = commissionData != null ? "John Doe" : "N/A", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblProperty = new Label { Text = "Property:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblPropertyValue = new Label { Text = commissionData != null ? "Luxury Villa" : "N/A", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblAmount = new Label { Text = "Commission Amount:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblAmountValue = new Label { Text = commissionData != null ? "₹50,000" : "₹0", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(59, 130, 246), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblStatus = new Label { Text = "Status:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblStatusValue = new Label { Text = commissionData != null ? "Pending" : "N/A", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblDate = new Label { Text = "Transaction Date:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblDateValue = new Label { Text = commissionData != null ? DateTime.Now.ToString("MMM dd, yyyy") : "N/A", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblAgentPct = new Label { Text = "Agent Split (%):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblAgentPctValue = new Label { Text = "3%", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };
            yPos += 40;

            var lblCompanyPct = new Label { Text = "Company Split (%):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            var lblCompanyPctValue = new Label { Text = "2%", Font = new Font("Segoe UI", 10F), Location = new Point(150, yPos), AutoSize = true };

            pnlDetails.Controls.Add(lblCompanyPctValue);
            pnlDetails.Controls.Add(lblCompanyPct);
            pnlDetails.Controls.Add(lblAgentPctValue);
            pnlDetails.Controls.Add(lblAgentPct);
            pnlDetails.Controls.Add(lblDateValue);
            pnlDetails.Controls.Add(lblDate);
            pnlDetails.Controls.Add(lblStatusValue);
            pnlDetails.Controls.Add(lblStatus);
            pnlDetails.Controls.Add(lblAmountValue);
            pnlDetails.Controls.Add(lblAmount);
            pnlDetails.Controls.Add(lblPropertyValue);
            pnlDetails.Controls.Add(lblProperty);
            pnlDetails.Controls.Add(lblAgentValue);
            pnlDetails.Controls.Add(lblAgent);

            // Close Button
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.Transparent };
            var btnClose = new BunifuButton
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(500, 5),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = Color.FromArgb(59, 130, 246),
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

