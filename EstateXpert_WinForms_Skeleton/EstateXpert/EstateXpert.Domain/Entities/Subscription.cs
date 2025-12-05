using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities
{
    public class Subscription
    {
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }
        public string Plans { get; set; } = string.Empty; // Monthly, Yearly
        public decimal Amount { get; set; }
        public DateTime ActivatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int ActivatedBy { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation properties
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }
    }
}
