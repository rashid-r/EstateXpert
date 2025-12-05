using EstateXpert.Domain.Entities.AI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IAIService
    {
        Task<AIPropertyDescriptionResponse> GeneratePropertyDescriptionAsync(AIPropertyDescriptionRequest request);
        Task<AIPropertyAnalysisResponse> AnalyzePropertyAsync(AIPropertyAnalysisRequest request);
        Task<AIRecommendationResponse> GetPropertyRecommendationsAsync(AIRecommendationRequest request);
        Task<AIPriceSuggestionResponse> SuggestPropertyPriceAsync(AIPriceSuggestionRequest request);
        Task<bool> IsAIFeatureAvailableAsync(int userId);
    }
}
