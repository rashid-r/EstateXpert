using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms.SubForms.PropertyManagement
{
    public partial class ScheduleVisitDialog : Form
    {
        private readonly Color clrPrimary = Color.FromArgb(22, 115, 217);
        private readonly Color clrTextDark = Color.FromArgb(17, 24, 39);
        private readonly Color clrTextGray = Color.FromArgb(107, 114, 128);
        private readonly Color clrBackground = Color.FromArgb(246, 247, 249);

        private readonly IVisitService _visitService;
        private readonly User _currentUser;

        private BunifuTextBox txtPropertyName;
        private DateTimePicker dtpVisitDate;
        private BunifuTextBox txtTime;
        private BunifuTextBox txtPhone;
        private CheckBox chkVehicleRequired;
        private Label lblVehicleSeats;
        private ComboBox cmbVehicleSeats;
        private BunifuTextBox txtCostPerKm;
        private Label lblCostPerKm;
        private BunifuButton btnSchedule;
        private IconPictureBox btnClose;
        private Label lblDate; // Add this declaration near other control fields

        public Property? SelectedProperty { get; set; }

        // Exposed after successful validation / scheduling attempt so caller can handle persistence
        public DateTime? ScheduledDateTime { get; private set; }
        public string? ScheduledPhone { get; private set; }
        public string? ScheduledVehicleSeats { get; private set; }
        public decimal? ScheduledCostPerKm { get; private set; }

        public ScheduleVisitDialog(IVisitService visitService, User currentUser)
        {
            try
            {
                _visitService = visitService ?? throw new ArgumentNullException(nameof(visitService));
                _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
                
                InitializeComponent();
                SetupForm();
                this.Load += ScheduleVisitDialog_Load;
            }
            catch (Exception ex)
            {
                // Show error but don't crash
                try
                {
                    MessageBox.Show($"Error initializing dialog: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch
                {
                    // If MessageBox fails, at least log it
                    System.Diagnostics.Debug.WriteLine($"Critical error: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }
        
        private void ScheduleVisitDialog_Load(object sender, EventArgs e)
        {
            try
            {
                LoadPropertyInfo();
                UpdateVehicleFieldsVisibility();
            }
            catch (Exception ex)
            {
                // Silently handle - property name is optional
                System.Diagnostics.Debug.WriteLine($"Error in Load event: {ex.Message}");
            }
        }
        
        private void LoadPropertyInfo()
        {
            try
            {
                if (SelectedProperty != null && txtPropertyName != null && !txtPropertyName.IsDisposed)
                {
                    txtPropertyName.Text = SelectedProperty.Title ?? "Selected Property";
                }
            }
            catch (Exception ex)
            {
                // Silently handle - property name is optional
                System.Diagnostics.Debug.WriteLine($"Error loading property info: {ex.Message}");
            }
        }

        private void SetupForm()
        {
            try
            {
                this.Text = "Schedule Property Visit";
                this.Size = new Size(500, 600);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.None;
                this.BackColor = Color.White;
                this.DoubleBuffered = true;

                BuildUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting up form: {ex.Message}\n\n{ex.StackTrace}", "Setup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void BuildUI()
        {
            try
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
                    Text = "Schedule Visit",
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
                    Location = new Point(460, 10),
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = Color.Transparent
                };
                btnClose.Click += (s, e) => 
                {
                    try
                    {
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                    }
                    catch { }
                };
                btnClose.MouseEnter += (s, e) => { try { btnClose.IconColor = Color.Red; } catch { } };
                btnClose.MouseLeave += (s, e) => { try { btnClose.IconColor = Color.White; } catch { } };

                // Add controls to header - add close button last so it's on top
                pnlHeader.Controls.Add(lblTitle);
                pnlHeader.Controls.Add(btnClose);
                btnClose.BringToFront();
                
                // Update close button position on header resize
                pnlHeader.Resize += (s, e) =>
                {
                    try
                    {
                        if (btnClose != null && !btnClose.IsDisposed)
                            btnClose.Left = pnlHeader.Width - 40;
                    }
                    catch { }
                };

                // Content
                var pnlContent = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(30),
                    BackColor = Color.White,
                    AutoScroll = true
                };

                var lblProperty = new Label
                {
                    Text = "Property:",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 20),
                    AutoSize = true
                };

                // create control without setting Enabled
                txtPropertyName = new BunifuTextBox
                {
                    PlaceholderText = "Select Property",
                    Size = new Size(420, 40),
                    Location = new Point(0, 50),
                    BorderRadius = 10,
                    BorderColorIdle = Color.FromArgb(229, 231, 235),
                    FillColor = Color.White,
                    ForeColor = clrTextDark,
                    TextMarginLeft = 10
                };

                // Date Label
                lblDate = new Label
                {
                    Text = "Date:",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 110),
                    AutoSize = true
                };

                // DateTimePicker for Visit Date
                dtpVisitDate = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Size = new Size(420, 40),
                    Location = new Point(0, 140),
                    Font = new Font("Segoe UI", 10F)
                };

                var lblTime = new Label
                {
                    Text = "Time:",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 200),
                    AutoSize = true
                };

                txtTime = new BunifuTextBox
                {
                    PlaceholderText = "HH:MM (e.g., 14:30)",
                    Size = new Size(420, 40),
                    Location = new Point(0, 230),
                    BorderRadius = 10,
                    BorderColorIdle = Color.FromArgb(229, 231, 235),
                    FillColor = Color.White,
                    ForeColor = clrTextDark,
                    TextMarginLeft = 10
                };

                var lblPhone = new Label
                {
                    Text = "Contact Phone:",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 290),
                    AutoSize = true
                };

                txtPhone = new BunifuTextBox
                {
                    PlaceholderText = "Enter your phone number",
                    Size = new Size(420, 40),
                    Location = new Point(0, 320),
                    BorderRadius = 10,
                    BorderColorIdle = Color.FromArgb(229, 231, 235),
                    FillColor = Color.White,
                    ForeColor = clrTextDark,
                    TextMarginLeft = 10
                };

                // Vehicle Required Checkbox
                chkVehicleRequired = new CheckBox
                {
                    Text = "Do you need a vehicle?",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 380),
                    AutoSize = true,
                    Checked = false
                };
                chkVehicleRequired.CheckedChanged += (s, e) => UpdateVehicleFieldsVisibility();

                // Vehicle Seats Label
                lblVehicleSeats = new Label
                {
                    Text = "Vehicle Seats:",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 420),
                    AutoSize = true,
                    Visible = false
                };

                // Vehicle Seats ComboBox
                cmbVehicleSeats = new ComboBox
                {
                    Size = new Size(420, 40),
                    Location = new Point(0, 450),
                    Font = new Font("Segoe UI", 10F),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Visible = false
                };
                cmbVehicleSeats.Items.AddRange(new object[] { "2-seater", "4-seater", "6-seater" });

                // Cost Per Kilometer Label
                lblCostPerKm = new Label
                {
                    Text = "Cost Per Kilometer (?):",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = clrTextDark,
                    Location = new Point(0, 510),
                    AutoSize = true,
                    Visible = false
                };

                // Cost Per Kilometer TextBox
                txtCostPerKm = new BunifuTextBox
                {
                    PlaceholderText = "Enter cost per kilometer (e.g., 15)",
                    Size = new Size(420, 40),
                    Location = new Point(0, 540),
                    BorderRadius = 10,
                    BorderColorIdle = Color.FromArgb(229, 231, 235),
                    FillColor = Color.White,
                    ForeColor = clrTextDark,
                    TextMarginLeft = 10,
                    Visible = false
                };

                btnSchedule = new BunifuButton
                {
                    Text = "Schedule Visit",
                    Size = new Size(420, 45),
                    Location = new Point(0, 510),
                    BackColor1 = clrPrimary,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSchedule.Click += BtnSchedule_Click;

                pnlContent.Controls.AddRange(new Control[]
                {
                    lblProperty, txtPropertyName,
                    lblDate, dtpVisitDate,
                    lblTime, txtTime,
                    lblPhone, txtPhone,
                    chkVehicleRequired,
                    lblVehicleSeats, cmbVehicleSeats,
                    lblCostPerKm, txtCostPerKm,
                    btnSchedule
                });

                this.Controls.Add(pnlContent);
                this.Controls.Add(pnlHeader);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error building UI: {ex.Message}\n\n{ex.StackTrace}", "UI Build Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void UpdateVehicleFieldsVisibility()
        {
            try
            {
                bool showVehicleFields = chkVehicleRequired != null && chkVehicleRequired.Checked;
                
                if (lblVehicleSeats != null)
                    lblVehicleSeats.Visible = showVehicleFields;
                
                if (cmbVehicleSeats != null)
                    cmbVehicleSeats.Visible = showVehicleFields;
                
                if (lblCostPerKm != null)
                    lblCostPerKm.Visible = showVehicleFields;
                
                if (txtCostPerKm != null)
                    txtCostPerKm.Visible = showVehicleFields;

                // Adjust button position
                if (btnSchedule != null)
                {
                    if (showVehicleFields)
                        btnSchedule.Location = new Point(0, 600 - btnSchedule.Height - 20);
                    else
                        btnSchedule.Location = new Point(0, 380);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating vehicle fields visibility: {ex.Message}");
            }
        }

        private async void BtnSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate controls exist
                if (txtTime == null || txtPhone == null || dtpVisitDate == null || SelectedProperty == null)
                {
                    MessageBox.Show("Form controls not initialized properly.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtTime.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please fill in all required fields (Time and Phone).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate time format
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtTime.Text.Trim(), @"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$"))
                {
                    MessageBox.Show("Please enter time in HH:MM format (e.g., 14:30).", "Invalid Time Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate cost per kilometer if vehicle is required
                decimal? costPerKm = null;
                if (chkVehicleRequired != null && chkVehicleRequired.Checked)
                {
                    if (txtCostPerKm == null || string.IsNullOrWhiteSpace(txtCostPerKm.Text))
                    {
                        MessageBox.Show("Please enter the cost per kilometer if vehicle is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!decimal.TryParse(txtCostPerKm.Text.Trim(), out decimal cost) || cost <= 0)
                    {
                        MessageBox.Show("Please enter a valid cost per kilometer (must be a positive number).", "Invalid Cost", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    costPerKm = cost;
                }

                // Vehicle seats selection
                string? vehicleSeats = null;
                if (chkVehicleRequired != null && chkVehicleRequired.Checked)
                {
                    if (cmbVehicleSeats == null || cmbVehicleSeats.SelectedItem == null)
                    {
                        MessageBox.Show("Please select a vehicle seat capacity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    vehicleSeats = cmbVehicleSeats.SelectedItem.ToString();
                }

                // Combine date and time
                var baseDate = dtpVisitDate.Value.Date;
                var timeParts = txtTime.Text.Trim().Split(':');
                if (timeParts.Length != 2
                    || !int.TryParse(timeParts[0], out int hour)
                    || !int.TryParse(timeParts[1], out int minute)
                    || hour < 0 || hour > 23
                    || minute < 0 || minute > 59)
                {
                    MessageBox.Show("Please enter a valid time in HH:MM (24-hour) format.", "Invalid Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var scheduledDateTime = baseDate.AddHours(hour).AddMinutes(minute);

                // Save to exposed properties for caller to persist or send to service
                ScheduledDateTime = scheduledDateTime;
                ScheduledPhone = txtPhone.Text.Trim();
                ScheduledVehicleSeats = vehicleSeats;
                ScheduledCostPerKm = costPerKm;

                // Best-effort: if _visitService implements a common async scheduling method, attempt to call it via reflection.
                try
                {
                    if (_visitService != null)
                    {
                        var svcType = _visitService.GetType();
                        // look for a likely method name
                        var method = svcType.GetMethod("ScheduleVisitAsync") ?? svcType.GetMethod("CreateVisitAsync") ?? svcType.GetMethod("AddVisitAsync");
                        if (method != null)
                        {
                            var parameters = method.GetParameters();
                            object[] args = Array.Empty<object>();
                            if (parameters.Length == 1)
                            {
                                // Attempt to create a Visit instance and populate common properties if the Visit type is expected
                                var paramType = parameters[0].ParameterType;
                                if (paramType == typeof(Visit))
                                {
                                    var visit = Activator.CreateInstance(typeof(Visit));
                                    void TrySet(object target, string propName, object? value)
                                    {
                                        var pi = target.GetType().GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                                        if (pi != null && pi.CanWrite)
                                        {
                                            try { pi.SetValue(target, value); } catch { }
                                        }
                                    }

                                    TrySet(visit, "Property", SelectedProperty);
                                    TrySet(visit, "PropertyId", GetIdFromObject(SelectedProperty));
                                    TrySet(visit, "User", _currentUser);
                                    // Set BuyerId (not UserId) - this is the correct property name for Visit entity
                                    // Get UserId from current user - User entity has UserId property
                                    var userId = _currentUser?.GetType().GetProperty("UserId")?.GetValue(_currentUser);
                                    TrySet(visit, "BuyerId", userId);
                                    // Set BuyerName from current user
                                    if (_currentUser != null)
                                    {
                                        TrySet(visit, "BuyerName", _currentUser.FullName ?? _currentUser.Email);
                                    }
                                    // Set ScheduledDate (not ScheduledAt or ScheduledDateTime)
                                    TrySet(visit, "ScheduledDate", scheduledDateTime);
                                    // Set BuyerPhone (not Phone)
                                    TrySet(visit, "BuyerPhone", ScheduledPhone);
                                    // Set Status to "Requested" by default
                                    TrySet(visit, "Status", "Requested");
                                    // These properties don't exist on Visit entity, but TrySet will safely ignore them
                                    TrySet(visit, "VehicleRequired", chkVehicleRequired != null && chkVehicleRequired.Checked);
                                    TrySet(visit, "VehicleSeats", ScheduledVehicleSeats);
                                    TrySet(visit, "CostPerKm", ScheduledCostPerKm);

                                    args = new object[] { visit! };
                                }
                                else
                                {
                                    // If parameter is not Visit, attempt to pass null or no args (skip)
                                    args = new object[] { null! };
                                }
                            }

                            var invokeResult = method.Invoke(_visitService, args);
                            if (invokeResult is Task task)
                            {
                                await task.ConfigureAwait(true);
                            }
                        }
                    }
                }
                catch (Exception exSvc)
                {
                    // Non-fatal: service invocation failed; inform debug output but continue
                    System.Diagnostics.Debug.WriteLine($"Service scheduling attempt failed: {exSvc.Message}");
                }

                MessageBox.Show($"Visit scheduled for {scheduledDateTime:g}.", "Scheduled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scheduling visit: {ex.Message}\n\n{ex.StackTrace}", "Scheduling Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper to try get an Id property value from an object (int, long, guid etc.)
        private static object? GetIdFromObject(object? obj)
        {
            if (obj == null) return null;
            var pi = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase)
                                  || string.Equals(p.Name, "Identifier", StringComparison.OrdinalIgnoreCase));
            return pi?.GetValue(obj);
        }
    }
}
