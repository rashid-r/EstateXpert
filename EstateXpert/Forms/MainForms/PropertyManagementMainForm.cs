using Bunifu.UI.WinForms;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using EstateXpert.Presentation.Forms.SubForms.PropertyManagement;
using EstateXpert.Presentation.Utilities;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BunifuButton = Bunifu.UI.WinForms.BunifuButton.BunifuButton;

namespace EstateXpert.Presentation.Forms
{
    public partial class PropertyManagementMainForm : Form
    {
        private readonly IWishlistService _wishlistService;
        private readonly IVisitService _visitService;
        private readonly IPropertyService _propertyService;

        private List<Property> _allProperties = new List<Property>();
        private List<Property> _wishlistProperties = new List<Property>();
        private List<Visit> _scheduledVisits = new List<Visit>();
        private User? _currentUser;

        // Expose for Designer access
        internal List<Visit> ScheduledVisits => _scheduledVisits;
        private Dictionary<int, bool> _wishlistStatus = new Dictionary<int, bool>(); // Cache wishlist status by PropertyId
        private Dictionary<int, List<IconPictureBox>> _heartIcons = new Dictionary<int, List<IconPictureBox>>(); // Track all heart icons for each property
        private HashSet<int> _processingWishlist = new HashSet<int>(); // Track properties currently being processed to prevent race conditions
        private bool _isRefreshingWishlistTab = false; // Prevent concurrent wishlist tab refreshes

        // Tab Panels
        private Panel pnlBrowseProperties;
        private Panel pnlWishlist;
        private Panel pnlScheduledVisits;
        private Panel pnlMyProfile;
        private Panel pnlAITools;

        // Current active tab
        private Panel? _activeTab;
        private Panel? _activeNavButton;
        internal Dictionary<string, Panel> _navButtons = new Dictionary<string, Panel>(); // Store navigation buttons by tab name

        // Filter references for Browse Properties
        private ComboBox? _cmbCityFilter;
        private ComboBox? _cmbTypeFilter;
        private ComboBox? _cmbPriceFilter;

        public PropertyManagementMainForm(IWishlistService wishlistService, IVisitService visitService, IPropertyService propertyService, User? currentUser = null)
        {
            _wishlistService = wishlistService ?? throw new ArgumentNullException(nameof(wishlistService));
            _visitService = visitService ?? throw new ArgumentNullException(nameof(visitService));
            _propertyService = propertyService ?? throw new ArgumentNullException(nameof(propertyService));
            _currentUser = currentUser;
            InitializeComponent();
            Load += PropertyManagementMainForm_Load;
            FormClosing += PropertyManagementMainForm_FormClosing;
        }

        private void PropertyManagementMainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                // Clear user data
                _currentUser = null;
                
                // Clear collections to free memory
                _allProperties?.Clear();
                _wishlistProperties?.Clear();
                _scheduledVisits?.Clear();
                _wishlistStatus?.Clear();
                _heartIcons?.Clear();
                _processingWishlist?.Clear();
                
