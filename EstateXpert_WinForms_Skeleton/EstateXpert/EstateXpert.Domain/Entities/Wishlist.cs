using System;

namespace EstateXpert.Domain.Entities
{
    public class Wishlist
    {
        public int WishlistId { get; set; }
        public int UserId { get; set; }
        public int PropertyId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }

        // Navigation properties
        public string? PropertyTitle { get; set; }
        public decimal? PropertyPrice { get; set; }
        public string? PropertyCity { get; set; }
        public string? PropertyType { get; set; }
    }
}

