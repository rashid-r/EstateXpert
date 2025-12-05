using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IRepositories
{
    public interface IVisitRepository
    {
        Task<IEnumerable<Visit>> GetAllAsync();
        Task<Visit?> GetByIdAsync(int id);
        Task<int> AddAsync(Visit visit);
        Task UpdateAsync(Visit visit);
        Task DeleteAsync(int id, int actionBy);
        Task<IEnumerable<Visit>> GetByAgentAsync(int agentId);
        Task<IEnumerable<Visit>> GetByPropertyAsync(int propertyId);
    }
}
