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
    public class CommissionService : ICommissionService
    {
        private readonly ICommissionRepository _commissionRepository;

        public CommissionService(ICommissionRepository commissionRepository)
        {
            _commissionRepository = commissionRepository;
        }

        public async Task<int> CalculateCommissionAsync(Commission commission)
        {
            // Validate commission calculation
            if (commission.TotalDealAmount <= 0)
                throw new ArgumentException("Total deal amount must be greater than 0");

            if (commission.PropertyId <= 0)
                throw new ArgumentException("Valid PropertyId is required");

            return await _commissionRepository.CalculateCommissionAsync(commission);
        }

        public async Task UpdateCommissionAsync(Commission commission)
        {
            await _commissionRepository.UpdateAsync(commission);
        }

        public async Task MarkAsPaidAsync(int commissionId, int actionBy)
        {
            var commission = await _commissionRepository.GetByIdAsync(commissionId);
            if (commission != null)
            {
                commission.Status = "Paid";
                commission.PaidAt = DateTime.Now;
                await _commissionRepository.UpdateAsync(commission);
            }
        }

        public async Task<IEnumerable<Commission>> GetAllCommissionsAsync()
        {
            return await _commissionRepository.GetAllAsync();
        }

        public async Task<Commission?> GetCommissionByIdAsync(int id)
        {
            return await _commissionRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Commission>> GetCommissionsByAgentAsync(int agentId)
        {
            return await _commissionRepository.GetByAgentAsync(agentId);
        }

        public async Task<IEnumerable<Commission>> GetPendingCommissionsAsync()
        {
            return await _commissionRepository.GetPendingCommissionsAsync();
        }
    }
}
