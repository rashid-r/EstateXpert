using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.Vendor
{
    public partial class AddPropertyWizard : Form
    {
        private readonly IPropertyService _propertyService;
        private readonly int _vendorId;

        private readonly Color clrPrimary = Color.FromArgb(59, 130, 246);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);
        private readonly Color clrBackground = Color.FromArgb(246, 247, 249);

        private int _currentStep = 1;
        private Property _newProperty = new Property();
        private string _addressData = ""; // Store address separately from description
        private string _descriptionData = ""; // Store description separately from address

        private Panel pnlSteps;
        private Panel pnlContent;
        private BunifuButton btnNext;
        private BunifuButton btnPrevious;
        private Label lblStepTitle;

        public Property CreatedProperty { get; private set; }

        public AddPropertyWizard(IPropertyService propertyService, int vendorId)
        {
            _propertyService = propertyService ?? throw new ArgumentNullException(nameof(propertyService));
            _vendorId = vendorId;
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Add Property Wizard";
            this.Size = new Size(850, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
            this.MinimumSize = new Size(850, 800);

            BuildUI();
            ShowStep(1);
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
                Text = "Add Property Wizard",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };

            var btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.White,
                IconSize = 24,
                Size = new Size(40, 40),
                Location = new Point(this.Width - 50, 10),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            btnClose.Click += (s, e) =>
            {
                var result = MessageBox.Show("Are you sure you want to close? All unsaved data will be lost.", "Close Wizard", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.White;

            // Update close button position on form resize
            this.Resize += (s, e) =>
            {
                if (btnClose != null)
                {
                    btnClose.Left = this.Width - 50;
                }
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnClose });

            // Step Indicator
            pnlSteps = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(249, 250, 251),
                Padding = new Padding(20, 15, 20, 15)
            };

            // Content Area
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20),
                BackColor = Color.White,
                AutoScroll = true,
                MinimumSize = new Size(0, 600) // Ensure enough space for all fields
            };

            // Navigation Buttons
            var pnlNav = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(30, 12, 30, 12)
            };

            btnPrevious = new BunifuButton
            {
                Text = "Previous",
                Size = new Size(150, 45),
                Location = new Point(30, 0),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor1 = Color.White,
                ForeColor = clrPrimary,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrevious.Click += BtnPrevious_Click;

            btnNext = new BunifuButton
            {
                Text = "Next",
                Size = new Size(150, 45),
                Location = new Point(this.Width - 180, 0),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNext.Click += BtnNext_Click;

            // Update Next button position on form resize
            this.Resize += (s, e) =>
            {
                if (btnNext != null)
                {
                    btnNext.Left = this.Width - 180;
                }
            };

            pnlNav.Controls.AddRange(new Control[] { btnPrevious, btnNext });

            this.Controls.Add(pnlNav);
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSteps);
            this.Controls.Add(pnlHeader);
        }

        private void ShowStep(int step)
        {
            _currentStep = step;
            pnlContent.Controls.Clear();
            UpdateStepIndicator();
            UpdateNavigationButtons();

            switch (step)
            {
                case 1: BuildStep1_Info(); break;
                case 2: BuildStep2_Map(); break;
                case 3: BuildStep3_Photos(); break;
                case 4: BuildStep4_Description(); break;
                case 5: BuildStep5_Review(); break;
            }
        }

        private void UpdateStepIndicator()
        {
            pnlSteps.Controls.Clear();
            var steps = new[] { "Info", "Map", "Photos", "Description", "Review" };
            int stepWidth = (pnlSteps.Width - 40) / 5;

            for (int i = 0; i < 5; i++)
            {
                var stepPanel = new Panel
                {
                    Size = new Size(stepWidth - 10, 50),
                    Location = new Point(i * stepWidth + 20, 15),
                    BackColor = i < _currentStep ? clrPrimary : (i == _currentStep ? Color.FromArgb(200, 200, 255) : Color.FromArgb(229, 231, 235))
                };

                var lblStep = new Label
                {
                    Text = $"{i + 1}. {steps[i]}",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = i <= _currentStep ? Color.White : clrTextGray,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                stepPanel.Controls.Add(lblStep);
                pnlSteps.Controls.Add(stepPanel);
            }
        }

        private void UpdateNavigationButtons()
        {
            btnPrevious.Enabled = _currentStep > 1;
            btnNext.Text = _currentStep == 5 ? "Submit" : "Next";
        }

        private void BuildStep1_Info()
        {
            lblStepTitle = new Label
            {
                Text = "Step 1: Basic Information",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblTitle = new Label { Text = "Property Title:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 50), AutoSize = true };
            var txtTitle = new BunifuTextBox
            {
                PlaceholderText = "Enter property title",
                Size = new Size(600, 40),
                Location = new Point(0, 80),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Text = _newProperty.Title ?? "", // Restore previous value
                Tag = "Title" // Tag for identification
            };
            txtTitle.TextChanged += (s, e) => _newProperty.Title = txtTitle.Text;

            var lblType = new Label { Text = "Property Type:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 140), AutoSize = true };
            var cmbType = new ComboBox
            {
                Size = new Size(600, 40),
                Location = new Point(0, 170),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Tag = "PropertyType" // Tag for identification
            };
            cmbType.Items.AddRange(new[] { "Villa", "Apartment", "House", "Flat", "Cottage", "Penthouse", "Studio", "Loft", "Townhouse", "Condo", "Duplex", "Mansion", "Estate" });
            // Restore previous selection
            if (!string.IsNullOrWhiteSpace(_newProperty.PropertyType))
            {
                var index = cmbType.Items.IndexOf(_newProperty.PropertyType);
                if (index >= 0) cmbType.SelectedIndex = index;
            }
            cmbType.SelectedIndexChanged += (s, e) => _newProperty.PropertyType = cmbType.SelectedItem?.ToString() ?? "";

            var lblCategory = new Label { Text = "Category:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 230), AutoSize = true };
            var cmbCategory = new ComboBox
            {
                Size = new Size(600, 40),
                Location = new Point(0, 260),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Tag = "Category" // Tag for identification
            };
            // Database requires 'Sale' or 'Rent', but display user-friendly text
            cmbCategory.Items.AddRange(new[] { "Sale", "Rent" });
            // Restore previous selection
            if (!string.IsNullOrWhiteSpace(_newProperty.Category))
            {
                var index = cmbCategory.Items.IndexOf(_newProperty.Category);
                if (index >= 0) cmbCategory.SelectedIndex = index;
            }
            cmbCategory.SelectedIndexChanged += (s, e) => _newProperty.Category = cmbCategory.SelectedItem?.ToString() ?? "";

            var lblPrice = new Label { Text = "Price:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 320), AutoSize = true };
            var txtPrice = new BunifuTextBox
            {
                PlaceholderText = "Enter price",
                Size = new Size(600, 40),
                Location = new Point(0, 350),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Text = _newProperty.Price > 0 ? _newProperty.Price.ToString() : "", // Restore previous value
                Tag = "Price" // Tag for identification
            };
            txtPrice.TextChanged += (s, e) => { if (decimal.TryParse(txtPrice.Text, out var price)) _newProperty.Price = price; };

            var lblCity = new Label { Text = "City:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 410), AutoSize = true };
            var txtCity = new BunifuTextBox
            {
                PlaceholderText = "Enter city",
                Size = new Size(600, 40),
                Location = new Point(0, 440),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Text = _newProperty.City ?? "", // Restore previous value
                Tag = "City" // Tag for identification
            };
            txtCity.TextChanged += (s, e) => _newProperty.City = txtCity.Text;

            var lblArea = new Label { Text = "Area (sqft):", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 490), AutoSize = true };
            var txtArea = new BunifuTextBox
            {
                PlaceholderText = "Enter area in square feet (e.g., 1200)",
                Size = new Size(600, 40),
                Location = new Point(0, 520),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Text = _newProperty.Area > 0 ? _newProperty.Area.ToString() : "", // Restore previous value
                Tag = "Area" // Tag for identification
            };
            txtArea.TextChanged += (s, e) => { if (decimal.TryParse(txtArea.Text, out var area)) _newProperty.Area = area; };

            pnlContent.Controls.AddRange(new Control[]
            {
                lblStepTitle, lblTitle, txtTitle, lblType, cmbType,
                lblCategory, cmbCategory, lblPrice, txtPrice,
                lblCity, txtCity, lblArea, txtArea
            });
        }

        private void BuildStep2_Map()
        {
            lblStepTitle = new Label
            {
                Text = "Step 2: Location & Map",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblAddress = new Label { Text = "Full Address:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 50), AutoSize = true };
            var txtAddress = new BunifuTextBox
            {
                PlaceholderText = "Enter full address (e.g., 123 Main St, City, State)",
                Size = new Size(600, 40),
                Location = new Point(0, 80),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark
            };
            // Store address separately
            txtAddress.TextChanged += (s, e) =>
            {
                _addressData = txtAddress.Text;
            };

            var lblMap = new Label
            {
                Text = "Map Preview (Click to set location)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 140),
                AutoSize = true
            };

            var pnlMap = new Panel
            {
                Size = new Size(600, 300),
                Location = new Point(0, 170),
                BackColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlMap.Paint += (s, e) =>
            {
                e.Graphics.DrawString("Map will be displayed here", new Font("Segoe UI", 12F), Brushes.Gray, new PointF(200, 140));
            };

            pnlContent.Controls.AddRange(new Control[] { lblStepTitle, lblAddress, txtAddress, lblMap, pnlMap });
        }

        private void BuildStep3_Photos()
        {
            lblStepTitle = new Label
            {
                Text = "Step 3: Property Photos",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblPhotos = new Label { Text = "Upload Property Images:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 50), AutoSize = true };

            var btnUpload = new BunifuButton
            {
                Text = "Upload Images",
                Size = new Size(200, 40),
                Location = new Point(0, 80),
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            // Image preview panel
            var pnlPreview = new Panel
            {
                Size = new Size(300, 200),
                Location = new Point(0, 230),
                BackColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.FixedSingle
            };

            var picPreview = new PictureBox
            {
                Size = new Size(296, 196),
                Location = new Point(2, 2),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            pnlPreview.Controls.Add(picPreview);

            // Implement file upload
            btnUpload.Click += (s, e) =>
            {
                using (var openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.RestoreDirectory = true;
                    openFileDialog.Multiselect = false;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Load and display image
                            var image = Image.FromFile(openFileDialog.FileName);
                            picPreview.Image = image;

                            // Store file path (in production, you'd upload to server/storage)
                            // For now, we'll use the file path or convert to base64
                            _newProperty.ImageUrl = openFileDialog.FileName;

                            // Also update the URL textbox if it exists
                            foreach (Control ctrl in pnlContent.Controls)
                            {
                                if (ctrl is BunifuTextBox txt && txt.PlaceholderText.Contains("image"))
                                {
                                    txt.Text = openFileDialog.FileName;
                                    break;
                                }
                            }

                            MessageBox.Show("Image loaded successfully!", "Upload", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

            var lblImageUrl = new Label { Text = "Or enter image URL:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 140), AutoSize = true };
            var txtImageUrl = new BunifuTextBox
            {
                PlaceholderText = "https://example.com/image.jpg or file path",
                Size = new Size(600, 40),
                Location = new Point(0, 170),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Text = _newProperty.ImageUrl ?? "" // Restore previous value
            };
            txtImageUrl.TextChanged += (s, e) =>
            {
                _newProperty.ImageUrl = txtImageUrl.Text;
                // Try to load image if it's a valid file path
                if (!string.IsNullOrWhiteSpace(txtImageUrl.Text) && File.Exists(txtImageUrl.Text))
                {
                    try
                    {
                        var image = Image.FromFile(txtImageUrl.Text);
                        picPreview.Image = image;
                    }
                    catch { /* Ignore errors */ }
                }
            };

            pnlContent.Controls.AddRange(new Control[] { lblStepTitle, lblPhotos, btnUpload, lblImageUrl, txtImageUrl, pnlPreview });
        }

        private void BuildStep4_Description()
        {
            lblStepTitle = new Label
            {
                Text = "Step 4: Description",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var lblDesc = new Label { Text = "Property Description:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 50), AutoSize = true };
            var txtDesc = new BunifuTextBox
            {
                PlaceholderText = "Enter detailed description of the property...",
                Size = new Size(600, 200),
                Location = new Point(0, 80),
                BorderRadius = 10,
                BorderColorIdle = Color.FromArgb(229, 231, 235),
                FillColor = Color.White,
                ForeColor = clrTextDark,
                Multiline = true
            };
            // Store description separately (will be combined with address on save)
            txtDesc.TextChanged += (s, e) =>
            {
                _descriptionData = txtDesc.Text;
            };

            pnlContent.Controls.AddRange(new Control[] { lblStepTitle, lblDesc, txtDesc });
        }

        private void BuildStep5_Review()
        {
            lblStepTitle = new Label
            {
                Text = "Step 5: Review & Submit",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var pnlReview = new Panel
            {
                Size = new Size(600, 400),
                Location = new Point(0, 50),
                BackColor = Color.FromArgb(249, 250, 251),
                Padding = new Padding(20)
            };

            var lblReviewTitle = new Label
            {
                Text = "Review Your Property Details:",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 0),
                AutoSize = true
            };

            var reviewText = new System.Text.StringBuilder();
            reviewText.AppendLine($"Title: {_newProperty.Title}");
            reviewText.AppendLine($"Type: {_newProperty.PropertyType}");
            reviewText.AppendLine($"Category: {_newProperty.Category}");
            reviewText.AppendLine($"Price: ?{_newProperty.Price:N0}");
            reviewText.AppendLine($"City: {_newProperty.City}");
            reviewText.AppendLine($"Area: {_newProperty.Area} sqft");
            if (!string.IsNullOrWhiteSpace(_addressData))
            {
                reviewText.AppendLine($"Address: {_addressData}");
            }
            if (!string.IsNullOrWhiteSpace(_descriptionData))
            {
                reviewText.AppendLine($"Description: {_descriptionData}");
            }
            if (string.IsNullOrWhiteSpace(_addressData) && string.IsNullOrWhiteSpace(_descriptionData))
            {
                reviewText.AppendLine("Description: No description provided");
            }
            if (!string.IsNullOrWhiteSpace(_newProperty.ImageUrl))
            {
                reviewText.AppendLine($"Image URL: {_newProperty.ImageUrl}");
            }

            var lblInfo = new Label
            {
                Text = reviewText.ToString(),
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextDark,
                Location = new Point(0, 40),
                Size = new Size(560, 300),
                AutoSize = false
            };

            pnlReview.Controls.AddRange(new Control[] { lblReviewTitle, lblInfo });
            pnlContent.Controls.AddRange(new Control[] { lblStepTitle, pnlReview });
        }

        private bool ValidateCurrentStep()
        {
            switch (_currentStep)
            {
                case 1:
                    // Read values directly from controls using Tag property
                    string title = "";
                    string propertyType = "";
                    string category = "";
                    decimal price = 0;
                    string city = "";
                    decimal area = 0;

                    // Find controls in pnlContent by Tag
                    foreach (Control control in pnlContent.Controls)
                    {
                        if (control is BunifuTextBox txtBox && txtBox.Tag != null)
                        {
                            string tag = txtBox.Tag.ToString();
                            switch (tag)
                            {
                                case "Title":
                                    title = txtBox.Text?.Trim() ?? "";
                                    _newProperty.Title = title;
                                    break;
                                case "Price":
                                    if (decimal.TryParse(txtBox.Text, out var parsedPrice))
                                    {
                                        price = parsedPrice;
                                        _newProperty.Price = price;
                                    }
                                    break;
                                case "City":
                                    city = txtBox.Text?.Trim() ?? "";
                                    _newProperty.City = city;
                                    break;
                                case "Area":
                                    if (decimal.TryParse(txtBox.Text, out var parsedArea))
                                    {
                                        area = parsedArea;
                                        _newProperty.Area = area;
                                    }
                                    break;
                            }
                        }
                        else if (control is ComboBox cmb && cmb.Tag != null)
                        {
                            string tag = cmb.Tag.ToString();
                            switch (tag)
                            {
                                case "PropertyType":
                                    propertyType = cmb.SelectedItem?.ToString() ?? "";
                                    _newProperty.PropertyType = propertyType;
                                    break;
                                case "Category":
                                    category = cmb.SelectedItem?.ToString() ?? "";
                                    _newProperty.Category = category;
                                    break;
                            }
                        }
                    }

                    // Validate the values
                    var missingFields = new System.Collections.Generic.List<string>();
                    if (string.IsNullOrWhiteSpace(title))
                        missingFields.Add("Property Title");
                    if (string.IsNullOrWhiteSpace(propertyType))
                        missingFields.Add("Property Type");
                    if (string.IsNullOrWhiteSpace(category))
                        missingFields.Add("Category");
                    if (price <= 0)
                        missingFields.Add("Price (must be greater than 0)");
                    if (string.IsNullOrWhiteSpace(city))
                        missingFields.Add("City");
                    if (area <= 0)
                        missingFields.Add("Area (must be greater than 0)");

                    if (missingFields.Count > 0)
                    {
                        MessageBox.Show($"Please fill in the following required fields:\n\n• {string.Join("\n• ", missingFields)}",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    break;
                case 2:
                    // Map step - optional, no validation needed
                    break;
                case 3:
                    // Photos step - optional, no validation needed
                    break;
                case 4:
                    // Description step - optional, no validation needed
                    break;
            }
            return true;
        }

        private async void BtnNext_Click(object sender, EventArgs e)
        {
            if (_currentStep < 5)
            {
                // Only validate Step 1 (required fields)
                // Steps 2-4 are optional, so allow navigation without validation
                if (_currentStep == 1 && !ValidateCurrentStep())
                {
                    return; // Don't proceed if Step 1 validation fails
                }
                // Steps 2-4 are optional, proceed to next step
                ShowStep(_currentStep + 1);
            }
            else
            {
                // Finish - Validate and save property
                try
                {
                    // Validate required fields
                    if (string.IsNullOrWhiteSpace(_newProperty.Title))
                    {
                        MessageBox.Show("Please enter a property title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ShowStep(1); // Go back to first step
                        return;
                    }

                    if (_newProperty.Price <= 0)
                    {
                        MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ShowStep(1);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(_newProperty.City))
                    {
                        MessageBox.Show("Please enter a city.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ShowStep(1);
                        return;
                    }

                    // Combine address and description
                    var descriptionParts = new System.Collections.Generic.List<string>();
                    if (!string.IsNullOrWhiteSpace(_addressData))
                    {
                        descriptionParts.Add($"Address: {_addressData}");
                    }
                    if (!string.IsNullOrWhiteSpace(_descriptionData))
                    {
                        descriptionParts.Add(_descriptionData);
                    }
                    if (descriptionParts.Count > 0)
                    {
                        _newProperty.Description = string.Join("\n\n", descriptionParts);
                    }

                    // Set required properties
                    _newProperty.VendorId = _vendorId;
                    _newProperty.Status = "Pending"; // Set to Pending as per stored procedure
                    _newProperty.CreatedAt = DateTime.Now;
                    _newProperty.CreatedBy = _vendorId;
                    _newProperty.IsFeatured = false;

                    // Save property to database
                    btnNext.Enabled = false;
                    btnNext.Text = "Saving...";

                    int propertyId = await _propertyService.CreatePropertyAsync(_newProperty);

                    if (propertyId > 0)
                    {
                        _newProperty.PropertyId = propertyId;
                        CreatedProperty = _newProperty;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to save property. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnNext.Enabled = true;
                        btnNext.Text = "Submit";
                    }
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnNext.Enabled = true;
                    btnNext.Text = "Submit";
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "Save Property", isCritical: false);
                    btnNext.Enabled = true;
                    btnNext.Text = "Submit";
                }
            }
        }

        private void BtnPrevious_Click(object sender, EventArgs e)
        {
            if (_currentStep > 1)
            {
                ShowStep(_currentStep - 1);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

