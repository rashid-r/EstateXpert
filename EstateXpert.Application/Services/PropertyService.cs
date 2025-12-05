using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;

        public PropertyService(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<int> CreatePropertyAsync(Property property)
        {
            // Validate business rules
            if (property.Price <= 0)
                throw new ArgumentException("Price must be greater than 0");

            if (property.Area <= 0)
                throw new ArgumentException("Area must be greater than 0");

            if (string.IsNullOrEmpty(property.Title))
                throw new ArgumentException("Title is required");

            return await _propertyRepository.AddAsync(property);
        }

        public async Task<IEnumerable<Property>> GetAllPropertiesAsync()
        {
            return await _propertyRepository.GetAllAsync();
        }

        public async Task<Property?> GetPropertyByIdAsync(int id)
        {
            return await _propertyRepository.GetByIdAsync(id);
        }

        public async Task UpdatePropertyAsync(Property property)
        {
            await _propertyRepository.UpdateAsync(property);
        }

        public async Task DeletePropertyAsync(int id, int actionBy)
        {
            await _propertyRepository.DeleteAsync(id, actionBy);
        }

        public async Task<IEnumerable<Property>> SearchPropertiesAsync(string city, string propertyType,
            decimal? minPrice, decimal? maxPrice, string category)
        {
            return await _propertyRepository.SearchAsync(city, propertyType, minPrice, maxPrice, category);
        }
    }
}
