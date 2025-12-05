using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPriceSuggestionRequest
    {
        public string PropertyType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public string Condition { get; set; } = "Good";
        public List<string> Amenities { get; set; } = new();
        public int? BuildYear { get; set; }
    }
}
