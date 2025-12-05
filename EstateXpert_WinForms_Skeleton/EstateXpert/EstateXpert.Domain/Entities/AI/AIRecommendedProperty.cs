using System;

namespace EstateXpert.Domain.Entities.AI
{
    /// <summary>
    /// Represents a property that the AI engine recommends for a user.
    /// </summary>
    public class AIRecommendedProperty
    {
        public int PropertyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal MatchScore { get; set; }
        public string Highlight { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
    }
}
































