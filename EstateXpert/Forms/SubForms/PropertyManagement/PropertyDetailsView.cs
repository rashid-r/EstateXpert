using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.PropertyManagement
{
    public partial class PropertyDetailsView : Form
    {
        private readonly Color clrPrimary = Color.FromArgb(22, 115, 217);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);
        private readonly Color clrBackground = Color.FromArgb(246, 247, 249);

        private Property? _property;
        private readonly IVisitService? _visitService;
        private readonly User? _currentUser;

        public PropertyDetailsView(Property? property = null, IVisitService? visitService = null, User? currentUser = null)
        {
            _property = property;
            _visitService = visitService;
            _currentUser = currentUser;
            InitializeComponent();
            SetupForm();
        }

        public PropertyDetailsView() : this(null, null, null) { }

        private void SetupForm()
        {
            this.Text = "Property Details";
            this.Size = new Size(800, 600);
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
                Text = "Property Details",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };

            var btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.White,
                IconSize = 20,
                Size = new Size(30, 30),
                Location = new Point(760, 10),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            btnClose.Click += (s, e) => this.Close();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.White;

            // Add controls to header - add close button last so it's on top
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            
            // Ensure close button is visible and on top
            btnClose.BringToFront();
            
            // Update close button position on header resize
            pnlHeader.Resize += (s, e) =>
            {
                btnClose.Left = pnlHeader.Width - 40;
            };

            // Content
            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                BackColor = Color.White,
                AutoScroll = true
            };

            if (_property != null)
            {
                // Property Image
                var picImage = new PictureBox
                {
                    Size = new Size(740, 300),
                    Location = new Point(0, 0),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.FromArgb(240, 240, 240)
                };
                if (!string.IsNullOrEmpty(_property.ImageUrl))
                {
                    try { picImage.LoadAsync(_property.ImageUrl); }
                    catch { }
                }

                // Property Info
                var lblPropertyTitle = new Label
                {
                    Text = _property.Title ?? "Untitled Property",
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 320),
                    AutoSize = true,
                    MaximumSize = new Size(740, 0)
                };

                var lblPrice = new Label
                {
                    Text = _property.Category == "For Rent" ? $"₹{_property.Price:N0}/month" : $"₹{_property.Price:N0}",
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = clrPrimary,
                    Location = new Point(0, 360),
                    AutoSize = true
                };

                var lblLocation = new Label
                {
                    Text = $"📍 {_property.City ?? "Location not specified"}",
                    Font = new Font("Segoe UI", 12F),
                    ForeColor = clrTextGray,
                    Location = new Point(0, 400),
                    AutoSize = true
                };

                var lblType = new Label
                {
                    Text = $"Type: {_property.PropertyType ?? "N/A"} | Category: {_property.Category ?? "N/A"}",
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = clrTextGray,
                    Location = new Point(0, 430),
                    AutoSize = true,
                    MaximumSize = new Size(740, 0)
                };

                var lblArea = new Label
                {
                    Text = $"Area: {_property.Area} sqft",
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = clrTextGray,
                    Location = new Point(0, 460),
                    AutoSize = true
                };

                var lblDescription = new Label
                {
                    Text = _property.Description ?? "No description available.",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 500),
                    Size = new Size(740, 100),
                    AutoSize = false
                };

                var btnSchedule = new BunifuButton
                {
                    Text = "Schedule Visit",
                    Size = new Size(200, 45),
                    Location = new Point(0, 620),
                    BackColor1 = clrPrimary,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSchedule.Click += (s, e) =>
                {
                    try
                    {
                        if (_property == null)
                        {
                            MessageBox.Show("Property information is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Check if services are available
                        if (_visitService == null || _currentUser == null)
                        {
                            MessageBox.Show("Visit scheduling is not available. Please ensure you are logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        using (var dialog = new ScheduleVisitDialog(_visitService, _currentUser))
                        {
                            dialog.SelectedProperty = _property;
                            if (dialog.ShowDialog(this) == DialogResult.OK)
                            {
                                // Visit scheduled successfully
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error opening schedule dialog: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                pnlContent.Controls.AddRange(new Control[]
                {
                    picImage, lblPropertyTitle, lblPrice, lblLocation,
                    lblType, lblArea, lblDescription, btnSchedule
                });
            }
            else
            {
                var lblNoData = new Label
                {
                    Text = "No property details available.",
                    Font = new Font("Segoe UI", 12F),
                    ForeColor = clrTextGray,
                    Location = new Point(300, 250),
                    AutoSize = true
                };
                pnlContent.Controls.Add(lblNoData);
            }

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

