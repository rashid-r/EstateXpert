using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities.AI
{
    public class AIPropertyDescriptionRequest
    {
        public string PropertyType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Area { get; set; }
        public List<string> Amenities { get; set; } = new();
        public string? AdditionalContext { get; set; }
        public string Style { get; set; } = "Professional"; 
    }
}
