using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class MarketAnalysis
    {
        public string Trend { get; set; } = string.Empty;
        public decimal AveragePricePerSqFt { get; set; }
        public int DaysOnMarket { get; set; }
        public decimal PricePremium { get; set; }
    }
}
