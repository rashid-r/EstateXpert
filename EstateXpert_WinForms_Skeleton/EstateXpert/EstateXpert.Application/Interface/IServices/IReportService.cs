using EstateXpert.Domain.Entities;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IReportService
    {
        Task<SalesReportResponse> GetSalesReportAsync(ReportRequest request);
        Task<CommissionReportResponse> GetCommissionReportAsync(ReportRequest request);
        Task<byte[]> ExportReportToExcelAsync(ReportRequest request, string reportType);
    }
}
















