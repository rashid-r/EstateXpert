using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class DataSeeder
    {
        private readonly string _connectionString;
        private readonly IUserService _userService;
        private readonly IPropertyService _propertyService;

        public DataSeeder(string connectionString, IUserService userService, IPropertyService propertyService)
        {
            _connectionString = connectionString;
            _userService = userService;
            _propertyService = propertyService;
        }

        /// <summary>
        /// Seeds the database with sample data including properties with images
        /// </summary>
        public async Task SeedAsync()
        {
            try
            {
                // Ensure images directory exists
                var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Properties");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }

                await SeedUsersAsync();
                await SeedPropertiesAsync();
                await SeedPropertyImagesAsync();
                await SeedVisitsAsync();
                await SeedCommissionsAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error seeding data: {ex.Message}", ex);
            }
        }

        private async Task SeedUsersAsync()
        {
            // Users are seeded via SQL script, but you can add C# seeding here if needed
            await Task.CompletedTask;
        }

        private async Task SeedPropertiesAsync()
        {
            // Properties are seeded via SQL script, but you can add C# seeding here if needed
            await Task.CompletedTask;
        }

        private async Task SeedPropertyImagesAsync()
        {
            // Download sample images from Unsplash or use local images
            var imageUrls = new Dictionary<string, string[]>
            {
                { "luxury-5-bedroom-villa-with-pool-1", new[] {
                    "https://images.unsplash.com/photo-1613977257363-707ba9348227?w=800",
                    "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800",
                    "https://images.unsplash.com/photo-1556912172-45b7abe8b7e1?w=800"
                }},
                { "modern-3br-apartment-downtown-2", new[] {
                    "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800",
                    "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800"
                }}
            };

            using var httpClient = new HttpClient();
            var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Properties");

            foreach (var propertySlug in imageUrls.Keys)
            {
                var propertyId = await GetPropertyIdBySlugAsync(propertySlug);
                if (propertyId == 0) continue;

                var imageIndex = 1;
                foreach (var imageUrl in imageUrls[propertySlug])
                {
                    try
                    {
                        var fileName = $"{propertySlug}-{imageIndex}.jpg";
                        var filePath = Path.Combine(imagesDir, fileName);

                        // Download image
                        var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                        await File.WriteAllBytesAsync(filePath, imageBytes);

                        // Save to database
                        await InsertPropertyImageAsync(propertyId, fileName, filePath, imageIndex == 1);
                        imageIndex++;
                    }
                    catch (Exception ex)
                    {
                        // Log error but continue
                        Console.WriteLine($"Error downloading image for {propertySlug}: {ex.Message}");
                    }
                }
            }
        }

        private async Task<int> GetPropertyIdBySlugAsync(string slug)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqlCommand(
                "SELECT PropertyId FROM dbo.mtbl_Property WHERE Slug = @Slug AND IsDeleted = 0",
                connection);
            command.Parameters.AddWithValue("@Slug", slug);
            var result = await command.ExecuteScalarAsync();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private async Task InsertPropertyImageAsync(int propertyId, string fileName, string filePath, bool isPrimary)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.tbl_PropertyMedia WHERE PropertyId = @PropertyId AND FileName = @FileName)
                INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
                VALUES (@PropertyId, @FileName, @FilePath, 'Image', @IsPrimary, 
                    (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.tbl_PropertyMedia WHERE PropertyId = @PropertyId))",
                connection);
            command.Parameters.AddWithValue("@PropertyId", propertyId);
            command.Parameters.AddWithValue("@FileName", fileName);
            command.Parameters.AddWithValue("@FilePath", filePath);
            command.Parameters.AddWithValue("@IsPrimary", isPrimary);
            await command.ExecuteNonQueryAsync();
        }

        private async Task SeedVisitsAsync()
        {
            // Visits are seeded via SQL script
            await Task.CompletedTask;
        }

        private async Task SeedCommissionsAsync()
        {
            // Commissions are seeded via SQL script
            await Task.CompletedTask;
        }
    }
}

