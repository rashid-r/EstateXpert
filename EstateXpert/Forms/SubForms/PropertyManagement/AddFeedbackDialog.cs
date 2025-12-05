using Bunifu.UI.WinForms;
using EstateXpert.Domain.Entities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.PropertyManagement
{
    public partial class AddFeedbackDialog : Form
    {
        private readonly Color clrPrimary = Color.FromArgb(22, 115, 217);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);

        private BunifuTextBox txtPropertyName;
        private BunifuTextBox txtFeedback;
        private NumericUpDown numRating;
        private BunifuButton btnSubmit;
        private IconPictureBox btnClose;

        public Visit? SelectedVisit { get; set; }

        public AddFeedbackDialog(Visit? visit = null)
        {
            SelectedVisit = visit;
            InitializeComponent();
            SetupForm();
        }

        public AddFeedbackDialog() : this(null) { }

        private void SetupForm()
        {
            this.Text = "Add Feedback";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.DoubleBuffered = true;

            BuildUI();
        }

        private void BuildUI()
        {
            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = clrPrimary
            };

            var lblTitle = new Label
            {
                Text = "Add Feedback",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };

            btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.White,
                IconSize = 20,
                Size = new Size(30, 30),
                Location = new Point(450, 10),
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
                Padding = new Padding(30),
                BackColor = Color.White
            };

            var lblProperty = new Label
            {
                Text = "Property:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 20),
                AutoSize = true
            };

            txtPropertyName = new BunifuTextBox
            {
                PlaceholderText = "Property Name",
                Size = new Size(420, 40),
                Location = new Point(0, 50),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Enabled = false
            };
            if (SelectedVisit != null)
            {
                txtPropertyName.Text = SelectedVisit.PropertyTitle ?? "Unknown Property";
            }

            var lblRating = new Label
            {
                Text = "Rating (1-5):",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 110),
                AutoSize = true
            };

            numRating = new NumericUpDown
            {
                Size = new Size(420, 40),
                Location = new Point(0, 140),
                Minimum = 1,
                Maximum = 5,
                Value = 5,
                Font = new Font("Segoe UI", 12F)
            };

            var lblFeedback = new Label
            {
                Text = "Feedback:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 200),
                AutoSize = true
            };

            txtFeedback = new BunifuTextBox
            {
                PlaceholderText = "Write your feedback here...",
                Size = new Size(420, 120),
                Location = new Point(0, 230),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Multiline = true
            };

            btnSubmit = new BunifuButton
            {
                Text = "Submit Feedback",
                Size = new Size(420, 45),
                Location = new Point(0, 370),
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSubmit.Click += BtnSubmit_Click;

            pnlContent.Controls.AddRange(new Control[]
            {
                lblProperty, txtPropertyName,
                lblRating, numRating,
                lblFeedback, txtFeedback,
                btnSubmit
            });

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFeedback.Text))
            {
                MessageBox.Show("Please enter your feedback.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Feedback submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

