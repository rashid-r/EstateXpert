using Bunifu.UI.WinForms.BunifuButton;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EstateXpert.Presentation.Forms.SubForms.PropertyManagement
{
    public class PropertyCard : UserControl
    {
        public Property PropertyData { get; private set; }
        
        // Events to let parent handle business logic
        public event EventHandler WishlistToggled;
        public event EventHandler ScheduleVisitClicked;
        public event EventHandler ViewDetailsClicked;

        private IconPictureBox _btnHeart;
        private bool _isWishlisted;

        public bool IsWishlisted
        {
            get => _isWishlisted;
            set
            {
                _isWishlisted = value;
                if (_btnHeart != null)
                {
                    _btnHeart.IconColor = value ? Color.Red : Color.Gray;
                }
            }
        }

        public PropertyCard(Property property)
        {
            PropertyData = property;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(300, 360);
            this.BackColor = Color.White;
            this.Margin = new Padding(10, 0, 10, 20);
            this.DoubleBuffered = true;

            // Draw border
            this.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            // Image Area
            var picImage = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.FromArgb(240, 240, 240),
                SizeMode = PictureBoxSizeMode.StretchImage,
                TabStop = false
            };
            if (!string.IsNullOrEmpty(PropertyData.ImageUrl))
            {
                try { picImage.LoadAsync(PropertyData.ImageUrl); } catch { }
            }

            // Category Badge
            var lblBadge = new Label
            {
                Text = PropertyData.Category,
                BackColor = Color.FromArgb(220, 252, 231),
                ForeColor = Color.FromArgb(22, 163, 74),
                Font = UIConstants.GetBoldFont(8F),
                AutoSize = false,
                Size = new Size(60, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 130)
            };
            picImage.Controls.Add(lblBadge);

            // Heart Icon
            _btnHeart = new IconPictureBox
            {
                IconChar = IconChar.Heart,
                IconColor = Color.Gray, // Default
                IconSize = 18,
                Size = new Size(30, 30),
                Location = new Point(260, 10),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = PropertyData.PropertyId
            };
            _btnHeart.Click += (s, e) => WishlistToggled?.Invoke(this, EventArgs.Empty);
            picImage.Controls.Add(_btnHeart);

            // Details Panel
            var pnlDetails = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                TabStop = false
            };

            // Price
            string priceText = PropertyData.Category == "Rent" ? $"₹{PropertyData.Price:N0}/mo" : $"₹{PropertyData.Price:N0}";
            var lblPrice = new Label
            {
                Text = priceText,
                Font = UIConstants.GetBoldFont(14F),
                ForeColor = UIConstants.TextDark,
                Location = new Point(8, 8),
                AutoSize = true
            };

            // Title
            var lblTitle = new Label
            {
                Text = PropertyData.Title,
                Font = UIConstants.GetBoldFont(10F),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(8, 38),
                AutoSize = true
            };

            // Icons (Bed, Bath, Area)
            var pnlIcons = new FlowLayoutPanel
            {
                Location = new Point(8, 65),
                Size = new Size(280, 30),
                FlowDirection = FlowDirection.LeftToRight,
                TabStop = false
            };
            pnlIcons.Controls.Add(CreateIconStat(IconChar.Bed, "3")); // Static for now as per original code
            pnlIcons.Controls.Add(CreateIconStat(IconChar.Bath, "2"));
            pnlIcons.Controls.Add(CreateIconStat(IconChar.RulerCombined, $"{PropertyData.Area} sqft"));

            // Buttons
            var btnSchedule = new BunifuButton
            {
                Text = "Schedule Visit",
                Size = new Size(130, 35),
                Location = new Point(10, 110),
                BackColor1 = UIConstants.BrandColor,
                ForeColor = Color.White,
                Font = UIConstants.GetBoldFont(9F),
                Cursor = Cursors.Hand
            };
            // Fix for Bunifu Button not using standard Click event sometimes or needing properties set
            // Simplified styling to match original roughly but using UIConstants
            btnSchedule.OnIdleState.FillColor = UIConstants.BrandColor;
            btnSchedule.OnIdleState.ForeColor = Color.White;
            btnSchedule.OnIdleState.BorderColor = Color.Transparent;
            btnSchedule.OnIdleState.BorderRadius = 5; 
            btnSchedule.OnPressedState.FillColor = UIConstants.BrandColor;
            btnSchedule.OnPressedState.ForeColor = Color.White;
            
            btnSchedule.Click += (s, e) => ScheduleVisitClicked?.Invoke(this, EventArgs.Empty);

            var btnView = new BunifuButton
            {
                Text = "View Details",
                Size = new Size(130, 35),
                Location = new Point(148, 110),
                BackColor1 = Color.White,
                ForeColor = UIConstants.BrandColor,
                Font = UIConstants.GetBoldFont(9F),
                Cursor = Cursors.Hand
            };
            btnView.OnIdleState.FillColor = Color.White;
            btnView.OnIdleState.ForeColor = UIConstants.BrandColor;
            btnView.OnIdleState.BorderColor = UIConstants.BrandColor;
            btnView.OnIdleState.BorderThickness = 1;
            btnView.OnIdleState.BorderRadius = 5;

            btnView.Click += (s, e) => ViewDetailsClicked?.Invoke(this, EventArgs.Empty);

            pnlDetails.Controls.AddRange(new Control[] { lblPrice, lblTitle, pnlIcons, btnSchedule, btnView });
            
            this.Controls.Add(pnlDetails);
            this.Controls.Add(picImage);
        }

        private Panel CreateIconStat(IconChar icon, string text)
        {
            var pnl = new Panel { Size = new Size(80, 25), Margin = new Padding(0, 0, 5, 0) };
            var pic = new IconPictureBox
            {
                IconChar = icon,
                IconColor = Color.Gray,
                IconSize = 14,
                Size = new Size(16, 16),
                Location = new Point(0, 4)
            };
            var lbl = new Label
            {
                Text = text,
                ForeColor = Color.Gray,
                Font = UIConstants.GetRegularFont(8F),
                AutoSize = true,
                Location = new Point(20, 4)
            };
            pnl.Controls.Add(pic);
            pnl.Controls.Add(lbl);
            return pnl;
        }
    }
}
