using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPriceSuggestionResponse
    {
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal RecommendedPrice { get; set; }
        public string PricingStrategy { get; set; } = string.Empty;
        public List<PriceFactor> Factors { get; set; } = new();
        public MarketAnalysis MarketAnalysis { get; set; } = new();
    }
}
