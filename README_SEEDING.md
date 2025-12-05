# Database Seeding Guide

This guide explains how to seed your EstateXpert database with sample data including property images.

## Quick Start

### Option 1: SQL Script (Recommended)

1. **Run the SQL seed script:**
   ```sql
   -- Execute SeedData.sql in SQL Server Management Studio or Azure Data Studio
   ```

2. **The script includes:**
   - Sample users (vendors, agents, regular users)
   - 10 sample properties with descriptions
   - Property images (using Unsplash placeholder URLs)
   - Sample visits and commissions

3. **Default credentials:**
   - All users have password: `123` (SHA256 hash)
   - Admin: `admin@estatexpert.com`
   - Vendors: `vendor1@estatexpert.com`, `vendor2@estatexpert.com`, etc.
   - Agents: `agent1@estatexpert.com`, `agent2@estatexpert.com`, etc.
   - Users: `user1@estatexpert.com`, `user2@estatexpert.com`, etc.

### Option 2: C# Seeding Service

If you want to download actual images to your local file system:

1. **Add the seeder to your Program.cs:**
   ```csharp
   // After service registration
   var seeder = new DataSeeder(connectionString, 
       serviceProvider.GetRequiredService<IUserService>(),
       serviceProvider.GetRequiredService<IPropertyService>());
   await seeder.SeedAsync();
   ```

2. **Images will be downloaded to:**
   ```
   bin/Debug/net8.0-windows/Images/Properties/
   ```

## Image Storage Options

### Option A: Use Online Image URLs (Current Setup)

The seed script uses Unsplash image URLs. These work immediately but require internet connection.

**Pros:**
- No local storage needed
- Works immediately
- No file management

**Cons:**
- Requires internet
- Images may change or become unavailable

### Option B: Download Images Locally

Use the `DataSeeder` class to download images to your local file system.

**Pros:**
- Works offline
- Full control over images
- Better performance

**Cons:**
- Requires disk space
- Need to manage image files

### Option C: Use Your Own Images

1. Place your images in: `EstateXpert/Images/Properties/`
2. Update the seed script with your image paths:
   ```sql
   INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
   VALUES (@PropertyId, 'my-image.jpg', 'Images/Properties/my-image.jpg', 'Image', 1, 1);
   ```

## Sample Data Included

### Users
- **3 Vendors** - Property owners/sellers
- **3 Agents** - Real estate agents
- **3 Regular Users** - Buyers/renters
- **1 Admin** - System administrator

### Properties
- Luxury Villa (Los Angeles) - $2,500,000
- Downtown Apartment (New York) - $3,500/month
- Office Space (San Francisco) - $8,500/month
- Townhouse (Seattle) - $485,000
- Commercial Space (Chicago) - $12,000/month
- Land Plot (Austin) - $180,000
- Waterfront Condo (Miami) - $750,000
- Victorian Home (Boston) - $620,000
- Studio Apartment (Portland) - $1,800/month
- Penthouse Suite (New York) - $3,200,000

### Images
Each property has 1-4 images stored in `tbl_PropertyMedia` table.

## Customizing Seed Data

### Adding More Properties

Edit `SeedData.sql` and add more INSERT statements:

```sql
INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
VALUES (@Vendor1, 'Your Property Title', 'your-property-slug',
        'Property description here...',
        'Apartment', 'Sale', 500000.00, 1500.00, 'Your City', 'Published', 1, @Vendor1);
```

### Adding More Images

```sql
DECLARE @YourPropertyId INT = (SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = 'your-property-slug');

INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
VALUES 
    (@YourPropertyId, 'image1.jpg', 'https://your-image-url.com/image1.jpg', 'Image', 1, 1),
    (@YourPropertyId, 'image2.jpg', 'https://your-image-url.com/image2.jpg', 'Image', 0, 2);
```

## Troubleshooting

### Images Not Showing

1. **Check image URLs** - Ensure Unsplash URLs are accessible
2. **Check file paths** - If using local images, verify paths are correct
3. **Check MediaType** - Should be 'Image' (case-sensitive)
4. **Check IsPrimary** - At least one image per property should have IsPrimary = 1

### Seed Script Errors

1. **Foreign key violations** - Ensure users are created before properties
2. **Duplicate slugs** - Each property slug must be unique
3. **Password hash** - Default password is '123' with SHA256 hash

## Next Steps

After seeding:
1. Log in with any seeded account
2. Browse properties in PropertySearchForm
3. View property details with images
4. Test visit scheduling
5. Test commission calculations

## Notes

- All seeded data uses the same password hash for simplicity
- In production, use proper password hashing per user
- Image URLs in the seed script are placeholders - replace with your own
- Consider using Azure Blob Storage or AWS S3 for production image storage
































