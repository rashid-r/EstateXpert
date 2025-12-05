using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface ICommissionService
    {
        Task<IEnumerable<Commission>> GetAllCommissionsAsync();
        Task<Commission?> GetCommissionByIdAsync(int id);
        Task<int> CalculateCommissionAsync(Commission commission);
        Task UpdateCommissionAsync(Commission commission);
        Task MarkAsPaidAsync(int commissionId, int actionBy);
        Task<IEnumerable<Commission>> GetCommissionsByAgentAsync(int agentId);
        Task<IEnumerable<Commission>> GetPendingCommissionsAsync();
    }
}
