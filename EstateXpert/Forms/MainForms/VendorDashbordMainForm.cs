using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Forms.SubForms.Vendor;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    public partial class VendorDashboardMainForm : Form
    {
        private readonly IPropertyService _propertyService;
        private readonly IVisitService _visitService;
        private readonly User _currentUser;

        private List<Property> _vendorProperties = new List<Property>();
        private List<Visit> _propertyVisits = new List<Visit>();

        // Tab Panels
        private Panel pnlOverview;
        private Panel pnlMyListings;

        // Current active tab
        private Panel? _activeTab;
        private Panel? _activeNavButton;
        internal Dictionary<string, Panel> _navButtons = new Dictionary<string, Panel>(); // Store navigation buttons by tab name

        // Expose color constants for Designer
        protected Color clrSidebar = Color.FromArgb(23, 41, 58);
        protected Color clrBackground = Color.FromArgb(246, 247, 249);
        protected Color clrPrimary = Color.FromArgb(59, 130, 246);
        protected Color clrTextDark = Color.FromArgb(17, 24, 39);
        protected Color clrTextGray = Color.FromArgb(107, 114, 128);
        protected Color clrGreenCard = Color.FromArgb(163, 230, 53);

        public VendorDashboardMainForm(IPropertyService propertyService, IVisitService visitService, User currentUser)
        {
            _propertyService = propertyService ?? throw new ArgumentNullException(nameof(propertyService));
            _visitService = visitService ?? throw new ArgumentNullException(nameof(visitService));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            Load += VendorDashboardMainForm_Load;
            Resize += VendorDashboardMainForm_Resize;
        }

        private void VendorDashboardMainForm_Resize(object sender, EventArgs e)
        {
            ResizeGridRows();
            ResizeStatCards();
        }

        private async void VendorDashboardMainForm_Load(object sender, EventArgs e)
        {
            await LoadProperties();
            await LoadVisitsForVendorProperties();
            SwitchToTab("Overview");
        }

        private async Task LoadProperties()
        {
            try
            {
                var allProperties = await _propertyService.GetAllPropertiesAsync();
                // Filter by vendor ID and exclude deleted properties
                _vendorProperties = allProperties
                    .Where(p => p.VendorId == _currentUser.UserId && !p.IsDeleted)
                    .OrderByDescending(p => p.PropertyId) // Show newest first
                    .ToList();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Load Vendor Properties", isCritical: false);
                _vendorProperties = new List<Property>(); // Fallback to empty list
            }
        }

        private async Task LoadVisitsForVendorProperties()
        {
            try
            {
                var allVisits = await _visitService.GetAllVisitsAsync();
                // Filter visits that belong to properties owned by the current vendor
                _propertyVisits = allVisits.Where(v => _vendorProperties.Any(p => p.PropertyId == v.PropertyId)).ToList();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Load Visits for Vendor Properties", isCritical: false);
                _propertyVisits = new List<Visit>();
            }
        }

        public void SwitchToTab(string tabName)
        {
            // Update active navigation button
            UpdateActiveNavButton(tabName);
            
            // Hide all tabs
            if (pnlOverview != null) pnlOverview.Visible = false;
            if (pnlMyListings != null) pnlMyListings.Visible = false;

            // Show selected tab
            switch (tabName)
            {
                case "Overview":
                    if (pnlOverview == null) BuildOverviewTab();
                    if (!pnlMainContent.Controls.Contains(pnlOverview))
                        pnlMainContent.Controls.Add(pnlOverview);
                    pnlOverview.Visible = true;
                    pnlOverview.BringToFront();
                    _activeTab = pnlOverview;
                    break;
                case "My Listings":
                    if (pnlMyListings == null) BuildMyListingsTab();
                    if (!pnlMainContent.Controls.Contains(pnlMyListings))
                        pnlMainContent.Controls.Add(pnlMyListings);
                    pnlMyListings.Visible = true;
                    pnlMyListings.BringToFront();
                    _activeTab = pnlMyListings;
                    SetupGridHeader();
                    // Refresh properties and listings when switching to this tab
                    RefreshMyListings();
                    break;
            }
        }

        private void BuildOverviewTab()
        {
            pnlOverview = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 80, 30, 0) }; // Extra top padding for header

            // KPI Stats Cards - Responsive FlowLayoutPanel
            var pnlStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 170,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, // Enable wrapping for responsiveness
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Store reference for resize handling
            pnlOverview.Tag = pnlStats;

            int totalProperties = _vendorProperties.Count;
            int activeListings = _vendorProperties.Count(p => p.Status == "Active");
            int totalViews = 2450; // Mock data

            pnlStats.Controls.Add(CreateStatCard("Total Properties", totalProperties.ToString(), "Owned assets", IconChar.Building, Color.White));
            pnlStats.Controls.Add(CreateStatCard("Active Listings", activeListings.ToString(), "Currently on market", IconChar.ArrowUp, clrGreenCard));
            pnlStats.Controls.Add(CreateStatCard("Total Views (All Time)", totalViews.ToString("N0"), "", IconChar.Eye, Color.White, true));

            // Responsive resize handler for stat cards
            pnlStats.Resize += (s, e) => ResizeStatCards();

            pnlOverview.Controls.Add(pnlStats);
        }

        private void ResizeStatCards()
        {
            if (pnlOverview == null || !pnlOverview.Visible) return;
            var pnlStats = pnlOverview.Tag as FlowLayoutPanel;
            if (pnlStats == null) return;

            // Calculate card width based on available space
            int availableWidth = pnlStats.ClientSize.Width;
            int cardCount = pnlStats.Controls.Count;
            if (cardCount == 0 || availableWidth <= 0) return;

            // Minimum and maximum card width
            int minCardWidth = 250;
            int maxCardWidth = 320;
            int margin = 20;
            
            // Calculate optimal width (3 cards per row, or fewer if space is limited)
            int cardsPerRow = Math.Max(1, Math.Min(3, (availableWidth + margin) / (minCardWidth + margin)));
            int totalMargin = (cardsPerRow - 1) * margin;
            int cardWidth = Math.Max(minCardWidth, Math.Min(maxCardWidth, (availableWidth - totalMargin) / cardsPerRow));

            // Update card widths
            foreach (Control card in pnlStats.Controls)
            {
                if (card is Panel)
                {
                    card.Width = cardWidth;
                }
            }

            // Adjust panel height based on number of rows
            int rows = (int)Math.Ceiling((double)cardCount / cardsPerRow);
            pnlStats.Height = Math.Max(170, (rows * 170) + (rows - 1) * 20);
        }

        private Panel CreateStatCard(string title, string value, string sub, IconChar? icon, Color bg, bool rightIcon = false)
        {
            var p = new Panel 
            { 
                Size = new Size(300, 150), 
                MinimumSize = new Size(280, 150),
                MaximumSize = new Size(320, 150),
                Margin = new Padding(0, 0, 20, 20), 
                BackColor = Color.Transparent 
            };
            p.Paint += (s, e) =>
            {
                using (var path = RoundedRect(p.ClientRectangle, 20))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(new SolidBrush(bg), path);
                    if (bg == Color.White) using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1)) e.Graphics.DrawPath(pen, path);
                }
            };
            var textColor = (bg == clrGreenCard) ? Color.Black : clrTextDark;
            var subColor = (bg == clrGreenCard) ? Color.Black : clrTextGray;

            var lT = new Label { Text = title, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = textColor, Location = new Point(20, 20), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            var lV = new Label { Text = value, Font = new Font("Segoe UI", 28F, FontStyle.Bold), ForeColor = textColor, Location = new Point(15, 50), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            var lS = new Label { Text = sub, Font = new Font("Segoe UI", 9F), ForeColor = subColor, Location = new Point(20, 110), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            p.Controls.AddRange(new Control[] { lT, lV, lS });

            if (icon != null)
            {
                var i = new IconPictureBox 
                { 
                    IconChar = (IconChar)icon, 
                    IconColor = (bg == clrGreenCard) ? Color.Black : clrTextDark, 
                    IconSize = 40, 
                    Size = new Size(50, 50), 
                    BackColor = Color.Transparent,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                i.Location = rightIcon ? new Point(p.Width - 70, 60) : new Point(p.Width - 70, 20);
                p.Controls.Add(i);
                
                // Update icon position on resize
                p.Resize += (s, e) =>
                {
                    i.Location = rightIcon ? new Point(p.Width - 70, 60) : new Point(p.Width - 70, 20);
                };
            }
            return p;
        }

        private void BuildMyListingsTab()
        {
            pnlMyListings = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(30, 20, 30, 0) };

            // Portfolio Header
            var pnlPortHeader = new Panel { Dock = DockStyle.Top, Height = 90 };
            var lblPortTitle = new Label { Text = "My Listings Portfolio", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 10), AutoSize = true };

            var btnAdd = new BunifuButton
            {
                Text = "+ Add New Property",
                Size = new Size(250, 40),
                Location = new Point(800, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.Click += async (s, e) =>
            {
                try
                {
                    var wizard = new AddPropertyWizard(_propertyService, _currentUser.UserId);
                    if (wizard.ShowDialog(this) == DialogResult.OK)
                    {
                        // Reload properties and refresh listings
                        await LoadProperties();
                        LoadListings();
                        ResizeGridRows();
                        
                        // Switch to My Listings tab to show the new property
                        SwitchToTab("My Listings");
                        
                        MessageBox.Show("Property added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "Add Property", isCritical: false);
                }
            };

            // Responsive button positioning
            pnlPortHeader.Resize += (s, e) =>
            {
                btnAdd.Left = pnlPortHeader.Width - btnAdd.Width - 10;
            };

            pnlPortHeader.Controls.AddRange(new Control[] { lblPortTitle, btnAdd });

            // Grid Header
            pnlGridHeader = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.Transparent };

            // Grid Rows
            pnlPortfolioRows = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            // Responsive grid resize handler
            pnlPortfolioRows.Resize += (s, e) => ResizeGridRows();

            pnlMyListings.Controls.Add(pnlPortfolioRows);
            pnlMyListings.Controls.Add(pnlGridHeader);
            pnlMyListings.Controls.Add(pnlPortHeader);
        }

        private void SetupGridHeader()
        {
            if (pnlGridHeader == null) return;
            pnlGridHeader.Controls.Clear();
            pnlGridHeader.Controls.Add(CreateHeaderLabel("Thumbnail", 0.05f));
            pnlGridHeader.Controls.Add(CreateHeaderLabel("Property Address", 0.20f));
            pnlGridHeader.Controls.Add(CreateHeaderLabel("Listed Price", 0.50f));
            pnlGridHeader.Controls.Add(CreateHeaderLabel("Status", 0.70f));
            pnlGridHeader.Controls.Add(CreateHeaderLabel("Actions", 0.85f));
        }

        private Label CreateHeaderLabel(string text, float xPercent)
        {
            var l = new Label { Text = text, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = clrTextGray, AutoSize = true };
            l.Tag = xPercent;
            return l;
        }

        private async void RefreshMyListings()
        {
            await LoadProperties();
            LoadListings();
            ResizeGridRows();
        }

        private void LoadListings()
        {
            if (pnlPortfolioRows == null) return;
            pnlPortfolioRows.Controls.Clear();
            pnlPortfolioRows.SuspendLayout();

            // Show all vendor properties (including Pending status)
            foreach (var prop in _vendorProperties)
            {
                AddListingRow(prop);
            }

            pnlPortfolioRows.ResumeLayout();
        }

        private void AddListingRow(Property property)
        {
            var row = new Panel
            {
                Height = 70,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(0)
            };
            row.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                    e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
            };

            // Thumbnail
            var thumb = new PictureBox
            {
                Size = new Size(90, 50),
                SizeMode = PictureBoxSizeMode.Zoom,
                Tag = 0.05f,
                BackColor = Color.FromArgb(240, 240, 240)
            };
            
            if (!string.IsNullOrEmpty(property.ImageUrl))
            {
                try
                {
                    // Check if it's a local file path or a URL
                    if (File.Exists(property.ImageUrl))
                    {
                        // Local file path - load synchronously
                        thumb.Image = Image.FromFile(property.ImageUrl);
                    }
                    else if (Uri.TryCreate(property.ImageUrl, UriKind.Absolute, out Uri? uri) && 
                             (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                    {
                        // Valid URL - load asynchronously
                        thumb.LoadAsync(property.ImageUrl);
                    }
                    else
                    {
                        // Invalid path/URL - use placeholder
                        thumb.Image = CreateThumbnail(Color.FromArgb(70, 90, 120));
                    }
                }
                catch (Exception ex)
                {
                    // If loading fails, use placeholder
                    GlobalExceptionHandler.HandleException(ex, $"Load Thumbnail for Property {property.PropertyId}", isCritical: false);
                    thumb.Image = CreateThumbnail(Color.FromArgb(70, 90, 120));
                }
            }
            else
            {
                thumb.Image = CreateThumbnail(Color.FromArgb(70, 90, 120));
            }

            var lblAddr = new Label 
            { 
                Text = property.Title, 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), 
                ForeColor = clrTextDark, 
                AutoSize = false,
                Size = new Size(200, 20),
                Tag = 0.20f,
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            };
            var lblPrice = new Label 
            { 
                Text = $"₹{property.Price:N0}", 
                Font = new Font("Segoe UI", 10F), 
                ForeColor = clrTextDark, 
                AutoSize = true, 
                Tag = 0.50f,
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            };
            var badge = CreateStatusBadge(property.Status);
            badge.Tag = 0.70f;

            // Actions Panel
            var pnlActions = new FlowLayoutPanel { Size = new Size(120, 30), FlowDirection = FlowDirection.LeftToRight, Tag = 0.85f };
            
            var btnView = CreateActionIcon(IconChar.Eye);
            btnView.Click += async (s, e) =>
            {
                try
                {
                    var trackVisits = new TrackVisitsDialog(property, _visitService);
                    trackVisits.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "View Visits", isCritical: false);
                }
            };

            var btnEdit = CreateActionIcon(IconChar.Pen);
            btnEdit.Click += async (s, e) =>
            {
                try
                {
                    var editDialog = new EditPropertyDialog(property, _propertyService);
                    if (editDialog.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadProperties(); // Reload from database
                        LoadListings(); // Refresh UI
                        MessageBox.Show("Property updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "Edit Property", isCritical: false);
                }
            };

            var btnDelete = CreateActionIcon(IconChar.TrashAlt);
            btnDelete.Click += async (s, e) =>
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this property?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        await _propertyService.DeletePropertyAsync(property.PropertyId, _currentUser.UserId);
                        await LoadProperties(); // Reload from database
                        LoadListings(); // Refresh UI
                        MessageBox.Show("Property deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "Delete Property", isCritical: false);
                }
            };

            pnlActions.Controls.AddRange(new Control[] { btnView, btnEdit, btnDelete });

            row.Controls.AddRange(new Control[] { thumb, lblAddr, lblPrice, badge, pnlActions });
            pnlPortfolioRows.Controls.Add(row);
        }

        private void ResizeGridRows()
        {
            if (pnlPortfolioRows == null || pnlGridHeader == null) return;
            if (pnlMyListings == null || !pnlMyListings.Visible) return;

            int scrollWidth = SystemInformation.VerticalScrollBarWidth;
            int availableWidth = pnlMyListings.ClientSize.Width - (pnlMyListings.Padding.Left + pnlMyListings.Padding.Right);
            int newWidth = availableWidth - (pnlPortfolioRows.VerticalScroll.Visible ? scrollWidth : 0) - 5;
            
            if (newWidth <= 0) return;

            // Resize grid header labels
            foreach (Control c in pnlGridHeader.Controls)
            {
                if (c.Tag is float pct)
                {
                    int xPos = (int)(newWidth * pct);
                    c.Location = new Point(xPos, 10);
                }
            }

            // Resize all rows
            foreach (Control row in pnlPortfolioRows.Controls)
            {
                if (row is Panel)
                {
                    row.Width = newWidth;
                    foreach (Control c in row.Controls)
                    {
                        if (c.Tag is float pct)
                        {
                            int xPos = (int)(newWidth * pct);
                            c.Location = new Point(xPos, c.Location.Y);
                        }
                    }
                }
            }
        }

        private Panel CreateStatusBadge(string status)
        {
            bool isActive = status == "Active";
            Color bg = isActive ? Color.FromArgb(220, 252, 231) : Color.FromArgb(229, 231, 235);
            Color txt = isActive ? Color.FromArgb(22, 163, 74) : Color.FromArgb(75, 85, 99);
            var p = new Panel { Size = new Size(70, 28), BackColor = Color.Transparent };
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(p.ClientRectangle, 14))
                using (var brush = new SolidBrush(bg)) e.Graphics.FillPath(brush, path);
            };
            var l = new Label { Text = status, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = txt, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            p.Controls.Add(l);
            return p;
        }

        private IconPictureBox CreateActionIcon(IconChar icon)
        {
            var i = new IconPictureBox { IconChar = icon, IconColor = Color.FromArgb(156, 163, 175), IconSize = 18, Size = new Size(25, 25), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 10, 0) };
            i.MouseEnter += (s, e) => i.IconColor = clrPrimary;
            i.MouseLeave += (s, e) => i.IconColor = Color.FromArgb(156, 163, 175);
            return i;
        }

        private Image CreateThumbnail(Color baseColor)
        {
            Bitmap bmp = new Bitmap(90, 50);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                int w = 26, h = 45, gap = 4;
                for (int i = 0; i < 3; i++)
                {
                    using (var brush = new SolidBrush(ControlPaint.Light(baseColor, i * 0.2f)))
                    {
                        g.FillRectangle(brush, i * (w + gap), 2, w, h);
                        g.DrawRectangle(Pens.LightGray, i * (w + gap), 2, w, h);
                    }
                }
            }
            return bmp;
        }

        private GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            r.Width--; r.Height--;
            path.AddArc(r.X, r.Y, radius, radius, 180, 90);
            path.AddArc(r.Right - radius, r.Y, radius, radius, 270, 90);
            path.AddArc(r.Right - radius, r.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(r.X, r.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Updates the active navigation button styling based on the selected tab.
        /// </summary>
        private void UpdateActiveNavButton(string tabName)
        {
            try
            {
                // Map tab names to navigation button keys
                string navKey = tabName switch
                {
                    "Overview" => "Dashboard",
                    "My Listings" => "My Listings",
                    _ => tabName
                };

                // Update all navigation buttons
                foreach (var kvp in _navButtons)
                {
                    var btnPanel = kvp.Value;
                    bool isActive = kvp.Key == navKey;

                    // Find the icon and label controls
                    var ico = btnPanel.Controls.OfType<IconPictureBox>().FirstOrDefault();
                    var lbl = btnPanel.Controls.OfType<Label>().FirstOrDefault();

                    if (ico != null && lbl != null)
                    {
                        // Update styling based on active state - no blue background, just bold/white
                        lbl.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
                        lbl.ForeColor = isActive ? Color.White : Color.Gray;
                        ico.IconColor = isActive ? Color.White : Color.Gray;
                        
                        // Remove blue background - always transparent
                        btnPanel.BackColor = Color.Transparent;
                        
                        // Remove any active indicator bars
                        var indicatorBar = btnPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Left && p.Width == 4);
                        if (indicatorBar != null)
                        {
                            btnPanel.Controls.Remove(indicatorBar);
                            indicatorBar.Dispose();
                        }
                    }
                }

                _activeNavButton = _navButtons.ContainsKey(navKey) ? _navButtons[navKey] : null;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Active Nav Button", isCritical: false);
            }
        }

        // Expose controls for Designer
        protected FlowLayoutPanel pnlPortfolioRows;
        protected Panel pnlGridHeader;
    }
}
