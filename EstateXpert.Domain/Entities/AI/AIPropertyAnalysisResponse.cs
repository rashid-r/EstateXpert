using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPropertyAnalysisResponse
    {
        public decimal MarketValue { get; set; }
        public decimal SuggestedPrice { get; set; }
        public string MarketTrend { get; set; } = string.Empty; // Rising, Stable, Declining
        public decimal PricePerSqFt { get; set; }
        public List<string> Strengths { get; set; } = new();
        public List<string> Improvements { get; set; } = new();
        public decimal ROI { get; set; }
        public int ComparableCount { get; set; }
    }
}
