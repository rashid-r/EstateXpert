using Dapper;
using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Infrastructure.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly string _connectionString;

        public PropertyRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Property>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var properties = (await connection.QueryAsync<Property>(
                "EXEC sp_PropertyMaster @Flag = 'GETALL'")).ToList();

            // Load ImageUrl from PropertyMedia table for all properties in one query
            if (properties.Any())
            {
                var propertyIds = properties.Select(p => p.PropertyId).ToList();
                var images = await connection.QueryAsync<dynamic>(
                    @"SELECT PropertyId, FilePath 
                      FROM dbo.tbl_PropertyMedia 
                      WHERE PropertyId IN @PropertyIds 
                        AND IsDeleted = 0 
                        AND IsPrimary = 1
                      ORDER BY PropertyId, SortOrder, MediaId",
                    new { PropertyIds = propertyIds });

                // Create a dictionary for quick lookup
                var imageDict = images
                    .GroupBy(x => (int)x.PropertyId)
                    .ToDictionary(g => g.Key, g => (string)g.First().FilePath);

                // Assign ImageUrl to each property
                foreach (var prop in properties)
                {
                    if (imageDict.TryGetValue(prop.PropertyId, out var imageUrl))
                    {
                        prop.ImageUrl = imageUrl;
                    }
                }
            }

            return properties;
        }

        public async Task<Property?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<Property>(
                "EXEC sp_PropertyMaster @Flag = 'GETBYID', @PropertyId = @PropertyId",
                new { PropertyId = id });
            return result;
        }

        public async Task<int> AddAsync(Property property)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_PropertyMaster @Flag = 'INSERT', @VendorId = @VendorId, " +
                "@Title = @Title, @Description = @Description, @PropertyType = @PropertyType, " +
                "@Category = @Category, @Price = @Price, @Area = @Area, @City = @City, " +
                "@IsFeatured = @IsFeatured, @ActionBy = @CreatedBy",
                new
                {
                    property.VendorId,
                    property.Title,
                    property.Description,
                    property.PropertyType,
                    property.Category,
                    property.Price,
                    property.Area,
                    property.City,
                    property.IsFeatured,
                    property.CreatedBy
                });

            int propertyId = result?.NewPropertyId ?? 0;

            // Save image to PropertyMedia table if ImageUrl is provided
            if (propertyId > 0 && !string.IsNullOrEmpty(property.ImageUrl))
            {
                try
                {
                    string fileName = Path.GetFileName(property.ImageUrl);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = $"property-{propertyId}-image.jpg";
                    }

                    await connection.ExecuteAsync(
                        @"INSERT INTO dbo.tbl_PropertyMedia 
                          (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
                          VALUES (@PropertyId, @FileName, @FilePath, 'Image', 1, 1)",
                        new
                        {
                            PropertyId = propertyId,
                            FileName = fileName,
                            FilePath = property.ImageUrl,
                            MediaType = "Image"
                        });
                }
                catch
                {
                    // If image save fails, property is still created - just log and continue
                    // Image can be added later via edit
                }
            }

            return propertyId;
        }

        public async Task UpdateAsync(Property property)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_PropertyMaster @Flag = 'UPDATE', @PropertyId = @PropertyId, " +
                "@Title = @Title, @Description = @Description, @Price = @Price, " +
                "@Area = @Area, @City = @City, @Status = @Status, @IsFeatured = @IsFeatured, " +
                "@ActionBy = @UpdatedBy",
                new
                {
                    property.PropertyId,
                    property.Title,
                    property.Description,
                    property.Price,
                    property.Area,
                    property.City,
                    property.Status,
                    property.IsFeatured,
                    property.UpdatedBy
                });
        }

        public async Task DeleteAsync(int id, int actionBy)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_PropertyMaster @Flag = 'DELETE', @PropertyId = @PropertyId, @ActionBy = @ActionBy",
                new { PropertyId = id, ActionBy = actionBy });
        }

        public async Task<IEnumerable<Property>> SearchAsync(string city, string propertyType,
            decimal? minPrice, decimal? maxPrice, string category)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT p.*, u.FullName AS VendorName 
            FROM mtbl_Property p
            JOIN mtbl_User u ON p.VendorId = u.UserId
            WHERE p.IsDeleted = 0 
            AND (@City IS NULL OR p.City LIKE '%' + @City + '%')
            AND (@PropertyType IS NULL OR p.PropertyType = @PropertyType)
            AND (@Category IS NULL OR p.Category = @Category)
            AND (@MinPrice IS NULL OR p.Price >= @MinPrice)
            AND (@MaxPrice IS NULL OR p.Price <= @MaxPrice)
            ORDER BY p.CreatedAt DESC";

            return await connection.QueryAsync<Property>(sql, new
            {
                City = city,
                PropertyType = propertyType,
                Category = category,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            });
        }
    }
}
