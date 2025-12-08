using Bunifu.UI.WinForms;
using Bunifu.UI.WinForms.BunifuButton;
using EstateXpert.Application.DTOs;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EstateXpert.Presentation.Forms
{
    public partial class RegistrationForm : Form
    {
        // Services
        private readonly IServiceProvider _serviceProvider;
        private readonly IUserService _userService;

        // Controls
        private BunifuLabel lblCreateAccount = null!;
        private BunifuTextBox txtName = null!;
        private BunifuTextBox txtEmail = null!;
        private BunifuTextBox txtPhone = null!;
        private BunifuDropdown ddRole = null!;
        private BunifuTextBox txtPassword = null!;
        private BunifuTextBox txtConfirmPassword = null!;
        private IconPictureBox btnPasswordToggle = null!;
        private IconPictureBox btnConfirmPasswordToggle = null!;
        private BunifuButton btnSignUp = null!;

        // Window controls
        private IconPictureBox btnMinimize = null!;
        private IconPictureBox btnClose = null!;

        // Social Icons
        private Panel pnlSocial = null!;
        private Label lblOrText = null!;

        // Right Side Controls
        private BunifuLabel lblWelcomeBack = null!;
        private Label lblWelcomeSub = null!;
        private BunifuButton btnGoToSignIn = null!;

        // Colors
        // Colors now used from UIConstants


        public RegistrationForm(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _userService = serviceProvider.GetRequiredService<IUserService>();
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Load += (s, e) => FadeIn();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "EstateXpert - Register";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            // === WINDOW CONTROLS ===
            btnMinimize = new IconPictureBox
            {
                IconChar = IconChar.WindowMinimize,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(40, 40),
                Location = new Point(this.Width - 80, 10),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMinimize.MouseEnter += (s, e) => btnMinimize.IconColor = UIConstants.BrandColor;
            btnMinimize.MouseLeave += (s, e) => btnMinimize.IconColor = Color.Gray;

            btnClose = new IconPictureBox
            {
                IconChar = IconChar.Xmark,
                IconColor = Color.Gray,
                IconSize = 20,
                Size = new Size(40, 40),
                Location = new Point(this.Width - 40, 10),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnClose.Click += (s, e) => this.Close();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.Gray;

            // === LEFT SIDE (WHITE) - REGISTRATION FORM ===

            lblCreateAccount = new BunifuLabel
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = UIConstants.BrandColor,
                AutoSize = true
            };

            pnlSocial = new Panel { Size = new Size(150, 40) };
            CreateSocialIcon(IconChar.Google, 0);
            CreateSocialIcon(IconChar.Facebook, 50);
            CreateSocialIcon(IconChar.Twitter, 100);

            lblOrText = new Label
            {
                Text = "or use your email for registration",
                ForeColor = Color.Gray,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtName = CreateModernTextBox("Full Name", false);
            txtEmail = CreateModernTextBox("Email", false);
            txtPhone = CreateModernTextBox("Phone Number", false);

            ddRole = new BunifuDropdown
            {
                Size = new Size(350, 40),
                BorderRadius = 10,
                ForeColor = UIConstants.TextDark,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White
            };
            ddRole.Items.AddRange(new[] { "User", "Agent", "Vendor", "Admin" });
            ddRole.SelectedIndex = 0;

            txtPassword = CreateModernTextBox("Password", true);
            txtConfirmPassword = CreateModernTextBox("Confirm Password", true);

            // Password Toggles
            btnPasswordToggle = new IconPictureBox
            {
                IconChar = IconChar.Eye,
                IconColor = Color.Gray,
                IconSize = 18,
                Size = new Size(30, 30),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            bool isPasswordVisible = false;
            btnPasswordToggle.Click += (s, e) =>
            {
                isPasswordVisible = !isPasswordVisible;
                txtPassword.PasswordChar = isPasswordVisible ? '\0' : '\u25CF';
                btnPasswordToggle.IconChar = isPasswordVisible ? IconChar.EyeSlash : IconChar.Eye;
                txtPassword.Focus();
            };

            btnConfirmPasswordToggle = new IconPictureBox
            {
                IconChar = IconChar.Eye,
                IconColor = Color.Gray,
                IconSize = 18,
                Size = new Size(30, 30),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            bool isConfirmPasswordVisible = false;
            btnConfirmPasswordToggle.Click += (s, e) =>
            {
                isConfirmPasswordVisible = !isConfirmPasswordVisible;
                txtConfirmPassword.PasswordChar = isConfirmPasswordVisible ? '\0' : '\u25CF';
                btnConfirmPasswordToggle.IconChar = isConfirmPasswordVisible ? IconChar.EyeSlash : IconChar.Eye;
                txtConfirmPassword.Focus();
            };

            // === PRIMARY BUTTON: SIGN UP (Blue Background, White Text) ===
            btnSignUp = new BunifuButton();
            btnSignUp.Text = "SIGN UP";
            btnSignUp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSignUp.Size = new Size(140, 40);
            btnSignUp.Cursor = Cursors.Hand;
            btnSignUp.TextAlign = ContentAlignment.MiddleCenter;

            // Clean Style - No default borders, use Radius
            btnSignUp.FocusState = BunifuButton.ButtonStates.Pressed;

            // Idle State (Blue Bg, White Text)
            btnSignUp.OnIdleState.BorderColor = Color.Transparent;
            btnSignUp.OnIdleState.BorderRadius = 35;
            btnSignUp.OnIdleState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignUp.OnIdleState.BorderThickness = 1;
            btnSignUp.OnIdleState.FillColor = UIConstants.BrandColor;
            btnSignUp.OnIdleState.ForeColor = Color.White;
            btnSignUp.OnIdleState.IconLeftImage = null;
            btnSignUp.OnIdleState.IconRightImage = null;

            // Hover State
            btnSignUp.onHoverState.BorderColor = Color.Transparent;
            btnSignUp.onHoverState.BorderRadius = 35;
            btnSignUp.onHoverState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignUp.onHoverState.BorderThickness = 1;
            btnSignUp.onHoverState.FillColor = UIConstants.ButtonHoverColor; // Darker blue
            btnSignUp.onHoverState.ForeColor = Color.White;
            btnSignUp.onHoverState.IconLeftImage = null;
            btnSignUp.onHoverState.IconRightImage = null;

            // Pressed State
            btnSignUp.OnPressedState.BorderColor = Color.Transparent;
            btnSignUp.OnPressedState.BorderRadius = 35;
            btnSignUp.OnPressedState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignUp.OnPressedState.BorderThickness = 1;
            btnSignUp.OnPressedState.FillColor = UIConstants.BrandColor;
            btnSignUp.OnPressedState.ForeColor = Color.White;
            btnSignUp.OnPressedState.IconLeftImage = null;
            btnSignUp.OnPressedState.IconRightImage = null;

            btnSignUp.Click += BtnSignUp_Click;

            // Add User Icon manually to ensure visibility (Optional, Bunifu supports icons but manual placement is safe)
            var signUpIcon = new IconPictureBox
            {
                IconChar = IconChar.UserPlus,
                IconColor = Color.White,
                IconSize = 16,
                Size = new Size(20, 20),
                Location = new Point(15, 10),
                BackColor = Color.Transparent,
                Enabled = false // Disabled so it doesn't block button clicks
            };
            signUpIcon.MouseClick += (s, e) => btnSignUp.PerformClick(); // Forward clicks to button
            btnSignUp.Controls.Add(signUpIcon);

            // === RIGHT SIDE (BLUE) - HELLO FRIEND ===

            lblWelcomeBack = new BunifuLabel
            {
                Text = "Hello, Friend!",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblWelcomeSub = new Label
            {
                Text = "Enter your personal details and start\njourney with us",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(220, 220, 255),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // === NAVIGATION BUTTON: SIGN IN (White Background, Blue Text) ===
            btnGoToSignIn = new BunifuButton();
            btnGoToSignIn.Text = "SIGN IN";
            btnGoToSignIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGoToSignIn.Size = new Size(140, 40);
            btnGoToSignIn.Cursor = Cursors.Hand;
            btnGoToSignIn.TextAlign = ContentAlignment.MiddleCenter;

            // Idle State (White Bg, Blue Text) - FIX FOR "INVISIBLE TEXT"
            btnGoToSignIn.OnIdleState.BorderColor = Color.Transparent;
            btnGoToSignIn.OnIdleState.BorderRadius = 35;
            btnGoToSignIn.OnIdleState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignIn.OnIdleState.BorderThickness = 1;
            btnGoToSignIn.OnIdleState.FillColor = Color.White;
            btnGoToSignIn.OnIdleState.ForeColor = UIConstants.BrandColor; // Text Blue
            btnGoToSignIn.OnIdleState.IconLeftImage = null;
            btnGoToSignIn.OnIdleState.IconRightImage = null;

            // Hover State
            btnGoToSignIn.onHoverState.BorderColor = Color.Transparent;
            btnGoToSignIn.onHoverState.BorderRadius = 35;
            btnGoToSignIn.onHoverState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignIn.onHoverState.BorderThickness = 1;
            btnGoToSignIn.onHoverState.FillColor = Color.FromArgb(240, 240, 240);
            btnGoToSignIn.onHoverState.ForeColor = UIConstants.BrandColor;
            btnGoToSignIn.onHoverState.IconLeftImage = null;
            btnGoToSignIn.onHoverState.IconRightImage = null;

            // Pressed State
            btnGoToSignIn.OnPressedState.BorderColor = Color.Transparent;
            btnGoToSignIn.OnPressedState.BorderRadius = 35;
            btnGoToSignIn.OnPressedState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignIn.OnPressedState.BorderThickness = 1;
            btnGoToSignIn.OnPressedState.FillColor = Color.White;
            btnGoToSignIn.OnPressedState.ForeColor = UIConstants.BrandColor;
            btnGoToSignIn.OnPressedState.IconLeftImage = null;
            btnGoToSignIn.OnPressedState.IconRightImage = null;

            btnGoToSignIn.Click += (s, e) =>
            {
                this.Hide();
                var loginForm = _serviceProvider.GetRequiredService<LoginForm>();
                loginForm.Show();
            };

            // Icon for Sign In button (Blue)
            var signInIcon = new IconPictureBox
            {
                IconChar = IconChar.SignInAlt,
                IconColor = UIConstants.BrandColor,
                IconSize = 16,
                Size = new Size(20, 20),
                Location = new Point(15, 10),
                BackColor = Color.Transparent,
                Enabled = false
            };
            btnGoToSignIn.Controls.Add(signInIcon);

            this.Controls.AddRange(new Control[] {
                btnMinimize, btnClose,
                lblCreateAccount, pnlSocial, lblOrText,
                txtName, txtEmail, txtPhone, ddRole, txtPassword, txtConfirmPassword,
                btnPasswordToggle, btnConfirmPasswordToggle,
                btnSignUp,
                lblWelcomeBack, lblWelcomeSub, btnGoToSignIn
            });

            // RESPONSIVE LAYOUT
            this.Resize += (s, e) => {
                btnMinimize.Location = new Point(this.Width - 80, 10);
                btnClose.Location = new Point(this.Width - 40, 10);

                int midX = (int)(this.Width * 0.4);
                int rightCenter = midX + (this.Width - midX) / 2;
                int leftCenter = midX / 2;

                int formStartY = Math.Max(100, this.Height / 2 - 200);
                lblCreateAccount.Location = new Point(rightCenter - 175, formStartY);
                pnlSocial.Location = new Point(rightCenter - pnlSocial.Width / 2, lblCreateAccount.Bottom + 20);
                lblOrText.Location = new Point(rightCenter - lblOrText.Width / 2, pnlSocial.Bottom + 15);

                txtName.Size = new Size(350, 40);
                txtName.Location = new Point(rightCenter - 175, lblOrText.Bottom + 20);

                txtEmail.Size = new Size(350, 40);
                txtEmail.Location = new Point(rightCenter - 175, txtName.Bottom + 15);

                txtPhone.Size = new Size(350, 40);
                txtPhone.Location = new Point(rightCenter - 175, txtEmail.Bottom + 15);

                ddRole.Size = new Size(350, 40);
                ddRole.Location = new Point(rightCenter - 175, txtPhone.Bottom + 15);

                txtPassword.Size = new Size(350, 40);
                txtPassword.Location = new Point(rightCenter - 175, ddRole.Bottom + 15);
                btnPasswordToggle.Location = new Point(txtPassword.Right - 35, txtPassword.Top + 10);

                txtConfirmPassword.Size = new Size(350, 40);
                txtConfirmPassword.Location = new Point(rightCenter - 175, txtPassword.Bottom + 15);
                btnConfirmPasswordToggle.Location = new Point(txtConfirmPassword.Right - 35, txtConfirmPassword.Top + 10);

                btnSignUp.Location = new Point(rightCenter - 175, txtConfirmPassword.Bottom + 40);

                // Right Side
                int leftStartY = Math.Max(150, this.Height / 2 - 80);
                int bluePanelWidth = (int)(this.Width * 0.4);
                int centerX = bluePanelWidth / 2;

                lblWelcomeBack.Location = new Point(centerX - lblWelcomeBack.Width / 2, leftStartY);
                lblWelcomeSub.Location = new Point(centerX - lblWelcomeSub.Width / 2, lblWelcomeBack.Bottom + 20);
                btnGoToSignIn.Location = new Point(centerX - btnGoToSignIn.Width / 2, lblWelcomeSub.Bottom + 40);
            };

            this.ResumeLayout(false);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float topSplit = this.Width * 0.45f;
            float botSplit = this.Width * 0.35f;

            PointF[] bluePanelPoints = {
                new PointF(0, 0),
                new PointF(topSplit, 0),
                new PointF(botSplit, this.Height),
                new PointF(0, this.Height)
            };

            using (SolidBrush brush = new SolidBrush(UIConstants.BrandColor))
            {
                g.FillPolygon(brush, bluePanelPoints);
            }
        }

        private void CreateSocialIcon(IconChar icon, int x)
        {
            IconPictureBox pb = new IconPictureBox
            {
                IconChar = icon,
                IconColor = UIConstants.TextDark,
                IconSize = 24,
                Size = new Size(40, 40),
                Location = new Point(x + 20, 0),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            pnlSocial.Controls.Add(pb);
        }

        private BunifuTextBox CreateModernTextBox(string placeholder, bool isPassword)
        {
            var textBox = new BunifuTextBox
            {
                PlaceholderText = placeholder,
                BorderRadius = 10,
                ForeColor = UIConstants.TextDark,
                Font = new Font("Segoe UI", 10F),
                PasswordChar = isPassword ? '\u25CF' : '\0'
            };

            // For password fields, manually handle placeholder since PasswordChar might hide it
            if (isPassword)
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
                textBox.PasswordChar = '\0'; // Show placeholder text initially

                textBox.Enter += (s, e) =>
                {
                    if (textBox.Text == placeholder)
                    {
                        textBox.Text = "";
                        textBox.ForeColor = UIConstants.TextDark;
                        textBox.PasswordChar = '\u25CF';
                    }
                };

                textBox.Leave += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        textBox.Text = placeholder;
                        textBox.ForeColor = Color.Gray;
                        textBox.PasswordChar = '\0';
                    }
                };
            }

            return textBox;
        }

        private void FadeIn()
        {
            this.Opacity = 0;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 10 };
            t.Tick += (s, e) => { if (this.Opacity < 1) this.Opacity += 0.05; else t.Stop(); };
            t.Start();
        }

        private async void BtnSignUp_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validate button and services are available
                if (btnSignUp == null)
                {
                    MessageBox.Show("Sign up button is not initialized. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_userService == null)
                {
                    MessageBox.Show("User service is not available. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate text boxes are initialized
                if (txtName == null || txtEmail == null || txtPhone == null ||
                    txtPassword == null || txtConfirmPassword == null || ddRole == null)
                {
                    MessageBox.Show("Form controls are not properly initialized. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Disable button during registration
                btnSignUp.Text = "Signing up...";
                btnSignUp.Enabled = false;

                // Get input values
                string fullName = txtName.Text?.Trim() ?? string.Empty;
                string email = txtEmail.Text?.Trim().ToLower() ?? string.Empty;
                string phoneText = txtPhone.Text?.Trim() ?? string.Empty;
                
                // Check if passwords are placeholders and treat as empty
                string password = txtPassword.Text ?? string.Empty;
                if (password == "Password")
                {
                    password = string.Empty;
                }
                
                string confirmPassword = txtConfirmPassword.Text ?? string.Empty;
                if (confirmPassword == "Confirm Password" || confirmPassword == "Password")
                {
                    confirmPassword = string.Empty;
                }
                
                string role = ddRole.SelectedItem?.ToString() ?? "User";

                // Validate required fields
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Please enter your full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Please enter your email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtEmail.Focus();
                    return;
                }

                // Basic email validation
                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(phoneText))
                {
                    MessageBox.Show("Please enter your phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtPhone.Focus();
                    return;
                }

                // Validate phone number (must be numeric)
                if (!long.TryParse(phoneText, out long phone))
                {
                    MessageBox.Show("Please enter a valid phone number (numbers only).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtPhone.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtPassword.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    MessageBox.Show("Please confirm your password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtConfirmPassword.Focus();
                    return;
                }

                if (password != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                    txtConfirmPassword.Focus();
                    // Clear and restore placeholder
                    txtConfirmPassword.Text = "Confirm Password";
                    txtConfirmPassword.ForeColor = Color.Gray;
                    txtConfirmPassword.PasswordChar = '\0';
                    return;
                }

                // Create registration DTO
                var registerDto = new RegisterDto
                {
                    FullName = fullName,
                    Email = email,
                    Phone = phone,
                    Password = password,
                    ConfirmPassword = confirmPassword,
                    Role = role
                };

                // Attempt registration
                bool success = await _userService.RegisterAsync(registerDto);

                if (success)
                {
                    MessageBox.Show("Registration successful! You can now sign in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Navigate to login form
                    this.Hide();
                    var loginForm = _serviceProvider.GetRequiredService<LoginForm>();
                    loginForm.Show();
                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSignUp.Text = "SIGN UP";
                    btnSignUp.Enabled = true;
                }
            }
            catch (ArgumentException ex)
            {
                // Handle validation errors from service
                MessageBox.Show(ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSignUp.Text = "SIGN UP";
                btnSignUp.Enabled = true;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Registration Error", isCritical: false);
                btnSignUp.Text = "SIGN UP";
                btnSignUp.Enabled = true;
            }
        }
    }
}