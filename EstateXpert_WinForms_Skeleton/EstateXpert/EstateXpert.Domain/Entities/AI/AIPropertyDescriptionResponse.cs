using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPropertyDescriptionResponse
    {
        public string GeneratedDescription { get; set; } = string.Empty;
        public string[] KeyFeatures { get; set; } = Array.Empty<string>();
        public string[] MarketingPoints { get; set; } = Array.Empty<string>();
        public int TokensUsed { get; set; }
        public decimal Cost { get; set; }
    }
}
