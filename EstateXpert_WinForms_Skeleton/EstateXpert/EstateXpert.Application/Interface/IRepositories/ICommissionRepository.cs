using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IRepositories
{
    public interface ICommissionRepository
    {
        Task<int> CalculateCommissionAsync(Commission commission);
        Task<IEnumerable<Commission>> GetAllAsync();
        Task<Commission?> GetByIdAsync(int id);
        Task UpdateAsync(Commission commission);
        Task<IEnumerable<Commission>> GetByAgentAsync(int agentId);
        Task<IEnumerable<Commission>> GetPendingCommissionsAsync();
        Task<int> AddAsync(Commission entity);
        Task DeleteAsync(int id, int actionBy);
    }
}
