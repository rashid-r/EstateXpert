using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IVisitService
    {
        Task<IEnumerable<Visit>> GetAllVisitsAsync();
        Task<Visit?> GetVisitByIdAsync(int id);
        Task<int> ScheduleVisitAsync(Visit visit);
        Task UpdateVisitAsync(Visit visit);
        Task CancelVisitAsync(int visitId, int actionBy);
        Task<IEnumerable<Visit>> GetVisitsByAgentAsync(int agentId);
        Task<IEnumerable<Visit>> GetVisitsByPropertyAsync(int propertyId);
    }
}
