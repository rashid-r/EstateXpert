using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIRecommendationRequest
    {
        public int UserId { get; set; }
        public List<string> SearchHistory { get; set; } = new();
        public decimal? BudgetMin { get; set; }
        public decimal? BudgetMax { get; set; }
        public string PreferredLocation { get; set; } = string.Empty;
        public List<string> PreferredAmenities { get; set; } = new();
        public int Limit { get; set; } = 10;
    }
}
