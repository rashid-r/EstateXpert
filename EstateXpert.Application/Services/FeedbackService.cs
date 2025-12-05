using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class FeedbackService : IFeedbackService
    {
        // TODO: Inject repositories when created
        private readonly List<PropertyFeedback> _propertyFeedbacks = new();
        private readonly List<AgentFeedback> _agentFeedbacks = new();

        // Property Feedback
        public async Task<IEnumerable<PropertyFeedback>> GetPropertyFeedbacksAsync(int propertyId)
        {
            await Task.Delay(1);
            return _propertyFeedbacks.Where(f => f.PropertyId == propertyId && !f.IsDeleted).ToList();
        }

        public async Task<int> AddPropertyFeedbackAsync(PropertyFeedback feedback)
        {
            await Task.Delay(1);
            feedback.FeedbackId = _propertyFeedbacks.Count + 1;
            feedback.CreatedAt = System.DateTime.Now;
            _propertyFeedbacks.Add(feedback);
            return feedback.FeedbackId;
        }

        public async Task UpdatePropertyFeedbackAsync(PropertyFeedback feedback)
        {
            await Task.Delay(1);
            var existing = _propertyFeedbacks.FirstOrDefault(f => f.FeedbackId == feedback.FeedbackId);
            if (existing != null)
            {
                existing.Comment = feedback.Comment;
                existing.Rating = feedback.Rating;
            }
        }

        public async Task DeletePropertyFeedbackAsync(int feedbackId)
        {
            await Task.Delay(1);
            var feedback = _propertyFeedbacks.FirstOrDefault(f => f.FeedbackId == feedbackId);
            if (feedback != null)
                feedback.IsDeleted = true;
        }

        // Agent Feedback
        public async Task<IEnumerable<AgentFeedback>> GetAgentFeedbacksAsync(int agentId)
        {
            await Task.Delay(1);
            return _agentFeedbacks.Where(f => f.AgentId == agentId && !f.IsDeleted).ToList();
        }

        public async Task<int> AddAgentFeedbackAsync(AgentFeedback feedback)
        {
            await Task.Delay(1);
            feedback.FeedbackId = _agentFeedbacks.Count + 1;
            feedback.CreatedAt = System.DateTime.Now;
            _agentFeedbacks.Add(feedback);
            return feedback.FeedbackId;
        }

        public async Task UpdateAgentFeedbackAsync(AgentFeedback feedback)
        {
            await Task.Delay(1);
            var existing = _agentFeedbacks.FirstOrDefault(f => f.FeedbackId == feedback.FeedbackId);
            if (existing != null)
            {
                existing.Comment = feedback.Comment;
                existing.Rating = feedback.Rating;
            }
        }

        public async Task DeleteAgentFeedbackAsync(int feedbackId)
        {
            await Task.Delay(1);
            var feedback = _agentFeedbacks.FirstOrDefault(f => f.FeedbackId == feedbackId);
            if (feedback != null)
                feedback.IsDeleted = true;
        }
    }
}

