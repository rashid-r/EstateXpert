using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities
{
    public class Property
    {
        public int PropertyId { get; set; }
        public int VendorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Sale/Rent
        public decimal Price { get; set; }
        public decimal Area { get; set; }
        public string City { get; set; } = string.Empty;
        public string Status { get; set; } = "Draft";
        public bool IsFeatured { get; set; }
        public decimal? FinalDealAmount { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        // Navigation properties
        public string VendorName { get; set; } = string.Empty;
        public string ImageUrl { get; set; }
    }
}
