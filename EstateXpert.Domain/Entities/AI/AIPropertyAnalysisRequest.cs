using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPropertyAnalysisRequest
    {
        public string PropertyType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Area { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int? BuildYear { get; set; }
        public string Condition { get; set; } = "Good";
    }
}
