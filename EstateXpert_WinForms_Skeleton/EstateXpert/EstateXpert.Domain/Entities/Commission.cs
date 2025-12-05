using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities
{
    public class Commission
    {
        public int CommissionId { get; set; }
        public int PropertyId { get; set; }
        public int? VisitId { get; set; }
        public int? AgentId { get; set; }
        public decimal TotalDealAmount { get; set; }
        public decimal CompanyAmount { get; set; }
        public decimal AgentAmount { get; set; }
        public decimal VendorPayout { get; set; }
        public string Status { get; set; } = "Calculated";
        public DateTime? PaidAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }

        // Navigation properties
        public string? PropertyTitle { get; set; }
        public string? AgentName { get; set; }
        public string? VendorName { get; set; }
    }
}
