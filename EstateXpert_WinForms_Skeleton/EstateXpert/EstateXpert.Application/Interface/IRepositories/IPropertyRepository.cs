using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IRepositories
{
    public interface IPropertyRepository
    {
        Task<IEnumerable<Property>> SearchAsync(string city, string propertyType,
            decimal? minPrice, decimal? maxPrice, string category);
        Task DeleteAsync(int id, int actionBy);
        Task UpdateAsync(Property property);
        Task<int> AddAsync(Property property);
        Task<Property?> GetByIdAsync(int id);
        Task<IEnumerable<Property>> GetAllAsync();
    }
}
