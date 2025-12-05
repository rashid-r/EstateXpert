using ClosedXML.Excel;
using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICommissionRepository _commissionRepository;
        private readonly IVisitRepository _visitRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;

        public ReportService(
            IPropertyRepository propertyRepository,
            ICommissionRepository commissionRepository,
            IVisitRepository visitRepository,
            ISubscriptionRepository subscriptionRepository)
        {
            _propertyRepository = propertyRepository;
            _commissionRepository = commissionRepository;
            _visitRepository = visitRepository;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<SalesReportResponse> GetSalesReportAsync(ReportRequest request)
        {
            var properties = (await _propertyRepository.GetAllAsync()).ToList();
            var commissions = (await _commissionRepository.GetAllAsync()).ToList();

            var filteredCommissions = commissions
                .Where(c => IsWithinRange(c.CreatedAt, request.StartDate, request.EndDate))
                .ToList();

            var response = new SalesReportResponse
            {
                TotalSales = filteredCommissions.Sum(c => c.TotalDealAmount),
                PropertiesSold = filteredCommissions.Count,
                AverageSalePrice = filteredCommissions.Any()
                    ? filteredCommissions.Average(c => c.TotalDealAmount)
                    : 0
            };

            response.MonthlyData = filteredCommissions
                .GroupBy(c => c.CreatedAt.ToString("yyyy MMM"))
                .Select(group => new MonthlySalesData
                {
                    Month = group.Key,
                    SalesAmount = group.Sum(c => c.TotalDealAmount),
                    PropertiesSold = group.Count(),
                    GrowthRate = 0 // Placeholder, growth can be computed when historical data available
                })
                .OrderBy(m => m.Month)
                .ToList();

            response.SalesByType = properties
                .GroupBy(p => p.PropertyType)
                .Select(group => new PropertyTypeSales
                {
                    PropertyType = group.Key,
                    Count = group.Count(),
                    TotalAmount = group.Sum(p => p.FinalDealAmount ?? p.Price),
                    Percentage = response.TotalSales == 0
                        ? 0
                        : Math.Round((group.Sum(p => p.FinalDealAmount ?? p.Price) / response.TotalSales) * 100, 2)
                }).ToList();

            response.SalesByCity = properties
                .GroupBy(p => p.City)
                .Select(group => new CitySales
                {
                    City = group.Key,
                    PropertiesSold = group.Count(),
                    TotalSales = group.Sum(p => p.FinalDealAmount ?? p.Price)
                }).ToList();

            response.Trend = BuildSalesTrend(response.MonthlyData);
            return response;
        }

        public async Task<CommissionReportResponse> GetCommissionReportAsync(ReportRequest request)
        {
            var commissions = (await _commissionRepository.GetAllAsync()).ToList();
            var filtered = commissions
                .Where(c => IsWithinRange(c.CreatedAt, request.StartDate, request.EndDate))
                .ToList();

            var response = new CommissionReportResponse
            {
                TotalCommissions = filtered.Sum(c => c.AgentAmount + c.CompanyAmount),
                PaidCommissions = filtered
                    .Where(c => string.Equals(c.Status, "Paid", StringComparison.OrdinalIgnoreCase))
                    .Sum(c => c.AgentAmount + c.CompanyAmount),
                PendingCommissions = filtered
                    .Where(c => !string.Equals(c.Status, "Paid", StringComparison.OrdinalIgnoreCase))
                    .Sum(c => c.AgentAmount + c.CompanyAmount),
                AgentCommissions = filtered
                    .GroupBy(c => c.AgentName ?? "Unassigned")
                    .Select(group => new AgentCommission
                    {
                        AgentName = group.Key,
                        PropertiesSold = group.Count(),
                        TotalCommission = group.Sum(c => c.AgentAmount),
                        AverageCommission = group.Average(c => c.AgentAmount),
                        SuccessRate = 0
                    }).ToList(),
                MonthlyCommissions = filtered
                    .GroupBy(c => c.CreatedAt.ToString("yyyy MMM"))
                    .Select(group => new MonthlyCommission
                    {
                        Month = group.Key,
                        CommissionAmount = group.Sum(c => c.AgentAmount + c.CompanyAmount),
                        Transactions = group.Count()
                    }).OrderBy(m => m.Month).ToList()
            };

            return response;
        }

        public async Task<byte[]> ExportReportToExcelAsync(ReportRequest request, string reportType)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Report");

            if (string.Equals(reportType, "sales", StringComparison.OrdinalIgnoreCase))
            {
                var data = await GetSalesReportAsync(request);
                worksheet.Cell(1, 1).Value = "Sales Report";
                worksheet.Cell(2, 1).Value = "Total Sales";
                worksheet.Cell(2, 2).Value = data.TotalSales;
                worksheet.Cell(3, 1).Value = "Properties Sold";
                worksheet.Cell(3, 2).Value = data.PropertiesSold;

                worksheet.Cell(5, 1).Value = "Month";
                worksheet.Cell(5, 2).Value = "Sales Amount";
                worksheet.Cell(5, 3).Value = "Properties Sold";
                var row = 6;
                foreach (var month in data.MonthlyData)
                {
                    worksheet.Cell(row, 1).Value = month.Month;
                    worksheet.Cell(row, 2).Value = month.SalesAmount;
                    worksheet.Cell(row, 3).Value = month.PropertiesSold;
                    row++;
                }
            }
            else
            {
                var data = await GetCommissionReportAsync(request);
                worksheet.Cell(1, 1).Value = "Commission Report";
                worksheet.Cell(2, 1).Value = "Total Commissions";
                worksheet.Cell(2, 2).Value = data.TotalCommissions;
                worksheet.Cell(3, 1).Value = "Paid Commissions";
                worksheet.Cell(3, 2).Value = data.PaidCommissions;

                worksheet.Cell(5, 1).Value = "Agent";
                worksheet.Cell(5, 2).Value = "Total Commission";
                worksheet.Cell(5, 3).Value = "Average Commission";
                var row = 6;
                foreach (var agent in data.AgentCommissions)
                {
                    worksheet.Cell(row, 1).Value = agent.AgentName;
                    worksheet.Cell(row, 2).Value = agent.TotalCommission;
                    worksheet.Cell(row, 3).Value = agent.AverageCommission;
                    row++;
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static bool IsWithinRange(DateTime date, DateTime start, DateTime end) =>
            date >= start && date <= end;

        private static SalesTrend BuildSalesTrend(IEnumerable<MonthlySalesData> monthlyData)
        {
            var ordered = monthlyData.OrderBy(m => m.Month).ToList();
            if (ordered.Count < 2)
            {
                return new SalesTrend
                {
                    Direction = "Stable",
                    PercentageChange = 0,
                    Insight = "Not enough data to determine a trend."
                };
            }

            var latest = ordered[^1];
            var previous = ordered[^2];
            var change = previous.SalesAmount == 0
                ? 0
                : Math.Round(((latest.SalesAmount - previous.SalesAmount) / previous.SalesAmount) * 100, 2);

            var direction = change switch
            {
                > 5 => "Rising",
                < -5 => "Falling",
                _ => "Stable"
            };

            return new SalesTrend
            {
                Direction = direction,
                PercentageChange = change,
                Insight = direction switch
                {
                    "Rising" => "Sales momentum is improving compared to the previous period.",
                    "Falling" => "Sales dropped compared to last period. Investigate pipeline health.",
                    _ => "Sales performance is stable."
                }
            };
        }
    }
}
