                // Clear navigation buttons
                _navButtons?.Clear();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Form Closing Cleanup", isCritical: false);
            }
        }

        private async void PropertyManagementMainForm_Load(object sender, EventArgs e)
        {
            await LoadProperties(); // This will also call LoadWishlistStatus
            await LoadWishlist();
            _ = RefreshScheduledVisits(); // Fire-and-forget async call
            UpdateUserDisplay();
            SwitchToTab("Browse Properties");
        }

        private void UpdateUserDisplay()
        {
            if (_currentUser != null && lblUserName != null)
            {
                lblUserName.Text = _currentUser.FullName ?? "User";
            }
        }

        private async Task LoadProperties()
        {
            try
            {
                var properties = await _propertyService.GetAllPropertiesAsync();
                // Show all properties (Active, Pending, etc.) for browsing
                // Exclude only Draft and deleted properties
                _allProperties = properties
                    .Where(p => p.Status != "Draft" && !p.IsDeleted)
                    .OrderByDescending(p => p.CreatedAt) // Show newest first
                    .ToList();

                // Load wishlist status after properties are loaded
                await LoadWishlistStatus();

                // Refresh property cards if browse tab is active
                if (pnlBrowseProperties != null && pnlBrowseProperties.Visible)
                {
                    LoadPropertyCards();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Load Properties", isCritical: false);
                _allProperties = new List<Property>(); // Fallback to empty list
            }
        }

        private async Task LoadWishlist()
        {
            try
            {
                if (_currentUser == null)
                {
                    _wishlistProperties = new List<Property>();
                    return;
                }

                // Load wishlist properties from service
                var wishlistItems = await _wishlistService.GetUserWishlistAsync(_currentUser.UserId);

                // Get property details for wishlist items from already loaded properties
                // If properties aren't loaded yet, load them
                if (!_allProperties.Any())
                {
                    await LoadProperties();
                }

                // Update wishlist properties list
                var wishlistPropertyIds = wishlistItems.Select(w => w.PropertyId).ToList();
                _wishlistProperties = _allProperties
                    .Where(p => wishlistPropertyIds.Contains(p.PropertyId))
                    .ToList();

                // Update wishlist status cache
                foreach (var property in _allProperties)
                {
                    _wishlistStatus[property.PropertyId] = wishlistPropertyIds.Contains(property.PropertyId);
                }

                // Refresh wishlist if wishlist tab is active (on UI thread)
                if (pnlWishlist != null && pnlWishlist.Visible)
                {
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() => RefreshWishlistTab()));
                    }
                    else
                    {
                        RefreshWishlistTab();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Load Wishlist", isCritical: false);
                _wishlistProperties = new List<Property>();
            }
        }

        // OLD MOCK DATA METHOD - KEPT FOR REFERENCE BUT NOT USED
        private async void LoadMockData()
        {
            // Load 20 Properties with PropertyIds
            _allProperties = new List<Property>
            {
                new Property { PropertyId = 1, Title = "Luxury Villa in Kochi", Price = 1200000, City = "Kochi", Category = "For Sale", PropertyType = "Villa", Area = 3500, ImageUrl = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=400&q=80" },
                new Property { PropertyId = 2, Title = "Modern Apartment", Price = 850000, City = "Trivandrum", Category = "For Sale", PropertyType = "Apartment", Area = 1800, ImageUrl = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=400&q=80" },
                new Property { PropertyId = 3, Title = "Seaside Bungalow", Price = 2500000, City = "Calicut", Category = "For Sale", PropertyType = "House", Area = 4500, ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=400&q=80" },
                new Property { PropertyId = 4, Title = "City Center Flat", Price = 5000, City = "Kochi", Category = "For Rent", PropertyType = "Flat", Area = 1200, ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=400&q=80" },
                new Property { PropertyId = 5, Title = "Cozy Cottage", Price = 650000, City = "Munnar", Category = "For Sale", PropertyType = "Cottage", Area = 1500, ImageUrl = "https://images.unsplash.com/photo-1580587771525-78b9dba3b91d?w=400&q=80" },
                new Property { PropertyId = 6, Title = "Penthouse Suite", Price = 3200000, City = "Bangalore", Category = "For Sale", PropertyType = "Penthouse", Area = 4200, ImageUrl = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=400&q=80" },
                new Property { PropertyId = 7, Title = "Studio Apartment", Price = 3500, City = "Mumbai", Category = "For Rent", PropertyType = "Studio", Area = 600, ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=400&q=80" },
                new Property { PropertyId = 8, Title = "Beachfront Villa", Price = 4500000, City = "Goa", Category = "For Sale", PropertyType = "Villa", Area = 5000, ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=400&q=80" },
                new Property { PropertyId = 9, Title = "Downtown Loft", Price = 1800, City = "Delhi", Category = "For Rent", PropertyType = "Loft", Area = 1100, ImageUrl = "https://images.unsplash.com/photo-1505843513577-22bb7d21e455?w=400&q=80" },
                new Property { PropertyId = 10, Title = "Family Townhouse", Price = 950000, City = "Pune", Category = "For Sale", PropertyType = "Townhouse", Area = 2200, ImageUrl = "https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?w=400&q=80" },
                new Property { PropertyId = 11, Title = "Luxury Condo", Price = 2800, City = "Hyderabad", Category = "For Rent", PropertyType = "Condo", Area = 1600, ImageUrl = "https://images.unsplash.com/photo-1600607687644-c7171b42498b?w=400&q=80" },
                new Property { PropertyId = 12, Title = "Mountain View House", Price = 1800000, City = "Munnar", Category = "For Sale", PropertyType = "House", Area = 3800, ImageUrl = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=400&q=80" },
                new Property { PropertyId = 13, Title = "Modern Duplex", Price = 1400000, City = "Kochi", Category = "For Sale", PropertyType = "Duplex", Area = 2800, ImageUrl = "https://images.unsplash.com/photo-1600585154084-4e5fe7c39198?w=400&q=80" },
                new Property { PropertyId = 14, Title = "Garden Apartment", Price = 4200, City = "Trivandrum", Category = "For Rent", PropertyType = "Apartment", Area = 1400, ImageUrl = "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?w=400&q=80" },
                new Property { PropertyId = 15, Title = "Luxury Mansion", Price = 5500000, City = "Bangalore", Category = "For Sale", PropertyType = "Mansion", Area = 6500, ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=400&q=80" },
                new Property { PropertyId = 16, Title = "Cozy Studio", Price = 2800, City = "Calicut", Category = "For Rent", PropertyType = "Studio", Area = 550, ImageUrl = "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?w=400&q=80" },
                new Property { PropertyId = 17, Title = "Waterfront Estate", Price = 3800000, City = "Kochi", Category = "For Sale", PropertyType = "Estate", Area = 5800, ImageUrl = "https://images.unsplash.com/photo-1600585154526-990dced4db0d?w=400&q=80" },
                new Property { PropertyId = 18, Title = "Executive Apartment", Price = 5500, City = "Mumbai", Category = "For Rent", PropertyType = "Apartment", Area = 1900, ImageUrl = "https://images.unsplash.com/photo-1600607687644-c7171b42498b?w=400&q=80" },
                new Property { PropertyId = 19, Title = "Countryside Villa", Price = 2200000, City = "Munnar", Category = "For Sale", PropertyType = "Villa", Area = 4000, ImageUrl = "https://images.unsplash.com/photo-1600566753086-00f18fb6b3ea?w=400&q=80" },
                new Property { PropertyId = 20, Title = "Urban Flat", Price = 3800, City = "Delhi", Category = "For Rent", PropertyType = "Flat", Area = 1300, ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=400&q=80" }
            };

            // Mock User
            _currentUser = new User { UserId = 1, FullName = "John Doe", Email = "john@example.com", Role = "User", IsPremium = false };

            // Load wishlist status for all properties
            await LoadWishlistStatus();

            // Mock Scheduled Visits
            _scheduledVisits = new List<Visit>
            {
                new Visit { VisitId = 1, PropertyId = 1, PropertyTitle = "Luxury Villa in Kochi", ScheduledDate = DateTime.Now.AddDays(2), Status = "Confirmed", BuyerName = "John Doe", BuyerPhone = "9876543210" },
                new Visit { VisitId = 2, PropertyId = 2, PropertyTitle = "Modern Apartment", ScheduledDate = DateTime.Now.AddDays(5), Status = "Pending", BuyerName = "John Doe", BuyerPhone = "9876543210" },
                new Visit { VisitId = 3, PropertyId = 3, PropertyTitle = "Seaside Bungalow", ScheduledDate = DateTime.Now.AddDays(-2), Status = "Completed", BuyerName = "John Doe", BuyerPhone = "9876543210" }
            };

        }

        private async Task LoadWishlistStatus()
        {
            if (_currentUser == null) return;

            // Load wishlist status for all properties
            foreach (var property in _allProperties)
            {
                bool isInWishlist = await _wishlistService.IsInWishlistAsync(_currentUser.UserId, property.PropertyId);
                _wishlistStatus[property.PropertyId] = isInWishlist;

                if (isInWishlist && !_wishlistProperties.Any(p => p.PropertyId == property.PropertyId))
                {
                    _wishlistProperties.Add(property);
                }
            }
        }

        public async void SwitchToTab(string tabName)
        {
            // Update active navigation button
            UpdateActiveNavButton(tabName);
            
            // Hide all tabs
            if (pnlBrowseProperties != null) pnlBrowseProperties.Visible = false;
            if (pnlWishlist != null) pnlWishlist.Visible = false;
            if (pnlScheduledVisits != null) pnlScheduledVisits.Visible = false;
            if (pnlMyProfile != null) pnlMyProfile.Visible = false;
            if (pnlAITools != null) pnlAITools.Visible = false;

            // Show selected tab
            switch (tabName)
            {
                case "Browse Properties":
                    if (pnlBrowseProperties == null) BuildBrowsePropertiesTab();
                    if (!pnlMainContent.Controls.Contains(pnlBrowseProperties))
                        pnlMainContent.Controls.Add(pnlBrowseProperties);
                    pnlBrowseProperties.Visible = true;
                    pnlBrowseProperties.BringToFront();
                    _activeTab = pnlBrowseProperties;
                    break;
                case "My Wishlist":
                    // Refresh wishlist data before showing tab
                    await LoadWishlist();
                    if (pnlWishlist == null) BuildWishlistTab();
                    else RefreshWishlistTab(); // Refresh existing tab
                    if (!pnlMainContent.Controls.Contains(pnlWishlist))
                        pnlMainContent.Controls.Add(pnlWishlist);
                    pnlWishlist.Visible = true;
                    pnlWishlist.BringToFront();
                    _activeTab = pnlWishlist;
                    break;
                case "Scheduled Visits":
                    // Always refresh visits when switching to this tab to show latest data
                    await RefreshScheduledVisits();
                    if (pnlScheduledVisits == null) BuildScheduledVisitsTab();
                    else
                    {
                        // Rebuild the tab to show updated visits
                        pnlScheduledVisits.Controls.Clear();
                        BuildScheduledVisitsTab();
                    }
                    if (!pnlMainContent.Controls.Contains(pnlScheduledVisits))
                        pnlMainContent.Controls.Add(pnlScheduledVisits);
                    pnlScheduledVisits.Visible = true;
                    pnlScheduledVisits.BringToFront();
                    _activeTab = pnlScheduledVisits;
                    break;
                case "My Profile":
                    if (pnlMyProfile == null) BuildMyProfileTab();
                    if (!pnlMainContent.Controls.Contains(pnlMyProfile))
                        pnlMainContent.Controls.Add(pnlMyProfile);
                    pnlMyProfile.Visible = true;
                    pnlMyProfile.BringToFront();
                    _activeTab = pnlMyProfile;
                    break;
                case "AI Tools":
                    if (pnlAITools == null) BuildAIToolsTab();
                    if (!pnlMainContent.Controls.Contains(pnlAITools))
                        pnlMainContent.Controls.Add(pnlAITools);
                    pnlAITools.Visible = true;
                    pnlAITools.BringToFront();
                    _activeTab = pnlAITools;
                    break;
            }
        }

        private void BuildBrowsePropertiesTab()
        {
            pnlBrowseProperties = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(20) };

            // Search and Filters
            var pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "Browse Properties", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = clrTextDark, Location = new Point(0, 5), AutoSize = true };

            var pnlFilters = new Panel { Location = new Point(0, 50), Size = new Size(800, 40), BackColor = Color.Transparent };
            var lblFilterBy = new Label { Text = "Filter by:", Font = new Font("Segoe UI", 10F), ForeColor = clrTextDark, Location = new Point(0, 10), AutoSize = true };

            _cmbCityFilter = CreateFilterCombo("City", 70, new[] { "All", "Kochi", "Trivandrum", "Calicut", "Munnar", "Bangalore", "Mumbai" });
            _cmbTypeFilter = CreateFilterCombo("Type", 210, new[] { "All", "Villa", "Apartment", "House", "Flat", "Cottage" });
            _cmbPriceFilter = CreateFilterCombo("Price Range", 350, new[] { "All", "Under 1M", "1M - 2M", "2M - 5M", "Above 5M" });

            // Add filter change handlers
            _cmbCityFilter.SelectedIndexChanged += (s, e) => FilterProperties();
            _cmbTypeFilter.SelectedIndexChanged += (s, e) => FilterProperties();
            _cmbPriceFilter.SelectedIndexChanged += (s, e) => FilterProperties();

            var btnRefresh = new BunifuButton
            {
                Text = "Refresh",
                Size = new Size(90, 30),
                Location = new Point(500, 2),
                BackColor1 = Color.White,
                ForeColor = clrTextDark,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => FilterProperties();

            pnlFilters.Controls.AddRange(new Control[] { lblFilterBy, _cmbCityFilter, _cmbTypeFilter, _cmbPriceFilter, btnRefresh });
            pnlTopBar.Controls.AddRange(new Control[] { lblTitle, pnlFilters });

            // Property Grid
            var pnlPropertyCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0),
                TabStop = false
            };

            pnlBrowseProperties.Controls.Add(pnlPropertyCards);
            pnlBrowseProperties.Controls.Add(pnlTopBar);

            // Store reference for later use
            pnlBrowseProperties.Tag = pnlPropertyCards;

            // Load cards
            LoadPropertyCards();
        }

        private ComboBox CreateFilterCombo(string text, int x, string[] items)
        {
            var cmb = new ComboBox
            {
                Text = text,
                Location = new Point(x, 5),
                Size = new Size(130, 30),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.DimGray,
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmb.Items.AddRange(items);
            return cmb;
        }

        private void FilterProperties()
        {
            LoadPropertyCards();
        }

        private void LoadPropertyCards()
        {
            var pnlPropertyCards = pnlBrowseProperties?.Tag as FlowLayoutPanel;
            if (pnlPropertyCards == null || pnlPropertyCards.IsDisposed) return;

            // Create a copy of controls collection to avoid modification during iteration
            var cardsToProcess = pnlPropertyCards.Controls.Cast<Control>().ToList();

            // Remove old heart icons from tracking for browse properties
            foreach (Control card in cardsToProcess)
            {
                try
                {
                    if (card == null || card.IsDisposed) continue;

                    var heartIcon = FindHeartIconInCard(card);
                    if (heartIcon != null && !heartIcon.IsDisposed && heartIcon.Tag != null)
                    {
                        int propId = (int)heartIcon.Tag;
                        if (_heartIcons.ContainsKey(propId))
                        {
                            _heartIcons[propId].Remove(heartIcon);
                            if (_heartIcons[propId].Count == 0)
                            {
                                _heartIcons.Remove(propId);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log but continue processing other cards
                    GlobalExceptionHandler.HandleException(ex, "Processing property card", isCritical: false);
                }
            }

            // Suspend layout to prevent flickering
            pnlPropertyCards.SuspendLayout();

            try
            {
                // Clear existing cards safely
                var controlsToRemove = pnlPropertyCards.Controls.Cast<Control>().ToList();
                foreach (var control in controlsToRemove)
                {
                    try
                    {
                        if (!control.IsDisposed)
                        {
                            control.Dispose();
                        }
                    }
                    catch
                    {
                        // Ignore disposal errors
                    }
                }
                pnlPropertyCards.Controls.Clear();

                // Get filter values
                string searchText = txtSearch?.Text?.ToLower() ?? "";
                string cityFilter = _cmbCityFilter?.SelectedItem?.ToString() ?? "All";
                string typeFilter = _cmbTypeFilter?.SelectedItem?.ToString() ?? "All";
                string priceFilter = _cmbPriceFilter?.SelectedItem?.ToString() ?? "All";

                // Filter properties
                var filteredProperties = _allProperties.Where(prop =>
                {
                    // Search filter
                    bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                        prop.Title.ToLower().Contains(searchText) ||
                        prop.City.ToLower().Contains(searchText) ||
                        prop.PropertyType.ToLower().Contains(searchText) ||
                        prop.Price.ToString().Contains(searchText);

                    // City filter
                    bool matchesCity = cityFilter == "All" || prop.City == cityFilter;

                    // Type filter
                    bool matchesType = typeFilter == "All" || prop.PropertyType == typeFilter;

                    // Price filter
                    bool matchesPrice = priceFilter == "All" || CheckPriceRange(prop.Price, priceFilter);

                    return matchesSearch && matchesCity && matchesType && matchesPrice;
                }).ToList();

                foreach (var prop in filteredProperties)
                {
                    if (prop != null)
                    {
                        try
                        {
                            var card = CreatePropertyCard(prop);
                            pnlPropertyCards.Controls.Add(card);
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.HandleException(ex, $"Creating card for property {prop.PropertyId}", isCritical: false);
                        }
                    }
                }
            }
            finally
            {
                pnlPropertyCards.ResumeLayout(true);
            }
        }

        private bool CheckPriceRange(decimal price, string priceRange)
        {
            return priceRange switch
            {
                "Under 1M" => price < 1000000,
                "1M - 2M" => price >= 1000000 && price <= 2000000,
                "2M - 5M" => price > 2000000 && price <= 5000000,
                "Above 5M" => price > 5000000,
                _ => true
            };
        }

        private Panel CreatePropertyCard(Property property)
        {
            var card = new Panel
            {
                Size = new Size(300, 360),
                BackColor = Color.White,
                Margin = new Padding(10, 0, 10, 20),
                TabStop = false // Prevent focus highlighting
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var picImage = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.FromArgb(240, 240, 240),
                SizeMode = PictureBoxSizeMode.StretchImage,
                TabStop = false
            };

            if (!string.IsNullOrEmpty(property.ImageUrl))
            {
                try { picImage.LoadAsync(property.ImageUrl); }
                catch { }
            }

            var lblBadge = new Label
            {
                Text = property.Category,
                BackColor = Color.FromArgb(220, 252, 231),
                ForeColor = Color.FromArgb(22, 163, 74),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(60, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 130),
                TabStop = false
            };

            // Check wishlist status
            bool isInWishlist = _wishlistStatus.ContainsKey(property.PropertyId) && _wishlistStatus[property.PropertyId];

            var btnHeart = new IconPictureBox
            {
                IconChar = IconChar.Heart,
                IconColor = isInWishlist ? Color.Red : Color.Gray,
                IconSize = 18,
                Size = new Size(30, 30),
                Location = new Point(260, 10),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = property.PropertyId // Store PropertyId for easy access
            };
            btnHeart.Click += async (s, e) =>
            {
                try
                {
                    await ToggleWishlist(property.PropertyId);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.HandleException(ex, "Heart Icon Click", isCritical: false);
                }
            };

            // Register this heart icon for the property
            if (!_heartIcons.ContainsKey(property.PropertyId))
            {
                _heartIcons[property.PropertyId] = new List<IconPictureBox>();
            }
            _heartIcons[property.PropertyId].Add(btnHeart);

            picImage.Controls.Add(lblBadge);
            picImage.Controls.Add(btnHeart);

            var pnlDetails = new Panel 
            { 
                Dock = DockStyle.Fill, 
                Padding = new Padding(12),
                TabStop = false
            };

            // Use proper rupee symbol (?) - ensure font supports it
            string priceText = property.Category == "Rent" ? $"?{property.Price:N0}/mo" : $"?{property.Price:N0}";
            var lblPrice = new Label
            {
                Text = priceText,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(8, 8),
                AutoSize = true,
                TabStop = false
            };

            var lblTitle = new Label
            {
                Text = property.Title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(8, 38),
                AutoSize = true,
                TabStop = false
            };

            var pnlIcons = new FlowLayoutPanel
            {
                Location = new Point(8, 65),
                Size = new Size(280, 30),
                FlowDirection = FlowDirection.LeftToRight,
                TabStop = false
            };
            pnlIcons.Controls.Add(CreateIconStat(IconChar.Bed, "3"));
            pnlIcons.Controls.Add(CreateIconStat(IconChar.Bath, "2"));
            pnlIcons.Controls.Add(CreateIconStat(IconChar.RulerCombined, $"{property.Area} sqft"));

            var btnSchedule = new BunifuButton
            {
                Text = "Schedule Visit",
                Size = new Size(130, 35),
                Location = new Point(10, 110),
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSchedule.Click += async (s, e) =>
            {
                try
                {
                    if (property == null)
                    {
                        MessageBox.Show("Property information is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validate current user
                    if (_currentUser == null)
                    {
                        MessageBox.Show("User information is not available. Please login again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Create dialog with error handling
                    ScheduleVisitDialog scheduleDialog = null;
                    try
                    {
                        scheduleDialog = new ScheduleVisitDialog(_visitService, _currentUser);
                        scheduleDialog.SelectedProperty = property;

                        if (scheduleDialog.ShowDialog(this) == DialogResult.OK)
                        {
                            // Refresh scheduled visits and wait for it to complete
                            await RefreshScheduledVisits();
                            
                            // Show success message
                            MessageBox.Show("Visit scheduled successfully! You can view it in the Scheduled Visits tab.", 
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error opening schedule dialog: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        if (scheduleDialog != null)
                        {
                            try { scheduleDialog.Dispose(); } catch { }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening schedule dialog: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnView = new BunifuButton
            {
                Text = "View Details",
                Size = new Size(130, 35),
                Location = new Point(148, 110),
                BackColor1 = Color.White,
                ForeColor = clrPrimary,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnView.Click += (s, e) =>
            {
                try
                {
                    var detailsForm = new PropertyDetailsView(property, _visitService, _currentUser);
                    detailsForm.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening property details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            pnlDetails.Controls.AddRange(new Control[] { lblPrice, lblTitle, pnlIcons, btnSchedule, btnView });
            card.Controls.Add(pnlDetails);
            card.Controls.Add(picImage);

            return card;
        }

        private async Task ToggleWishlist(int propertyId)
        {
            // Prevent multiple simultaneous operations on the same property
            if (_processingWishlist.Contains(propertyId))
            {
                return; // Already processing this property
            }

            if (_currentUser == null)
            {
                MessageBox.Show("Please login to use wishlist feature.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Find the property
            var property = _allProperties.FirstOrDefault(p => p.PropertyId == propertyId);
            if (property == null)
            {
                MessageBox.Show("Property not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add to processing set
            _processingWishlist.Add(propertyId);

            try
            {
                // Always check current status with service first (most reliable)
                bool isCurrentlyInWishlist = await _wishlistService.IsInWishlistAsync(_currentUser.UserId, propertyId);

                // Update cache to match service
                _wishlistStatus[propertyId] = isCurrentlyInWishlist;

                bool success = false;

                // Perform the toggle operation
                if (isCurrentlyInWishlist)
                {
                    // Remove from wishlist
                    success = await _wishlistService.RemoveFromWishlistAsync(_currentUser.UserId, propertyId);
                }
                else
                {
                    // Add to wishlist
                    success = await _wishlistService.AddToWishlistAsync(_currentUser.UserId, propertyId);
                }

                if (!success)
                {
                    // Operation failed, show message on UI thread
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() =>
                        {
                            MessageBox.Show("Failed to update wishlist. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }));
                    }
                    else
                    {
                        MessageBox.Show("Failed to update wishlist. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                // Verify the operation succeeded by checking service again
                bool verifiedStatus = await _wishlistService.IsInWishlistAsync(_currentUser.UserId, propertyId);

                // Update cache with verified status on UI thread
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        _wishlistStatus[propertyId] = verifiedStatus;
                        UpdateWishlistUI(propertyId, property, verifiedStatus);
                    }));
                }
                else
                {
                    _wishlistStatus[propertyId] = verifiedStatus;
                    UpdateWishlistUI(propertyId, property, verifiedStatus);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Toggle Wishlist", isCritical: false);

                // Show error on UI thread
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"Error updating wishlist: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                else
                {
                    MessageBox.Show($"Error updating wishlist: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                // Remove from processing set
                _processingWishlist.Remove(propertyId);
            }
        }

        private void UpdateWishlistUI(int propertyId, Property property, bool verifiedStatus)
        {
            try
            {
                // Update wishlist properties list
                if (verifiedStatus)
                {
                    // In wishlist
                    if (!_wishlistProperties.Any(p => p.PropertyId == propertyId))
                    {
                        _wishlistProperties.Add(property);
                    }
                }
                else
                {
                    // Not in wishlist - remove from list
                    _wishlistProperties.RemoveAll(p => p.PropertyId == propertyId);
                }

                // Update ALL heart icons for this property (in all tabs) with verified status
                // This is enough - no need to refresh the entire page
                UpdateAllHeartIcons(propertyId, verifiedStatus);

                // Only update wishlist tab if it's currently visible - add/remove specific card without full refresh
                if (_activeTab == pnlWishlist && pnlWishlist != null && !pnlWishlist.IsDisposed)
                {
                    try
                    {
                        UpdateWishlistTabSingleCard(propertyId, property, verifiedStatus);
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.HandleException(ex, "Update Wishlist Tab Card", isCritical: false);
                    }
                }

                // No need to refresh browse properties tab - heart icon update is sufficient
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Wishlist UI", isCritical: false);
            }
        }

        /// <summary>
        /// Updates a single card in the wishlist tab without refreshing the entire tab.
        /// </summary>
        private void UpdateWishlistTabSingleCard(int propertyId, Property property, bool isInWishlist)
        {
            if (pnlWishlist == null || pnlWishlist.IsDisposed) return;

            try
            {
                var pnlWishlistCards = pnlWishlist.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();
                if (pnlWishlistCards == null || pnlWishlistCards.IsDisposed) return;

                if (isInWishlist)
                {
                    // Add card if it doesn't exist
                    bool cardExists = false;
                    foreach (Control card in pnlWishlistCards.Controls)
                    {
                        var heartIcon = FindHeartIconInCard(card);
                        if (heartIcon != null && heartIcon.Tag != null && (int)heartIcon.Tag == propertyId)
                        {
                            cardExists = true;
                            break;
                        }
                    }

                    if (!cardExists)
                    {
                        var newCard = CreatePropertyCard(property);
                        pnlWishlistCards.Controls.Add(newCard);
                    }
                }
                else
                {
                    // Remove card if it exists
                    Control? cardToRemove = null;
                    foreach (Control card in pnlWishlistCards.Controls)
                    {
                        var heartIcon = FindHeartIconInCard(card);
                        if (heartIcon != null && heartIcon.Tag != null && (int)heartIcon.Tag == propertyId)
                        {
                            cardToRemove = card;
                            break;
                        }
                    }

                    if (cardToRemove != null)
                    {
                        // Remove heart icon from tracking
                        var heartIcon = FindHeartIconInCard(cardToRemove);
                        if (heartIcon != null && heartIcon.Tag != null)
                        {
                            int propId = (int)heartIcon.Tag;
                            if (_heartIcons.ContainsKey(propId))
                            {
                                _heartIcons[propId].Remove(heartIcon);
                                if (_heartIcons[propId].Count == 0)
                                {
                                    _heartIcons.Remove(propId);
                                }
                            }
                        }

                        pnlWishlistCards.Controls.Remove(cardToRemove);
                        try
                        {
                            if (!cardToRemove.IsDisposed)
                            {
                                cardToRemove.Dispose();
                            }
                        }
                        catch
                        {
                            // Ignore disposal errors
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Wishlist Tab Single Card", isCritical: false);
            }
        }

        private void UpdateAllHeartIcons(int propertyId, bool isInWishlist)
        {
            try
            {
                if (_heartIcons.ContainsKey(propertyId))
                {
                    // Create a copy of the list to avoid modification during iteration
                    var iconsToUpdate = _heartIcons[propertyId].ToList();

                    foreach (var heartIcon in iconsToUpdate)
                    {
                        if (heartIcon != null && !heartIcon.IsDisposed && heartIcon.IsHandleCreated)
                        {
                            if (heartIcon.InvokeRequired)
                            {
                                heartIcon.Invoke(new Action(() =>
                                {
                                    heartIcon.IconColor = isInWishlist ? Color.Red : Color.Gray;
                                }));
                            }
                            else
                            {
                                heartIcon.IconColor = isInWishlist ? Color.Red : Color.Gray;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Heart Icons", isCritical: false);
            }
        }

        private async void RefreshWishlistTab()
        {
            if (pnlWishlist == null || pnlWishlist.IsDisposed) return;

            // Prevent concurrent refreshes
            if (_isRefreshingWishlistTab) return;

            _isRefreshingWishlistTab = true;

            try
            {
                // Reload wishlist data first to ensure it's up to date
                await LoadWishlist();

                // Ensure we're on the UI thread
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        try
                        {
                            RefreshWishlistTabUI();
                        }
                        finally
                        {
                            _isRefreshingWishlistTab = false;
                        }
                    }));
                }
                else
                {
                    try
                    {
                        RefreshWishlistTabUI();
                    }
                    finally
                    {
                        _isRefreshingWishlistTab = false;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Refresh Wishlist Tab", isCritical: false);
                _isRefreshingWishlistTab = false;
            }
        }

        private void RefreshWishlistTabUI()
        {
            if (pnlWishlist == null || pnlWishlist.IsDisposed) return;

            try
            {
                // Find the FlowLayoutPanel containing wishlist cards
                var pnlWishlistCards = pnlWishlist.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();
                if (pnlWishlistCards == null || pnlWishlistCards.IsDisposed) return;

                // Create a copy of controls collection to avoid modification during iteration
                var cardsToProcess = pnlWishlistCards.Controls.Cast<Control>().ToList();

                // Remove old heart icons from tracking for wishlist cards
                foreach (Control card in cardsToProcess)
                {
                    try
                    {
                        if (card == null || card.IsDisposed) continue;

                        var heartIcon = FindHeartIconInCard(card);
                        if (heartIcon != null && !heartIcon.IsDisposed && heartIcon.Tag != null)
                        {
                            int propId = (int)heartIcon.Tag;
                            if (_heartIcons.ContainsKey(propId))
                            {
                                _heartIcons[propId].Remove(heartIcon);
                                if (_heartIcons[propId].Count == 0)
                                {
                                    _heartIcons.Remove(propId);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log but continue processing other cards
                        GlobalExceptionHandler.HandleException(ex, "Processing wishlist card", isCritical: false);
                    }
                }

                // Suspend layout to prevent flickering
                pnlWishlistCards.SuspendLayout();

                try
                {
                    // Clear existing cards safely
                    var controlsToRemove = pnlWishlistCards.Controls.Cast<Control>().ToList();
                    foreach (var control in controlsToRemove)
                    {
                        try
                        {
                            if (!control.IsDisposed)
                            {
                                control.Dispose();
                            }
                        }
                        catch
                        {
                            // Ignore disposal errors
                        }
                    }
                    pnlWishlistCards.Controls.Clear();

                    // Rebuild cards from current wishlist
                    foreach (var prop in _wishlistProperties)
                    {
                        if (prop != null)
                        {
                            try
                            {
                                var card = CreatePropertyCard(prop);
                                pnlWishlistCards.Controls.Add(card);
                            }
                            catch (Exception ex)
                            {
                                GlobalExceptionHandler.HandleException(ex, $"Creating card for property {prop.PropertyId}", isCritical: false);
                            }
                        }
                    }
                }
                finally
                {
                    pnlWishlistCards.ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Refresh Wishlist Tab UI", isCritical: false);
            }
        }

        private IconPictureBox FindHeartIconInCard(Control card)
        {
            // Check direct children
            var heartIcon = card.Controls.OfType<IconPictureBox>()
                .FirstOrDefault(ic => ic.IconChar == IconChar.Heart);

            if (heartIcon != null) return heartIcon;

            // Check nested controls (PictureBox might contain the heart icon)
            foreach (Control child in card.Controls)
            {
                if (child is PictureBox picBox)
                {
                    heartIcon = picBox.Controls.OfType<IconPictureBox>()
                        .FirstOrDefault(ic => ic.IconChar == IconChar.Heart);
                    if (heartIcon != null) return heartIcon;
                }
            }

            return null;
        }

        private Panel CreateIconStat(IconChar icon, string text)
        {
            var p = new Panel 
            { 
                Size = new Size(60, 25), 
                Margin = new Padding(0, 0, 10, 0),
                TabStop = false
            };
            
            var i = new IconPictureBox 
            { 
                IconChar = icon, 
                IconColor = Color.Gray, 
                IconSize = 14, 
                Location = new Point(0, 4),
                TabStop = false
            };
            var l = new Label 
            { 
                Text = text, 
                Font = new Font("Segoe UI", 8F), 
                ForeColor = Color.Gray, 
                Location = new Point(18, 4), 
                AutoSize = true,
                TabStop = false
            };
            p.Controls.Add(i);
            p.Controls.Add(l);
            return p;
        }

        private void BuildWishlistTab()
        {
            pnlWishlist = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(20) };

            // Title bar at the top
            var pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };
            var lblTitle = new Label
            {
                Text = "My Wishlist",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 10),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlTopBar.Controls.Add(lblTitle);

            var pnlWishlistCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            foreach (var prop in _wishlistProperties)
            {
                pnlWishlistCards.Controls.Add(CreatePropertyCard(prop));
            }

            // Add controls in correct order
            pnlWishlist.Controls.Add(pnlWishlistCards);
            pnlWishlist.Controls.Add(pnlTopBar);
        }

        private async Task RefreshScheduledVisits()
        {
            try
            {
                if (_currentUser == null || _visitService == null) return;

                // Load visits for current user
                var visits = await _visitService.GetAllVisitsAsync();
                _scheduledVisits = visits.Where(v => v.BuyerId == _currentUser.UserId).ToList();

                // Refresh the scheduled visits tab if it's currently visible
                if (pnlScheduledVisits != null && pnlScheduledVisits.Visible)
                {
                    pnlScheduledVisits.Controls.Clear();
                    BuildScheduledVisitsTab();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Refresh Scheduled Visits", isCritical: false);
            }
        }


        private void BuildScheduledVisitsTab()
        {
            pnlScheduledVisits = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(20) };

            // Title - Add first and dock to Top so it appears above the visits panel
            var lblTitle = new Label
            {
                Text = "Scheduled Visits",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 10, 0, 0)
            };

            var pnlVisits = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0),
                FlowDirection = FlowDirection.TopDown
            };

            // Display visits from the already-refreshed _scheduledVisits list
            foreach (var visit in _scheduledVisits)
            {
                pnlVisits.Controls.Add(CreateVisitCard(visit));
            }

            // Add title first, then visits panel - this ensures proper z-order
            pnlScheduledVisits.Controls.Add(lblTitle);
            pnlScheduledVisits.Controls.Add(pnlVisits);
        }

        private Panel CreateVisitCard(Visit visit)
        {
            var card = new Panel
            {
                Size = new Size(800, 100),
                BackColor = Color.White,
                Margin = new Padding(10),
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var lblProperty = new Label
            {
                Text = visit.PropertyTitle ?? "Unknown Property",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(15, 15),
                AutoSize = true
            };

            var lblDate = new Label
            {
                Text = $"Date: {visit.ScheduledDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "Not scheduled"}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextGray,
                Location = new Point(15, 40),
                AutoSize = true
            };

            var lblStatus = new Label
            {
                Text = visit.Status,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GetStatusColor(visit.Status),
                Location = new Point(15, 65),
                AutoSize = true
            };

            var lblNotes = new Label
            {
                Text = string.IsNullOrWhiteSpace(visit.Feedback) ? "" : visit.Feedback,
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrTextGray,
                Location = new Point(15, 85),
                AutoSize = true
            };

            var btnFeedback = new BunifuButton
            {
                Text = "Add Feedback",
                Size = new Size(120, 35),
                Location = new Point(650, 30),
                BackColor1 = clrPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFeedback.Click += (s, e) =>
            {
                var feedbackForm = new AddFeedbackDialog(visit);
                feedbackForm.ShowDialog(this);
            };

            card.Controls.AddRange(new Control[] { lblProperty, lblDate, lblStatus, lblNotes, btnFeedback });
            return card;
        }

        private Color GetStatusColor(string status)
        {
            return status switch
            {
                "Confirmed" => Color.FromArgb(34, 197, 94),
                "Pending" => Color.FromArgb(251, 191, 36),
                "Completed" => Color.FromArgb(59, 130, 246),
                _ => clrTextGray
            };
        }

        private void BuildMyProfileTab()
        {
            pnlMyProfile = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(20) };

            var lblTitle = new Label
            {
                Text = "My Profile",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(0, 10),
                AutoSize = true
            };

            var pnlProfile = new Panel
            {
                Size = new Size(600, 400),
                BackColor = Color.White,
                Location = new Point(0, 50),
                Padding = new Padding(20)
            };

            pnlProfile.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, pnlProfile.Width - 1, pnlProfile.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var lblName = new Label
            {
                Text = $"Name: {_currentUser?.FullName ?? "N/A"}",
                Font = new Font("Segoe UI", 12F),
                ForeColor = clrTextDark,
                Location = new Point(20, 30),
                AutoSize = true
            };

            var lblEmail = new Label
            {
                Text = $"Email: {_currentUser?.Email ?? "N/A"}",
                Font = new Font("Segoe UI", 12F),
                ForeColor = clrTextDark,
                Location = new Point(20, 70),
                AutoSize = true
            };

            var lblPlan = new Label
            {
                Text = $"Current Plan: {(_currentUser?.IsPremium == true ? "Premium" : "Free User")}",
                Font = new Font("Segoe UI", 12F),
                ForeColor = clrTextDark,
                Location = new Point(20, 110),
                AutoSize = true
            };

            var btnUpgrade = new BunifuButton
            {
                Text = "Upgrade to Vendor ($299/yr)",
                Size = new Size(300, 50),
                Location = new Point(20, 160),
                BackColor1 = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpgrade.Click += (s, e) => MessageBox.Show("Upgrade feature coming soon!", "Upgrade", MessageBoxButtons.OK, MessageBoxIcon.Information);

            pnlProfile.Controls.AddRange(new Control[] { lblName, lblEmail, lblPlan, btnUpgrade });
            pnlMyProfile.Controls.Add(pnlProfile);
            pnlMyProfile.Controls.Add(lblTitle);
        }

        private void BuildAIToolsTab()
        {
            pnlAITools = new Panel { Dock = DockStyle.Fill, BackColor = clrBackground, Padding = new Padding(20) };

            // Title - Add first and dock to Top so it appears above the tools panel
            var lblTitle = new Label
            {
                Text = "AI Tools",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 10, 0, 0)
            };

            // AI Tools Grid - Dock to Fill so it takes remaining space below title
            var pnlTools = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Tool 1: Price Suggester
            pnlTools.Controls.Add(CreateAIToolCard(
                "AI Price Suggester",
                "Get AI-powered price suggestions for properties",
                IconChar.DollarSign,
                () => MessageBox.Show("AI Price Suggester feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 2: Property Analysis
            pnlTools.Controls.Add(CreateAIToolCard(
                "Property Analysis",
                "Analyze property trends and market insights",
                IconChar.ChartLine,
                () => MessageBox.Show("Property Analysis feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 3: Recommendations
            pnlTools.Controls.Add(CreateAIToolCard(
                "Smart Recommendations",
                "Get personalized property recommendations",
                IconChar.Lightbulb,
                () => MessageBox.Show("Smart Recommendations feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Tool 4: Market Trends
            pnlTools.Controls.Add(CreateAIToolCard(
                "Market Trends",
                "View real estate market trends and forecasts",
                IconChar.ChartBar,
                () => MessageBox.Show("Market Trends feature coming soon!", "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ));

            // Add title first, then tools panel - this ensures proper z-order
            pnlAITools.Controls.Add(lblTitle);
            pnlAITools.Controls.Add(pnlTools);
        }

        private Panel CreateAIToolCard(string title, string description, IconChar icon, Action onClick)
        {
            var card = new Panel
            {
                Size = new Size(380, 200),
                BackColor = Color.White,
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(229, 231, 235), 1))
                {
                    var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            var iconBox = new IconPictureBox
            {
                IconChar = icon,
                IconColor = clrPrimary,
                IconSize = 40,
                Size = new Size(60, 60),
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = clrTextDark,
                Location = new Point(20, 90),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10F),
                ForeColor = clrTextGray,
                Location = new Point(20, 120),
                Size = new Size(340, 50),
                AutoSize = false
            };

            card.Controls.AddRange(new Control[] { iconBox, lblTitle, lblDesc });

            card.Click += (s, e) => onClick();
            iconBox.Click += (s, e) => onClick();
            lblTitle.Click += (s, e) => onClick();
            lblDesc.Click += (s, e) => onClick();

            // Hover effect
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(249, 250, 251);
            };
            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            return card;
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
                    "Browse Properties" => "Browse Properties",
                    "My Wishlist" => "Wishlist",
                    "Scheduled Visits" => "Scheduled Visits",
                    "My Profile" => "My Profile",
                    "AI Tools" => "AI Tools",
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
                        // Update styling based on active state
                        lbl.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
                        lbl.ForeColor = isActive ? Color.White : Color.FromArgb(156, 163, 175);
                        ico.IconColor = isActive ? Color.White : Color.FromArgb(156, 163, 175);
                    }
                }

                _activeNavButton = _navButtons.ContainsKey(navKey) ? _navButtons[navKey] : null;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.HandleException(ex, "Update Active Nav Button", isCritical: false);
            }
        }

        // Expose color constants for Designer
        protected Color clrSidebar = Color.FromArgb(23, 41, 58);
        protected Color clrSidebarActive = Color.FromArgb(43, 107, 214);
        protected Color clrBackground = Color.FromArgb(246, 247, 249);
        protected Color clrPrimary = Color.FromArgb(22, 115, 217);
        protected Color clrTextDark = Color.FromArgb(17, 24, 39);
        protected Color clrTextGray = Color.FromArgb(107, 114, 128);
    }
}
