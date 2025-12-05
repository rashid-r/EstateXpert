using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIRecommendationResponse
    {
        public List<AIRecommendedProperty> Recommendations { get; set; } = new();
        public string MatchReason { get; set; } = string.Empty;
        public decimal MatchScore { get; set; }
    }
}
