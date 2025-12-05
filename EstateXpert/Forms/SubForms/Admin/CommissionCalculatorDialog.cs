using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Admin
{
    public partial class CommissionCalculatorDialog : Form
    {
        private BunifuTextBox txtSalePrice;
        private BunifuTextBox txtAgentPercentage;
        private BunifuTextBox txtCompanyPercentage;
        private Label lblAgentAmount;
        private Label lblCompanyAmount;
        private Label lblTotalAmount;

        public CommissionCalculatorDialog()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(500, 450);
            this.Text = "Commission Calculator";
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
                Text = "Commission Split Calculator", 
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(15, 23, 42), 
                Location = new Point(0, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Input Section
            var pnlInputs = new Panel { Dock = DockStyle.Top, Height = 200, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0, 10, 0, 10) };
            pnlInputs.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(pnlInputs.ClientRectangle, 15))
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);
            };

            var lblSalePrice = new Label { Text = "Sale Price (₹):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, 20), AutoSize = true };
            txtSalePrice = new BunifuTextBox
            {
                PlaceholderText = "Enter sale price",
                Size = new Size(400, 40),
                Location = new Point(0, 45),
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F)
            };
            txtSalePrice.TextChanged += CalculateCommission;

            var lblAgentPct = new Label { Text = "Agent Percentage (%):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, 100), AutoSize = true };
            txtAgentPercentage = new BunifuTextBox
            {
                PlaceholderText = "e.g., 3",
                Size = new Size(400, 40),
                Location = new Point(0, 125),
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F)
            };
            txtAgentPercentage.TextChanged += CalculateCommission;

            var lblCompanyPct = new Label { Text = "Company Percentage (%):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, 170), AutoSize = true };
            txtCompanyPercentage = new BunifuTextBox
            {
                PlaceholderText = "e.g., 2",
                Size = new Size(400, 40),
                Location = new Point(0, 195),
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F)
            };
            txtCompanyPercentage.TextChanged += CalculateCommission;

            pnlInputs.Controls.Add(txtCompanyPercentage);
            pnlInputs.Controls.Add(lblCompanyPct);
            pnlInputs.Controls.Add(txtAgentPercentage);
            pnlInputs.Controls.Add(lblAgentPct);
            pnlInputs.Controls.Add(txtSalePrice);
            pnlInputs.Controls.Add(lblSalePrice);

            // Results Section
            var pnlResults = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Color.FromArgb(59, 130, 246), Padding = new Padding(20), Margin = new Padding(0, 10, 0, 10) };
            pnlResults.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(pnlResults.ClientRectangle, 15))
                using (var brush = new SolidBrush(Color.FromArgb(59, 130, 246)))
                    e.Graphics.FillPath(brush, path);
            };

            lblAgentAmount = new Label { Text = "Agent Commission: ₹0", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 20), AutoSize = true };
            lblCompanyAmount = new Label { Text = "Company Commission: ₹0", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 60), AutoSize = true };
            lblTotalAmount = new Label { Text = "Total Commission: ₹0", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(0, 100), AutoSize = true };

            pnlResults.Controls.Add(lblTotalAmount);
            pnlResults.Controls.Add(lblCompanyAmount);
            pnlResults.Controls.Add(lblAgentAmount);

            // Close Button
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.Transparent };
            var btnClose = new BunifuButton
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(400, 5),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            pnlFooter.Controls.Add(btnClose);

            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlResults);
            this.Controls.Add(pnlInputs);
            this.Controls.Add(pnlHeader);
        }

        private void CalculateCommission(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtSalePrice.Text, out decimal salePrice) &&
                decimal.TryParse(txtAgentPercentage.Text, out decimal agentPct) &&
                decimal.TryParse(txtCompanyPercentage.Text, out decimal companyPct))
            {
                decimal agentAmount = salePrice * (agentPct / 100);
                decimal companyAmount = salePrice * (companyPct / 100);
                decimal totalAmount = agentAmount + companyAmount;

                lblAgentAmount.Text = $"Agent Commission: ₹{agentAmount:N2}";
                lblCompanyAmount.Text = $"Company Commission: ₹{companyAmount:N2}";
                lblTotalAmount.Text = $"Total Commission: ₹{totalAmount:N2}";
            }
            else
            {
                lblAgentAmount.Text = "Agent Commission: ₹0";
                lblCompanyAmount.Text = "Company Commission: ₹0";
                lblTotalAmount.Text = "Total Commission: ₹0";
            }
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

