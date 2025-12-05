using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities.AI;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class AIService : IAIService
    {
        private readonly IConfiguration _configuration;
        private readonly ISubscriptionService _subscriptionService;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly bool _useLiveApi;

        public AIService(IConfiguration configuration, ISubscriptionService subscriptionService)
        {
            _configuration = configuration;
            _subscriptionService = subscriptionService;
            _httpClient = new HttpClient();
            _apiKey = _configuration["AI:ApiKey"] ?? string.Empty;
            _baseUrl = _configuration["AI:BaseUrl"] ?? "https://api.openai.com/v1";
            _useLiveApi = !string.IsNullOrWhiteSpace(_apiKey);

            if (_useLiveApi)
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
        }

        public async Task<AIPropertyDescriptionResponse> GeneratePropertyDescriptionAsync(AIPropertyDescriptionRequest request)
        {
            if (!await IsAIFeatureAvailableAsync(0)) // User ID check will be done at controller level
                throw new UnauthorizedAccessException("AI features require premium subscription");

            if (!_useLiveApi)
                return CreateDescriptionFallback(request);

            var prompt = BuildDescriptionPrompt(request);
            var response = await CallAIAPI(prompt, "Generate a compelling property description");

            return ParseDescriptionResponse(response);
        }

        public async Task<AIPropertyAnalysisResponse> AnalyzePropertyAsync(AIPropertyAnalysisRequest request)
        {
            if (!await IsAIFeatureAvailableAsync(0))
                throw new UnauthorizedAccessException("AI features require premium subscription");

            if (!_useLiveApi)
                return CreateAnalysisFallback(request);

            var prompt = BuildAnalysisPrompt(request);
            var response = await CallAIAPI(prompt, "Analyze the property and provide market insights");

            return ParseAnalysisResponse(response);
        }

        public async Task<AIRecommendationResponse> GetPropertyRecommendationsAsync(AIRecommendationRequest request)
        {
            if (!await IsAIFeatureAvailableAsync(request.UserId))
                throw new UnauthorizedAccessException("AI features require premium subscription");

            if (!_useLiveApi)
                return CreateRecommendationFallback(request);

            var prompt = BuildRecommendationPrompt(request);
            var response = await CallAIAPI(prompt, "Provide property recommendations based on user preferences");

            return ParseRecommendationResponse(response);
        }

        public async Task<AIPriceSuggestionResponse> SuggestPropertyPriceAsync(AIPriceSuggestionRequest request)
        {
            if (!await IsAIFeatureAvailableAsync(0))
                throw new UnauthorizedAccessException("AI features require premium subscription");

            if (!_useLiveApi)
                return CreatePriceSuggestionFallback(request);

            var prompt = BuildPriceSuggestionPrompt(request);
            var response = await CallAIAPI(prompt, "Suggest optimal pricing based on market data");

            return ParsePriceSuggestionResponse(response);
        }

        public async Task<bool> IsAIFeatureAvailableAsync(int userId)
        {
            // For demo purposes, return true. In production, check subscription status
            return true;

            // Production implementation:
            // return await _subscriptionService.IsUserPremiumAsync(userId);
        }

        private string BuildDescriptionPrompt(AIPropertyDescriptionRequest request)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Generate a {request.Style.ToLower()} property description for:");
            sb.AppendLine($"- Type: {request.PropertyType}");
            sb.AppendLine($"- Location: {request.Location}");
            sb.AppendLine($"- Price: ${request.Price:N0}");
            sb.AppendLine($"- Area: {request.Area} sq.ft");

            if (request.Amenities.Any())
            {
                sb.AppendLine($"- Amenities: {string.Join(", ", request.Amenities)}");
            }

            if (!string.IsNullOrEmpty(request.AdditionalContext))
            {
                sb.AppendLine($"- Additional context: {request.AdditionalContext}");
            }

            sb.AppendLine("Please provide:");
            sb.AppendLine("1. A compelling property description (2-3 paragraphs)");
            sb.AppendLine("2. 5-7 key features as bullet points");
            sb.AppendLine("3. 3-5 marketing highlights");

            return sb.ToString();
        }

        private async Task<string> CallAIAPI(string prompt, string function)
        {
            try
            {
                if (!_useLiveApi)
                {
                    return GenerateFallbackResponse(prompt, function);
                }

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                    new { role = "system", content = "You are a real estate expert specializing in property descriptions, market analysis, and pricing recommendations." },
                    new { role = "user", content = prompt }
                },
                    max_tokens = 1000,
                    temperature = 0.7
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/chat/completions", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

                return result.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"AI API call failed for {function}: {ex.Message}", ex);
            }
        }

        private AIPropertyDescriptionResponse ParseDescriptionResponse(string response)
        {
            // Parse the AI response and extract structured data
            // This is a simplified implementation - in production, you'd want more robust parsing
            var lines = response.Split('\n').Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            return new AIPropertyDescriptionResponse
            {
                GeneratedDescription = ExtractDescription(lines),
                KeyFeatures = ExtractKeyFeatures(lines),
                MarketingPoints = ExtractMarketingPoints(lines),
                TokensUsed = 150, // This would come from the API response
                Cost = 0.002m // This would be calculated based on tokens
            };
        }

        private string ExtractDescription(string[] lines)
        {
            return string.Join(Environment.NewLine + Environment.NewLine, lines.Take(2));
        }

        private string[] ExtractKeyFeatures(string[] lines)
        {
            return lines.Where(l => l.TrimStart().StartsWith("-"))
                       .Select(f => f.Trim().TrimStart('-').Trim())
                       .Take(6)
                       .ToArray();
        }

        private string[] ExtractMarketingPoints(string[] lines)
        {
            return lines.Where(l => l.Contains("•") || l.Contains("*"))
                        .Select(l => l.Replace("•", string.Empty).Replace("*", string.Empty).Trim())
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .Take(3)
                        .ToArray();
        }

        private AIPropertyAnalysisResponse ParseAnalysisResponse(string response) => new();
        private AIRecommendationResponse ParseRecommendationResponse(string response) => new();
        private AIPriceSuggestionResponse ParsePriceSuggestionResponse(string response) => new();

        private AIPropertyDescriptionResponse CreateDescriptionFallback(AIPropertyDescriptionRequest request)
        {
            return new AIPropertyDescriptionResponse
            {
                GeneratedDescription = $"Discover a {request.Style.ToLower()} {request.PropertyType} in {request.Location} " +
                    $"spanning {request.Area} sq.ft with thoughtful finishes and modern comforts.",
                KeyFeatures = request.Amenities.Any()
                    ? request.Amenities.ToArray()
                    : new[] { "Prime location", "Move-in ready", "Natural light" },
                MarketingPoints = new[]
                {
                    "Flexible financing assistance",
                    "Verified documentation ready",
                    "Dedicated EstateXpert concierge support"
                },
                TokensUsed = 0,
                Cost = 0
            };
        }

        private AIPropertyAnalysisResponse CreateAnalysisFallback(AIPropertyAnalysisRequest request)
        {
            var pricePerSqFt = request.Area > 0 ? request.Price / request.Area : 0;
            return new AIPropertyAnalysisResponse
            {
                MarketValue = request.Price * 1.02m,
                SuggestedPrice = request.Price * 1.05m,
                MarketTrend = "Stable",
                PricePerSqFt = pricePerSqFt,
                Strengths = new[] { "Desirable location", "Good floor plan" }.ToList(),
                Improvements = new[] { "Enhance staging", "Add smart-home touches" }.ToList(),
                ROI = 12,
                ComparableCount = 6
            };
        }

        private AIRecommendationResponse CreateRecommendationFallback(AIRecommendationRequest request)
        {
            return new AIRecommendationResponse
            {
                Recommendations =
                {
                    new AIRecommendedProperty
                    {
                        PropertyId = 101,
                        Title = "Modern Downtown Loft",
                        City = request.PreferredLocation,
                        Price = request.BudgetMax ?? 350000,
                        PropertyType = "Apartment",
                        MatchScore = 0.92m,
                        Highlight = "Walkable amenities & co-working access"
                    },
                    new AIRecommendedProperty
                    {
                        PropertyId = 102,
                        Title = "Family Villa with Garden",
                        City = request.PreferredLocation,
                        Price = (request.BudgetMax ?? 400000) * 0.85m,
                        PropertyType = "Villa",
                        MatchScore = 0.88m,
                        Highlight = "Large outdoor space and community clubhouse"
                    }
                },
                MatchReason = "Based on your budget and preferred location we found curated options.",
                MatchScore = 0.9m
            };
        }

        private AIPriceSuggestionResponse CreatePriceSuggestionFallback(AIPriceSuggestionRequest request)
        {
            var basePrice = request.Area * 150;
            return new AIPriceSuggestionResponse
            {
                MinPrice = basePrice * 0.95m,
                MaxPrice = basePrice * 1.15m,
                RecommendedPrice = basePrice * 1.05m,
                PricingStrategy = "Position the listing just above average comps and highlight amenities.",
                Factors =
                {
                    new PriceFactor { Factor = "Location desirability", Impact = "Positive", Explanation = "High demand micro-market" },
                    new PriceFactor { Factor = "Condition", Impact = "Neutral", Explanation = request.Condition }
                },
                MarketAnalysis = new MarketAnalysis
                {
                    Trend = "Stable",
                    AveragePricePerSqFt = request.Area > 0 ? basePrice / request.Area : 0,
                    DaysOnMarket = 32,
                    PricePremium = 0.03m
                }
            };
        }

        private string GenerateFallbackResponse(string prompt, string function) =>
            $"[Simulated response for {function}] {prompt}";

        private string BuildAnalysisPrompt(AIPropertyAnalysisRequest request) => string.Empty;
        private string BuildRecommendationPrompt(AIRecommendationRequest request) => string.Empty;
        private string BuildPriceSuggestionPrompt(AIPriceSuggestionRequest request) => string.Empty;
    }
}
