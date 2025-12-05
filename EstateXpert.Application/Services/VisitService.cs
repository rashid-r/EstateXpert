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
    public class VisitService : IVisitService
    {
        private readonly IVisitRepository _visitRepository;

        public VisitService(IVisitRepository visitRepository)
        {
            _visitRepository = visitRepository;
        }

        public async Task<int> ScheduleVisitAsync(Visit visit)
        {
            // Validate visit scheduling
            if (visit.ScheduledDate <= DateTime.Now)
                throw new ArgumentException("Scheduled date must be in the future");

            if (string.IsNullOrEmpty(visit.BuyerName) && visit.BuyerId == null)
                throw new ArgumentException("Either BuyerId or BuyerName is required");

            return await _visitRepository.AddAsync(visit);
        }

        public async Task UpdateVisitAsync(Visit visit)
        {
            await _visitRepository.UpdateAsync(visit);
        }

        public async Task CancelVisitAsync(int visitId, int actionBy)
        {
            await _visitRepository.DeleteAsync(visitId, actionBy);
        }

        public async Task<IEnumerable<Visit>> GetAllVisitsAsync()
        {
            return await _visitRepository.GetAllAsync();
        }

        public async Task<Visit?> GetVisitByIdAsync(int id)
        {
            return await _visitRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Visit>> GetVisitsByAgentAsync(int agentId)
        {
            return await _visitRepository.GetByAgentAsync(agentId);
        }

        public async Task<IEnumerable<Visit>> GetVisitsByPropertyAsync(int propertyId)
        {
            return await _visitRepository.GetByPropertyAsync(propertyId);
        }
    }
}
