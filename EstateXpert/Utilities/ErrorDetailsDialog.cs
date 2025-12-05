using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EstateXpert.Presentation.Utilities
{
    /// <summary>
    /// A dialog form that displays detailed error information to the user.
    /// </summary>
    public class ErrorDetailsDialog : Form
    {
        private readonly Exception _exception;
        private readonly string _context;
        private readonly bool _isCritical;
        private readonly string _logFilePath;

        private Label lblTitle;
        private Label lblMessage;
        private TextBox txtDetails;
        private Button btnCopy;
        private Button btnViewLog;
        private Button btnOK;
        private Panel panelTop;
        private Panel panelBottom;

        public ErrorDetailsDialog(Exception exception, string context, bool isCritical, string logFilePath)
        {
            _exception = exception;
            _context = context;
            _isCritical = isCritical;
            _logFilePath = logFilePath;

            InitializeComponent();
            PopulateErrorDetails();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = _isCritical ? "Critical Error" : "Application Error";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.TopMost = true;

            // Top panel with icon and title
            panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = _isCritical ? Color.FromArgb(220, 53, 69) : Color.FromArgb(255, 193, 7),
                Padding = new Padding(20, 15, 20, 15)
            };

            lblTitle = new Label
            {
                Text = _isCritical ? "⚠ Critical Error" : "⚠ Application Error",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 20)
            };

            lblMessage = new Label
            {
                Text = _isCritical 
                    ? "A critical error occurred. The application may close."
                    : "An error occurred while using the application.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 45)
            };

            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblMessage);

            // Details text box
            txtDetails = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9),
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            // Bottom panel with buttons
            panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            btnCopy = new Button
            {
                Text = "Copy Details",
                Size = new Size(120, 35),
                Location = new Point(15, 12),
                UseVisualStyleBackColor = true,
                DialogResult = DialogResult.None
            };
            btnCopy.Click += BtnCopy_Click;

            btnViewLog = new Button
            {
                Text = "View Log File",
                Size = new Size(120, 35),
                Location = new Point(145, 12),
                UseVisualStyleBackColor = true,
                DialogResult = DialogResult.None
            };
            btnViewLog.Click += BtnViewLog_Click;

            btnOK = new Button
            {
                Text = _isCritical ? "Close Application" : "OK",
                Size = new Size(100, 35),
                Location = new Point(580, 12),
                UseVisualStyleBackColor = true,
                DialogResult = DialogResult.OK
            };
            btnOK.Click += BtnOK_Click;

            panelBottom.Controls.Add(btnCopy);
            panelBottom.Controls.Add(btnViewLog);
            panelBottom.Controls.Add(btnOK);

            // Add controls to form
            this.Controls.Add(txtDetails);
            this.Controls.Add(panelTop);
            this.Controls.Add(panelBottom);

            this.ResumeLayout(false);
        }

        private void PopulateErrorDetails()
        {
            var details = new StringBuilder();
            
            details.AppendLine($"Error Context: {_context}");
            details.AppendLine($"Error Type: {_exception.GetType().Name}");
            details.AppendLine($"Error Message: {_exception.Message}");
            details.AppendLine();
            
            if (!string.IsNullOrEmpty(_exception.Source))
            {
                details.AppendLine($"Source: {_exception.Source}");
            }
            
            if (_exception.TargetSite != null)
            {
                details.AppendLine($"Method: {_exception.TargetSite}");
            }
            
            details.AppendLine();
            details.AppendLine("Stack Trace:");
            details.AppendLine(new string('-', 60));
            details.AppendLine(_exception.StackTrace ?? "No stack trace available");
            
            if (_exception.InnerException != null)
            {
                details.AppendLine();
                details.AppendLine(new string('-', 60));
                details.AppendLine("Inner Exception:");
                details.AppendLine($"Type: {_exception.InnerException.GetType().Name}");
                details.AppendLine($"Message: {_exception.InnerException.Message}");
                details.AppendLine("Stack Trace:");
                details.AppendLine(_exception.InnerException.StackTrace ?? "No stack trace available");
            }
            
            details.AppendLine();
            details.AppendLine(new string('-', 60));
            details.AppendLine($"Log File: {_logFilePath}");
            details.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            txtDetails.Text = details.ToString();
            txtDetails.SelectionStart = 0;
            txtDetails.SelectionLength = 0;
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(txtDetails.Text);
                MessageBox.Show("Error details copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to copy to clipboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewLog_Click(object sender, EventArgs e)
        {
            try
            {
                if (System.IO.File.Exists(_logFilePath))
                {
                    System.Diagnostics.Process.Start("notepad.exe", _logFilePath);
                }
                else
                {
                    MessageBox.Show("Log file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open log file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (_isCritical)
            {
                System.Windows.Forms.Application.Exit();
            }
            else
            {
                this.Close();
            }
        }
    }
}

