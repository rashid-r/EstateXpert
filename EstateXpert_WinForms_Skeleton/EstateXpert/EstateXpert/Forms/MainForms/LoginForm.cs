using Bunifu.UI.WinForms;
using Bunifu.UI.WinForms.BunifuButton;
using EstateXpert.Application.DTOs;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EstateXpert.Presentation.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IUserService _userService;
        private readonly IServiceProvider _serviceProvider;

        private BunifuLabel lblWelcomeTitle = null!;
        private Label lblWelcomeSubtitle = null!;
        private BunifuButton btnGoToSignUp = null!;

        private BunifuLabel lblSignInTitle = null!;
        private BunifuTextBox txtEmail = null!;
        private BunifuDropdown ddRole = null!;
        private BunifuTextBox txtPassword = null!;
        private IconPictureBox btnPasswordToggle = null!;
        private BunifuButton btnSignIn = null!;
        private BunifuCheckBox chkRemember = null!;
        private Label lblForgot = null!;

        private IconPictureBox btnMinimize = null!;
        private IconPictureBox btnClose = null!;

        // Colors now used from UIConstants


        public LoginForm(IUserService userService, IServiceProvider serviceProvider)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Load += (s, e) => FadeIn();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "EstateXpert - Sign In";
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
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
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
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.Click += (s, e) => System.Windows.Forms.Application.Exit();
            btnClose.MouseEnter += (s, e) => btnClose.IconColor = Color.Red;
            btnClose.MouseLeave += (s, e) => btnClose.IconColor = Color.Gray;

            // === RIGHT SIDE (WHITE) - INPUTS ===
            lblSignInTitle = new BunifuLabel
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = UIConstants.TextDark,
                AutoSize = true
            };

            txtEmail = CreateModernTextBox("Enter your email address", false);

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
            btnPasswordToggle.MouseEnter += (s, e) => btnPasswordToggle.IconColor = UIConstants.BrandColor;
            btnPasswordToggle.MouseLeave += (s, e) => btnPasswordToggle.IconColor = Color.Gray;

            chkRemember = new BunifuCheckBox { Size = new Size(20, 20), Checked = false };

            Label lblRemember = new Label
            {
                Text = "Remember me",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblForgot = new Label
            {
                Text = "Forgot Password?",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UIConstants.BrandColor,
                AutoSize = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            lblForgot.Click += (s, e) => MessageBox.Show("Reset link sent!");

            // === PRIMARY BUTTON: LOG IN (Blue Background, White Text) ===
            btnSignIn = new BunifuButton();
            btnSignIn.Text = "LOG IN";
            btnSignIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSignIn.Size = new Size(140, 40);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.TextAlign = ContentAlignment.MiddleCenter;

            // Idle State
            btnSignIn.OnIdleState.BorderColor = Color.Transparent;
            btnSignIn.OnIdleState.BorderRadius = 35;
            btnSignIn.OnIdleState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignIn.OnIdleState.BorderThickness = 1;
            btnSignIn.OnIdleState.FillColor = UIConstants.BrandColor;
            btnSignIn.OnIdleState.ForeColor = Color.White;
            btnSignIn.OnIdleState.IconLeftImage = null;
            btnSignIn.OnIdleState.IconRightImage = null;

            // Hover State
            btnSignIn.onHoverState.BorderColor = Color.Transparent;
            btnSignIn.onHoverState.BorderRadius = 35;
            btnSignIn.onHoverState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignIn.onHoverState.BorderThickness = 1;
            btnSignIn.onHoverState.FillColor = UIConstants.ButtonHoverColor;
            btnSignIn.onHoverState.ForeColor = Color.White;

            // Pressed State
            btnSignIn.OnPressedState.BorderColor = Color.Transparent;
            btnSignIn.OnPressedState.BorderRadius = 35;
            btnSignIn.OnPressedState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnSignIn.OnPressedState.BorderThickness = 1;
            btnSignIn.OnPressedState.FillColor = UIConstants.BrandColor;
            btnSignIn.OnPressedState.ForeColor = Color.White;

            btnSignIn.Click += BtnLogin_Click;

            var signInIcon = new IconPictureBox
            {
                IconChar = IconChar.SignInAlt,
                IconColor = Color.White,
                IconSize = 16,
                Size = new Size(20, 20),
                Location = new Point(15, 10),
                BackColor = Color.Transparent,
                Enabled = false // Disabled so it doesn't block button clicks
            };
            signInIcon.MouseClick += (s, e) => btnSignIn.PerformClick(); // Forward clicks to button
            btnSignIn.Controls.Add(signInIcon);

            // === LEFT SIDE (BLUE) - WELCOME ===
            lblWelcomeTitle = new BunifuLabel
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblWelcomeSubtitle = new Label
            {
                Text = "To keep connected with us please\nlogin with your personal info",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(220, 220, 255),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // === NAVIGATION BUTTON: SIGN UP (White Background, Blue Text) ===
            btnGoToSignUp = new BunifuButton();
            btnGoToSignUp.Text = "SIGN UP";
            btnGoToSignUp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGoToSignUp.Size = new Size(140, 40);
            btnGoToSignUp.Cursor = Cursors.Hand;
            btnGoToSignUp.TextAlign = ContentAlignment.MiddleCenter;

            // Idle State (White Bg, Blue Text) - FIX FOR "INVISIBLE TEXT"
            btnGoToSignUp.OnIdleState.BorderColor = Color.Transparent;
            btnGoToSignUp.OnIdleState.BorderRadius = 35;
            btnGoToSignUp.OnIdleState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignUp.OnIdleState.BorderThickness = 1;
            btnGoToSignUp.OnIdleState.FillColor = Color.White;
            btnGoToSignUp.OnIdleState.ForeColor = UIConstants.BrandColor; // Text Blue
            btnGoToSignUp.OnIdleState.IconLeftImage = null;
            btnGoToSignUp.OnIdleState.IconRightImage = null;

            // Hover State
            btnGoToSignUp.onHoverState.BorderColor = Color.Transparent;
            btnGoToSignUp.onHoverState.BorderRadius = 35;
            btnGoToSignUp.onHoverState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignUp.onHoverState.BorderThickness = 1;
            btnGoToSignUp.onHoverState.FillColor = Color.FromArgb(240, 240, 240);
            btnGoToSignUp.onHoverState.ForeColor = UIConstants.BrandColor;

            // Pressed State
            btnGoToSignUp.OnPressedState.BorderColor = Color.Transparent;
            btnGoToSignUp.OnPressedState.BorderRadius = 35;
            btnGoToSignUp.OnPressedState.BorderStyle = BunifuButton.BorderStyles.Solid;
            btnGoToSignUp.OnPressedState.BorderThickness = 1;
            btnGoToSignUp.OnPressedState.FillColor = Color.White;
            btnGoToSignUp.OnPressedState.ForeColor = UIConstants.BrandColor;

            btnGoToSignUp.Click += (s, e) =>
            {
                this.Hide();
                var registrationForm = _serviceProvider.GetRequiredService<RegistrationForm>();
                registrationForm.Show();
            };

            var signUpIcon = new IconPictureBox
            {
                IconChar = IconChar.UserPlus,
                IconColor = UIConstants.BrandColor,
                IconSize = 16,
                Size = new Size(20, 20),
                Location = new Point(15, 10),
                BackColor = Color.Transparent,
                Enabled = false
            };
            btnGoToSignUp.Controls.Add(signUpIcon);

            this.Controls.AddRange(new Control[] {
                btnMinimize, btnClose,
                lblSignInTitle, txtEmail, ddRole, txtPassword, btnPasswordToggle,
                chkRemember, lblRemember, lblForgot, btnSignIn,
                lblWelcomeTitle, lblWelcomeSubtitle, btnGoToSignUp
            });

            this.Resize += (s, e) => {
                btnMinimize.Location = new Point(this.Width - 80, 10);
                btnClose.Location = new Point(this.Width - 40, 10);

                int midX = (int)(this.Width * 0.4);
                int rightCenter = midX + (this.Width - midX) / 2;
                int leftCenter = midX / 2;

                int formStartY = Math.Max(100, this.Height / 2 - 200);
                lblSignInTitle.Location = new Point(rightCenter - 175, formStartY);

                txtEmail.Size = new Size(350, 40);
                txtEmail.Location = new Point(rightCenter - 175, lblSignInTitle.Bottom + 40);

                ddRole.Size = new Size(350, 40);
                ddRole.Location = new Point(rightCenter - 175, txtEmail.Bottom + 15);

                txtPassword.Size = new Size(350, 40);
                txtPassword.Location = new Point(rightCenter - 175, ddRole.Bottom + 15);
                btnPasswordToggle.Location = new Point(txtPassword.Right - 35, txtPassword.Top + 10);

                chkRemember.Location = new Point(txtPassword.Left, txtPassword.Bottom + 20);
                lblRemember.Location = new Point(chkRemember.Right + 5, txtPassword.Bottom + 22);
                lblForgot.Location = new Point(txtPassword.Right - lblForgot.Width, txtPassword.Bottom + 22);

                btnSignIn.Location = new Point(rightCenter - 175, lblForgot.Bottom + 40);

                int leftStartY = Math.Max(150, this.Height / 2 - 80);
                int bluePanelWidth = (int)(this.Width * 0.4);
                int centerX = bluePanelWidth / 2;

                lblWelcomeTitle.Location = new Point(centerX - lblWelcomeTitle.Width / 2, leftStartY);
                lblWelcomeSubtitle.Location = new Point(centerX - lblWelcomeSubtitle.Width / 2, lblWelcomeTitle.Bottom + 20);
                btnGoToSignUp.Location = new Point(centerX - btnGoToSignUp.Width / 2, lblWelcomeSubtitle.Bottom + 40);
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

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validate button and services are available
                if (btnSignIn == null)
                {
                    MessageBox.Show("Login button is not initialized. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_userService == null)
                {
                    MessageBox.Show("User service is not available. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Disable button during login
                btnSignIn.Text = "Signing in...";
                btnSignIn.Enabled = false;

                // Validate text boxes are initialized
                if (txtEmail == null || txtPassword == null)
                {
                    MessageBox.Show("Form controls are not properly initialized. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    return;
                }

                // Authenticate user
                // Check if password is placeholder and treat as empty
                string passwordText = txtPassword.Text ?? string.Empty;
                if (passwordText == "Password")
                {
                    passwordText = string.Empty;
                }

                var loginDto = new LoginDto
                {
                    Email = txtEmail.Text?.Trim().ToLower() ?? string.Empty, // Normalize email to lowercase
                    Password = passwordText,
                    RememberMe = chkRemember?.Checked ?? false
                };

                if (string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
                {
                    MessageBox.Show("Please enter both email and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    return;
                }

                var user = await _userService.AuthenticateAsync(loginDto);

                if (user == null)
                {
                    MessageBox.Show("Invalid email or password. Please check your credentials and try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    // Clear password field and restore placeholder
                    txtPassword.Text = "Password";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                    txtPassword.Focus();
                    return;
                }

                if (!user.IsActive)
                {
                    MessageBox.Show("Your account is inactive. Please contact administrator.", "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    return;
                }

                // Check if account is locked
                if (user.LockedUntil.HasValue && user.LockedUntil.Value > DateTime.Now)
                {
                    var minutesLeft = (int)(user.LockedUntil.Value - DateTime.Now).TotalMinutes;
                    MessageBox.Show($"Your account is temporarily locked. Please try again in {minutesLeft} minute(s).", "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    return;
                }

                // Validate selected role matches user's role
                string selectedRole = ddRole.SelectedItem?.ToString() ?? "User";
                if (!user.Role.Equals(selectedRole, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"You are trying to login as {selectedRole}, but your account is registered as {user.Role}. Please select the correct role.", "Role Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSignIn.Text = "LOG IN";
                    btnSignIn.Enabled = true;
                    return;
                }

                // Navigate based on role
                this.Hide();
                NavigateToDashboard(user);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Login Error", isCritical: false);
                btnSignIn.Text = "LOG IN";
                btnSignIn.Enabled = true;
            }
        }

        private void NavigateToDashboard(User user)
        {
            try
            {
                Form? dashboard = null;

                // Navigate based on user role
                switch (user.Role.ToLower())
                {
                    case "user":
                        var wishlistService = _serviceProvider.GetRequiredService<IWishlistService>();
                        var visitService = _serviceProvider.GetRequiredService<IVisitService>();
                        var userPropertyService = _serviceProvider.GetRequiredService<IPropertyService>();
                        dashboard = new PropertyManagementMainForm(wishlistService, visitService, userPropertyService, user);
                        break;

                    case "agent":
                        try
                        {
                            var agentVisitService = _serviceProvider.GetRequiredService<IVisitService>();
                            dashboard = new AgentDashboardMainForm(agentVisitService);
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.HandleException(ex, "Agent Dashboard Navigation", isCritical: false);
                            MessageBox.Show("Failed to load agent dashboard. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Show();
                            return;
                        }
                        break;

                    case "vendor":
                        try
                        {
                            var propertyService = _serviceProvider.GetRequiredService<IPropertyService>();
                            var vendorVisitService = _serviceProvider.GetRequiredService<IVisitService>();
                            dashboard = new VendorDashboardMainForm(propertyService, vendorVisitService, user);
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.HandleException(ex, "Vendor Dashboard Navigation", isCritical: false);
                            MessageBox.Show("Failed to load vendor dashboard. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Show();
                            return;
                        }
                        break;

                    case "admin":
                        dashboard = _serviceProvider.GetRequiredService<AdminDashboardMainForm>();
                        break;

                    default:
                        MessageBox.Show($"Unknown user role: {user.Role}. Please contact administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                        return;
                }

                if (dashboard != null)
                {
                    dashboard.Show();
                    dashboard.FormClosed += (s, args) =>
                    {
                        // When dashboard closes, show login form again
                        this.Show();
                        // Clear password field for security and restore placeholder
                        if (txtPassword != null)
                        {
                            txtPassword.Text = "Password";
                            txtPassword.ForeColor = Color.Gray;
                            txtPassword.PasswordChar = '\0';
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Dashboard Navigation", isCritical: false);
                MessageBox.Show("Failed to navigate to dashboard. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Show();
            }
        }
    }
}