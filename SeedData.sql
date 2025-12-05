USE EstateXpert;
GO

-- Create sequence if it doesn't exist (for slug generation)
IF NOT EXISTS (SELECT * FROM sys.sequences WHERE name = 'seq_PropertyId')
    CREATE SEQUENCE seq_PropertyId START WITH 1 INCREMENT BY 1;
GO

-- Clear existing data (optional - comment out if you want to keep existing data)
-- DELETE FROM dbo.tbl_PropertyMedia;
-- DELETE FROM dbo.tbl_Visit;
-- DELETE FROM dbo.tbl_Commission;
-- DELETE FROM dbo.mtbl_Property;
-- DELETE FROM dbo.mtbl_Agent;
-- DELETE FROM dbo.mtbl_Vendor;
-- DELETE FROM dbo.mtbl_User WHERE Email != 'admin@estatexpert.com';

-- ============================================
-- SEED USERS
-- ============================================

-- Vendors
INSERT INTO dbo.mtbl_User (Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium)
VALUES 
    ('vendor1@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Premium Realty Group', '9811111111', 'Vendor', 1, 1),
    ('vendor2@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Luxury Homes Inc', '9822222222', 'Vendor', 1, 0),
    ('vendor3@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'City Properties Ltd', '9833333333', 'Vendor', 1, 1);

-- Vendor Details
INSERT INTO dbo.mtbl_Vendor (VendorId, CompanyName, GSTIN, KYCStatus)
SELECT UserId, FullName, 'GST' + CAST(UserId AS VARCHAR), 'Approved'
FROM dbo.mtbl_User WHERE Role = 'Vendor' AND Email LIKE 'vendor%@estatexpert.com';

-- Agents
INSERT INTO dbo.mtbl_User (Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium)
VALUES 
    ('agent1@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'John Smith', '9844444444', 'Agent', 1, 1),
    ('agent2@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Sarah Johnson', '9855555555', 'Agent', 1, 0),
    ('agent3@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Michael Brown', '9866666666', 'Agent', 1, 1);

-- Agent Details
INSERT INTO dbo.mtbl_Agent (AgentId, EmployeeCode, Branch, CommissionPercent)
SELECT UserId, 'EMP' + RIGHT('000' + CAST(UserId AS VARCHAR), 3), 'Main Branch', 50.00
FROM dbo.mtbl_User WHERE Role = 'Agent' AND Email LIKE 'agent%@estatexpert.com';

-- Regular Users
INSERT INTO dbo.mtbl_User (Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium)
VALUES 
    ('user1@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Alice Williams', '9877777777', 'User', 1, 0),
    ('user2@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Robert Davis', '9888888888', 'User', 1, 1),
    ('user3@estatexpert.com', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'Emily Wilson', '9899999999', 'User', 1, 0);

GO

-- ============================================
-- SEED PROPERTIES
-- ============================================

DECLARE @Vendor1 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'vendor1@estatexpert.com');
DECLARE @Vendor2 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'vendor2@estatexpert.com');
DECLARE @Vendor3 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'vendor3@estatexpert.com');

-- Luxury Villa
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor1, 'Luxury 5-Bedroom Villa with Pool', 'luxury-5-bedroom-villa-with-pool-1',
        'Stunning modern villa featuring 5 spacious bedrooms, 4 bathrooms, private swimming pool, landscaped gardens, and panoramic city views. Located in the prestigious Hillside district.',
        'Villa', 'Sale', 2500000.00, 4500.00, 'Los Angeles', 'Published', 1, @Vendor1);

-- Downtown Apartment
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor1, 'Modern 3BR Apartment Downtown', 'modern-3br-apartment-downtown-2',
        'Beautifully renovated 3-bedroom apartment in the heart of downtown. Features include hardwood floors, updated kitchen, balcony with city views, and parking space.',
        'Apartment', 'Rent', 3500.00, 1200.00, 'New York', 'Published', 1, @Vendor1);

-- Office Space
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor2, 'Premium Office Space - Business District', 'premium-office-space-business-district-3',
        'Prime office space in the central business district. 2000 sq.ft of modern office space with conference rooms, reception area, and high-speed internet included.',
        'Office', 'Rent', 8500.00, 2000.00, 'San Francisco', 'Published', 0, @Vendor2);

