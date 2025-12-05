using EstateXpert.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IFeedbackService
    {
        // Property Feedback
        Task<IEnumerable<PropertyFeedback>> GetPropertyFeedbacksAsync(int propertyId);
        Task<int> AddPropertyFeedbackAsync(PropertyFeedback feedback);
        Task UpdatePropertyFeedbackAsync(PropertyFeedback feedback);
        Task DeletePropertyFeedbackAsync(int feedbackId);

        // Agent Feedback
        Task<IEnumerable<AgentFeedback>> GetAgentFeedbacksAsync(int agentId);
        Task<int> AddAgentFeedbackAsync(AgentFeedback feedback);
        Task UpdateAgentFeedbackAsync(AgentFeedback feedback);
        Task DeleteAgentFeedbackAsync(int feedbackId);
    }
}

