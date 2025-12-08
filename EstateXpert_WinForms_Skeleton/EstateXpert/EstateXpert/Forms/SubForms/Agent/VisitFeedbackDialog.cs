using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Bunifu.UI.WinForms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Agent
{
    public partial class VisitFeedbackDialog : Form
    {
        private EstateXpert.Domain.Entities.Visit _visit;
        private BunifuTextBox txtFeedback;
        private ComboBox cmbOutcome;

        public VisitFeedbackDialog(EstateXpert.Domain.Entities.Visit visit)
        {
            _visit = visit ?? throw new ArgumentNullException(nameof(visit));
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(600, 500);
            this.Text = "Visit Feedback";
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
                Text = "Visit Feedback", 
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(15, 23, 42), 
                Location = new Point(0, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Form Panel
            var pnlForm = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0, 10, 0, 10) };
            pnlForm.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(pnlForm.ClientRectangle, 15))
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);
            };

            int yPos = 20;

            // Property Info
            var lblProperty = new Label { Text = $"Property: {_visit.PropertyTitle ?? "N/A"}", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 35;

            // Outcome Selection
            var lblOutcome = new Label { Text = "Visit Outcome:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 25;
            cmbOutcome = new ComboBox
            {
                Size = new Size(500, 35),
                Location = new Point(0, yPos),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cmbOutcome.Items.AddRange(new[] { "Completed - Interested", "Completed - Not Interested", "Rescheduled", "Cancelled", "No Show" });
            cmbOutcome.SelectedIndex = 0;
            yPos += 50;

            // Feedback Text
            var lblFeedback = new Label { Text = "Feedback Notes:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(0, yPos), AutoSize = true };
            yPos += 25;
            txtFeedback = new BunifuTextBox
            {
                PlaceholderText = "Enter your feedback about the visit...",
                Size = new Size(500, 150),
                Location = new Point(0, yPos),
                BorderRadius = 10,
                Font = new Font("Segoe UI", 10F),
                Multiline = true
            };
            yPos += 160;

            pnlForm.Controls.Add(txtFeedback);
            pnlForm.Controls.Add(lblFeedback);
            pnlForm.Controls.Add(cmbOutcome);
            pnlForm.Controls.Add(lblOutcome);
            pnlForm.Controls.Add(lblProperty);

            // Buttons
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.Transparent };
            var btnCancel = new BunifuButton
            {
                Text = "Cancel",
                Size = new Size(100, 35),
                Location = new Point(400, 10),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = Color.FromArgb(229, 231, 235),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            var btnSubmit = new BunifuButton
            {
                Text = "Submit Feedback",
                Size = new Size(150, 35),
                Location = new Point(510, 10),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSubmit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFeedback.Text))
                {
                    MessageBox.Show("Please enter feedback notes.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            pnlFooter.Controls.Add(btnSubmit);
            pnlFooter.Controls.Add(btnCancel);

            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlForm);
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

