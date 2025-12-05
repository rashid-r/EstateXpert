using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities
{
    public class Visit
    {
        public int VisitId { get; set; }
        public int PropertyId { get; set; }
        public int? BuyerId { get; set; }
        public string? BuyerName { get; set; }
        public string? BuyerPhone { get; set; }
        public int? AgentId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string Status { get; set; } = "Requested";
        public string? Feedback { get; set; }
        public byte? Rating { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public string? PropertyTitle { get; set; }
        public string? BuyerFullName { get; set; }
        public string? AgentName { get; set; }
    }
}
