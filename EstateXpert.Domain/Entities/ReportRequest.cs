using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Domain.Entities
{
    public class ReportRequest
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? AgentId { get; set; }
        public string? PropertyType { get; set; }
        public string? City { get; set; }
        public string ReportFormat { get; set; } = "Summary"; // Summary, Detailed
    }

    public class SalesReportResponse
    {
        public decimal TotalSales { get; set; }
        public int PropertiesSold { get; set; }
        public decimal AverageSalePrice { get; set; }
        public List<MonthlySalesData> MonthlyData { get; set; } = new();
        public List<PropertyTypeSales> SalesByType { get; set; } = new();
        public List<CitySales> SalesByCity { get; set; } = new();
        public SalesTrend Trend { get; set; } = new();
    }

    public class MonthlySalesData
    {
        public string Month { get; set; } = string.Empty;
        public decimal SalesAmount { get; set; }
        public int PropertiesSold { get; set; }
        public decimal GrowthRate { get; set; }
    }

    public class PropertyTypeSales
    {
        public string PropertyType { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class CitySales
    {
        public string City { get; set; } = string.Empty;
        public int PropertiesSold { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class SalesTrend
    {
        public string Direction { get; set; } = "Stable"; // Rising, Falling, Stable
        public decimal PercentageChange { get; set; }
        public string Insight { get; set; } = string.Empty;
    }

    public class CommissionReportResponse
    {
        public decimal TotalCommissions { get; set; }
        public decimal PaidCommissions { get; set; }
        public decimal PendingCommissions { get; set; }
        public List<AgentCommission> AgentCommissions { get; set; } = new();
        public List<MonthlyCommission> MonthlyCommissions { get; set; } = new();
    }

    public class AgentCommission
    {
        public string AgentName { get; set; } = string.Empty;
        public int PropertiesSold { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal AverageCommission { get; set; }
        public decimal SuccessRate { get; set; }
    }

    public class MonthlyCommission
    {
        public string Month { get; set; } = string.Empty;
        public decimal CommissionAmount { get; set; }
        public int Transactions { get; set; }
    }

    public class AgentPerformanceReportResponse
    {
        public List<AgentPerformance> AgentPerformances { get; set; } = new();
        public PerformanceMetrics OverallMetrics { get; set; } = new();
    }

    public class AgentPerformance
    {
        public string AgentName { get; set; } = string.Empty;
        public int TotalVisits { get; set; }
        public int CompletedVisits { get; set; }
        public int PropertiesSold { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal SuccessRate { get; set; }
        public decimal CustomerRating { get; set; }
        public string PerformanceTier { get; set; } = "Average"; // Excellent, Good, Average, Poor
    }

    public class PerformanceMetrics
    {
        public int TotalAgents { get; set; }
        public decimal AverageSuccessRate { get; set; }
        public decimal AverageRating { get; set; }
        public int TopPerformerCount { get; set; }
    }

    public class PropertyPerformanceReportResponse
    {
        public List<PropertyPerformance> PropertyPerformances { get; set; } = new();
        public MarketInsights MarketInsights { get; set; } = new();
    }

    public class PropertyPerformance
    {
        public string PropertyTitle { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int ViewCount { get; set; }
        public int VisitRequests { get; set; }
        public int DaysOnMarket { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal PricePerSqFt { get; set; }
    }

    public class MarketInsights
    {
        public decimal AverageDaysOnMarket { get; set; }
        public decimal AveragePricePerSqFt { get; set; }
        public string HotMarket { get; set; } = string.Empty;
        public List<string> TrendingAreas { get; set; } = new();
    }

    public class FinancialReportResponse
    {
        public RevenueBreakdown Revenue { get; set; } = new();
        public ExpenseBreakdown Expenses { get; set; } = new();
        public ProfitAnalysis Profit { get; set; } = new();
        public List<MonthlyFinancials> MonthlyFinancials { get; set; } = new();
    }

    public class RevenueBreakdown
    {
        public decimal PropertySales { get; set; }
        public decimal Commissions { get; set; }
        public decimal Subscriptions { get; set; }
        public decimal OtherRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ExpenseBreakdown
    {
        public decimal Marketing { get; set; }
        public decimal Salaries { get; set; }
        public decimal Operations { get; set; }
        public decimal Technology { get; set; }
        public decimal TotalExpenses { get; set; }
    }

    public class ProfitAnalysis
    {
        public decimal GrossProfit { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ProfitMargin { get; set; }
        public decimal ROIPercentage { get; set; }
    }

    public class MonthlyFinancials
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit { get; set; }
    }
}
