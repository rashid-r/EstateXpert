using System;

namespace EstateXpert.Domain.Entities
{
    public class PropertyFeedback
    {
        public int FeedbackId { get; set; }
        public int PropertyId { get; set; }
        public int UserId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public byte Rating { get; set; } // 1-5
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }

        // Navigation properties
        public string? UserFullName { get; set; }
        public string? PropertyTitle { get; set; }
    }
}

