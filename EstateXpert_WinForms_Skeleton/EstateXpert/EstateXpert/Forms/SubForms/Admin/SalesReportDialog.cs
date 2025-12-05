using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace EstateXpert.Presentation.Forms.SubForms.Admin
{
    public partial class SalesReportDialog : Form
    {
        public SalesReportDialog()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(900, 600);
            this.Text = "Sales Report";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Padding = new Padding(20);

            // Header
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
            var lblTitle = new Label 
            { 
                Text = "Sales Performance Report", 
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(15, 23, 42), 
                Location = new Point(0, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Data Grid
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            dgv.Columns.Add("Month", "Month");
            dgv.Columns.Add("PropertiesSold", "Properties Sold");
            dgv.Columns.Add("TotalRevenue", "Total Revenue");
            dgv.Columns.Add("AveragePrice", "Average Price");

            // Mock data
            dgv.Rows.Add("January", "12", "₹1,200,000", "₹100,000");
            dgv.Rows.Add("February", "15", "₹1,500,000", "₹100,000");
            dgv.Rows.Add("March", "18", "₹1,800,000", "₹100,000");
            dgv.Rows.Add("April", "20", "₹2,000,000", "₹100,000");
            dgv.Rows.Add("May", "22", "₹2,200,000", "₹100,000");
            dgv.Rows.Add("June", "25", "₹2,500,000", "₹100,000");

            pnlGrid.Controls.Add(dgv);

            // Close Button
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.Transparent };
            var btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(800, 10),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlFooter.Controls.Add(btnClose);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlHeader);
        }
    }
}