-- Townhouse
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor2, 'Cozy 2-Story Townhouse', 'cozy-2-story-townhouse-4',
        'Charming 2-story townhouse with 3 bedrooms, 2.5 bathrooms, attached garage, and private backyard. Perfect for families seeking a quiet neighborhood.',
        'Townhouse', 'Sale', 485000.00, 1800.00, 'Seattle', 'Published', 0, @Vendor2);

-- Commercial Property
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor3, 'Retail Space - High Traffic Location', 'retail-space-high-traffic-location-5',
        'Prime retail space in a high-traffic shopping area. Ideal for restaurants, cafes, or retail stores. Includes storage area and customer parking.',
        'Commercial', 'Rent', 12000.00, 2500.00, 'Chicago', 'Published', 1, @Vendor3);

-- Land Plot
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor3, 'Residential Land Plot - 0.5 Acres', 'residential-land-plot-05-acres-6',
        'Beautiful residential land plot ready for development. Zoned for single-family homes. Utilities available at the street. Great investment opportunity.',
        'Land', 'Sale', 180000.00, 21780.00, 'Austin', 'Published', 0, @Vendor3);

-- More Properties
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES 
    (@Vendor1, 'Waterfront Condo with Marina View', 'waterfront-condo-marina-view-7',
     'Luxury waterfront condominium with stunning marina views. 2 bedrooms, 2 bathrooms, modern kitchen, and private balcony. Access to marina facilities.',
     'Apartment', 'Sale', 750000.00, 1500.00, 'Miami', 'Published', 1, @Vendor1),
    
    (@Vendor2, 'Historic Victorian Home', 'historic-victorian-home-8',
     'Beautifully restored Victorian home with original character. 4 bedrooms, 3 bathrooms, wrap-around porch, and period details throughout.',
     'Villa', 'Sale', 620000.00, 3200.00, 'Boston', 'Published', 0, @Vendor2),
    
    (@Vendor3, 'Modern Studio Apartment', 'modern-studio-apartment-9',
     'Contemporary studio apartment perfect for professionals. Open floor plan, modern appliances, in-unit laundry, and access to building amenities.',
     'Apartment', 'Rent', 1800.00, 600.00, 'Portland', 'Published', 0, @Vendor3),
    
    (@Vendor1, 'Luxury Penthouse Suite', 'luxury-penthouse-suite-10',
     'Exclusive penthouse suite on the 25th floor. 4 bedrooms, 3 bathrooms, private terrace, panoramic city views, and concierge service.',
     'Apartment', 'Sale', 3200000.00, 3800.00, 'New York', 'Published', 1, @Vendor1);

GO

-- ============================================
-- SEED PROPERTY IMAGES
-- ============================================

-- Note: These use placeholder image URLs. In production, replace with actual image paths.
-- You can use Unsplash, Pexels, or your own image hosting service.

DECLARE @Prop1 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'luxury-5-bedroom-villa-with-pool-1');
DECLARE @Prop2 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'modern-3br-apartment-downtown-2');
DECLARE @Prop3 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'premium-office-space-business-district-3');
DECLARE @Prop4 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'cozy-2-story-townhouse-4');
DECLARE @Prop5 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'retail-space-high-traffic-location-5');
DECLARE @Prop6 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'residential-land-plot-05-acres-6');
DECLARE @Prop7 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'waterfront-condo-marina-view-7');
DECLARE @Prop8 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'historic-victorian-home-8');
DECLARE @Prop9 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'modern-studio-apartment-9');
DECLARE @Prop10 INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'luxury-penthouse-suite-10');

-- Property 1 Images (Luxury Villa)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop1, 'villa-exterior.jpg', 'https://images.unsplash.com/photo-1613977257363-707ba9348227?w=800', 'Image', 1, 1),
    (@Prop1, 'villa-living-room.jpg', 'https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800', 'Image', 0, 2),
    (@Prop1, 'villa-kitchen.jpg', 'https://images.unsplash.com/photo-1556912172-45b7abe8b7e1?w=800', 'Image', 0, 3),
    (@Prop1, 'villa-pool.jpg', 'https://images.unsplash.com/photo-1544551763-46a013bb70d5?w=800', 'Image', 0, 4);

