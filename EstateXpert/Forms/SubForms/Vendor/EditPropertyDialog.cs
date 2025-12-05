using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Vendor
{
    public partial class EditPropertyDialog : Form
    {
        private readonly IPropertyService _propertyService;
        private readonly Color clrPrimary = Color.FromArgb(59, 130, 246);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);

        private Property _property;
        private BunifuTextBox txtTitle;
        private BunifuTextBox txtPrice;
        private BunifuTextBox txtCity;
        private BunifuButton btnSave;

        public Property UpdatedProperty { get; private set; }

        public EditPropertyDialog(Property property, IPropertyService propertyService)
        {
            _property = property ?? throw new ArgumentNullException(nameof(property));
            _propertyService = propertyService ?? throw new ArgumentNullException(nameof(propertyService));
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Edit Property";
            this.Size = new Size(500, 400);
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
                Text = "Edit Property",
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

            var lblPropertyTitle = new Label
            {
                Text = "Property Title:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 20),
                AutoSize = true
            };

            txtTitle = new BunifuTextBox
            {
                Text = _property.Title,
                Size = new Size(420, 40),
                Location = new Point(0, 50),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark
            };

            var lblPrice = new Label
            {
                Text = "Price:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 110),
                AutoSize = true
            };

            txtPrice = new BunifuTextBox
            {
                Text = _property.Price.ToString(),
                Size = new Size(420, 40),
                Location = new Point(0, 140),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark
            };

            var lblCity = new Label
            {
                Text = "City:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 200),
                AutoSize = true
            };

            txtCity = new BunifuTextBox
            {
                Text = _property.City,
                Size = new Size(420, 40),
                Location = new Point(0, 230),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark
            };

            btnSave = new BunifuButton
            {
                Text = "Save Changes",
                Size = new Size(420, 45),
                Location = new Point(0, 290),
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.Click += BtnSave_Click;

            pnlContent.Controls.AddRange(new Control[]
            {
                lblPropertyTitle, txtTitle,
                lblPrice, txtPrice,
                lblCity, txtCity,
                btnSave
            });

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtCity.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out var price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update property
                _property.Title = txtTitle.Text;
                _property.Price = price;
                _property.City = txtCity.Text;
                _property.UpdatedAt = DateTime.Now;
                _property.UpdatedBy = _property.VendorId; // Set updated by to vendor

                // Save to database
                btnSave.Enabled = false;
                btnSave.Text = "Saving...";

                await _propertyService.UpdatePropertyAsync(_property);

                UpdatedProperty = _property;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Property", isCritical: false);
                btnSave.Enabled = true;
                btnSave.Text = "Save Changes";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

