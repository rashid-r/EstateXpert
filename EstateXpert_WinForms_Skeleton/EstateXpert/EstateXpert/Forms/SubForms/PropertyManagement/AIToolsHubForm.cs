using Bunifu.UI.WinForms;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.PropertyManagement
{
    public partial class AIToolsHubForm : Form
    {
        private readonly Color clrPrimary = Color.FromArgb(22, 115, 217);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);
        private readonly Color clrBackground = Color.FromArgb(246, 247, 249);

        public AIToolsHubForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "AI Tools Hub";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = clrBackground;
            this.DoubleBuffered = true;

            BuildUI();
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
                Text = "AI Tools Hub",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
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
                Location = new Point(850, 15),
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
                BackColor = clrBackground,
                AutoScroll = true
            };

            // AI Tools Grid
            var pnlTools = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(10)
            };

            // Tool 1: Price Suggester
            pnlTools.Controls.Add(CreateAIToolCard(
                "AI Price Suggester",
                "Get AI-powered price suggestions for properties",
                IconChar.DollarSign,
                () => MessageBox.Show("AI Price Suggester feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 2: Property Analysis
            pnlTools.Controls.Add(CreateAIToolCard(
                "Property Analysis",
                "Analyze property trends and market insights",
                IconChar.ChartLine,
                () => MessageBox.Show("Property Analysis feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 3: Recommendations
            pnlTools.Controls.Add(CreateAIToolCard(
                "Smart Recommendations",
                "Get personalized property recommendations",
                IconChar.Lightbulb,
                () => MessageBox.Show("Smart Recommendations feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 4: Market Trends
            pnlTools.Controls.Add(CreateAIToolCard(
                "Market Trends",
                "View real estate market trends and forecasts",
                IconChar.ChartBar,
                () => MessageBox.Show("Market Trends feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            pnlContent.Controls.Add(pnlTools);
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private Panel CreateAIToolCard(string title, string description, IconChar icon, Action onClick)
        {
            var card = new Panel
            {
                Size = new Size(380, 200),
                BackColor = Color.White,
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var iconBox = new IconPictureBox
            {
                IconChar = icon,
                IconColor = clrPrimary,
                IconSize = 40,
                Size = new Size(60, 60),
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(20, 90),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextGray,
                Location = new Point(20, 120),
                Size = new Size(340, 50),
                AutoSize = false
            };

            card.Controls.AddRange(new Control[] { iconBox, lblTitle, lblDesc });

            card.Click += (s, e) => onClick();
            iconBox.Click += (s, e) => onClick();
            lblTitle.Click += (s, e) => onClick();
            lblDesc.Click += (s, e) => onClick();

            // Hover effect
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(249, 250, 251);
            };
            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            return card;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