-- Property 2 Images (Downtown Apartment)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop2, 'apartment-living.jpg', 'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800', 'Image', 1, 1),
    (@Prop2, 'apartment-bedroom.jpg', 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800', 'Image', 0, 2),
    (@Prop2, 'apartment-kitchen.jpg', 'https://images.unsplash.com/photo-1556911220-bff31c812dba?w=800', 'Image', 0, 3);

-- Property 3 Images (Office Space)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop3, 'office-main.jpg', 'https://images.unsplash.com/photo-1497366216548-37526070297c?w=800', 'Image', 1, 1),
    (@Prop3, 'office-conference.jpg', 'https://images.unsplash.com/photo-1497366754035-f200968a6e72?w=800', 'Image', 0, 2);

-- Property 4 Images (Townhouse)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop4, 'townhouse-exterior.jpg', 'https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800', 'Image', 1, 1),
    (@Prop4, 'townhouse-interior.jpg', 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800', 'Image', 0, 2);

-- Property 5 Images (Commercial)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop5, 'retail-space.jpg', 'https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=800', 'Image', 1, 1);

-- Property 6 Images (Land)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop6, 'land-plot.jpg', 'https://images.unsplash.com/photo-1500382017468-9049fed747ef?w=800', 'Image', 1, 1);

-- Property 7 Images (Waterfront Condo)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop7, 'condo-exterior.jpg', 'https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800', 'Image', 1, 1),
    (@Prop7, 'condo-view.jpg', 'https://images.unsplash.com/photo-1512918728675-ed5a9ecdebfd?w=800', 'Image', 0, 2);

-- Property 8 Images (Victorian Home)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop8, 'victorian-exterior.jpg', 'https://images.unsplash.com/photo-1568605114967-8130f3a36994?w=800', 'Image', 1, 1),
    (@Prop8, 'victorian-interior.jpg', 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800', 'Image', 0, 2);

-- Property 9 Images (Studio)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop9, 'studio-main.jpg', 'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800', 'Image', 1, 1);

-- Property 10 Images (Penthouse)
INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@Prop10, 'penthouse-view.jpg', 'https://images.unsplash.com/photo-1512918728675-ed5a9ecdebfd?w=800', 'Image', 1, 1),
    (@Prop10, 'penthouse-living.jpg', 'https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800', 'Image', 0, 2),
    (@Prop10, 'penthouse-terrace.jpg', 'https://images.unsplash.com/photo-1544551763-46a013bb70d5?w=800', 'Image', 0, 3);

GO

-- ============================================
-- SEED VISITS
-- ============================================

DECLARE @Agent1 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'agent1@estatexpert.com');
DECLARE @Agent2 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'agent2@estatexpert.com');
DECLARE @User1 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'user1@estatexpert.com');
DECLARE @User2 INT = (SELECT UserId FROM dbo.mtbl_User WHERE Email = 'user2@estatexpert.com');

INSERT INTO dbo.tbl_Visit (PropertyId, BuyerId, BuyerName, BuyerPhone, AgentId, ScheduledDate, Status, Feedback, Rating)
VALUES 
    (@Prop1, @User1, 'Alice Williams', '9877777777', @Agent1, DATEADD(day, 2, GETDATE()), 'Scheduled', NULL, NULL),
    (@Prop2, @User2, 'Robert Davis', '9888888888', @Agent2, DATEADD(day, 5, GETDATE()), 'Scheduled', NULL, NULL),
    (@Prop1, NULL, 'John Buyer', '9812345678', @Agent1, DATEADD(day, -5, GETDATE()), 'Completed', 'Beautiful property, very spacious!', 5),
    (@Prop3, @User1, 'Alice Williams', '9877777777', @Agent1, DATEADD(day, 7, GETDATE()), 'Requested', NULL, NULL);

GO

-- ============================================
-- SEED COMMISSIONS
-- ============================================

DECLARE @Visit1 INT = (SELECT VisitId FROM dbo.tbl_Visit WHERE Status = 'Completed' AND PropertyId = @Prop1);

INSERT INTO dbo.tbl_Commission (PropertyId, VisitId, AgentId, TotalDealAmount, CompanyAmount, AgentAmount, VendorPayout, Status, CreatedBy)
VALUES 
    (@Prop1, @Visit1, @Agent1, 2500000.00, 125000.00, 125000.00, 2250000.00, 'Calculated', 1),
    (@Prop2, NULL, @Agent2, 3500.00, 175.00, 175.00, 3150.00, 'Paid', 1);

GO

PRINT 'Seed data inserted successfully!';
PRINT 'Default password for all users: 123 (SHA256 hash)';
PRINT 'You can now log in with any of the seeded user accounts.';

