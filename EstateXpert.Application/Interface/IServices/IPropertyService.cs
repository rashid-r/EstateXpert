using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IPropertyService
    {
        Task<IEnumerable<Property>> GetAllPropertiesAsync();
        Task<Property?> GetPropertyByIdAsync(int id);
        Task<int> CreatePropertyAsync(Property property);
        Task UpdatePropertyAsync(Property property);
        Task DeletePropertyAsync(int id, int actionBy);
        Task<IEnumerable<Property>> SearchPropertiesAsync(string city, string propertyType,
            decimal? minPrice, decimal? maxPrice, string category);
    }
}
