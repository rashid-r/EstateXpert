using Dapper;
using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Domain.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Infrastructure.Repositories
{
    public class CommissionRepository : ICommissionRepository
    {
        private readonly string _connectionString;

        public CommissionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> CalculateCommissionAsync(Commission commission)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_CommissionMaster @Flag = 'CALCULATE', @PropertyId = @PropertyId, " +
                "@TotalDealAmount = @TotalDealAmount, @VisitId = @VisitId, @AgentId = @AgentId, " +
                "@CompanyPct = @CompanyPct, @AgentPct = @AgentPct, @ActionBy = @CreatedBy",
                new
                {
                    commission.PropertyId,
                    commission.TotalDealAmount,
                    commission.VisitId,
                    commission.AgentId,
                    CompanyPct = 2.00m, // Default company percentage
                    AgentPct = 50.00m,  // Default agent percentage
                    commission.CreatedBy
                });
            return result?.NewCommissionId ?? 0;
        }

        public async Task<IEnumerable<Commission>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT c.*, p.Title as PropertyTitle, u.FullName as AgentName, 
                   v.FullName as VendorName
            FROM tbl_Commission c
            LEFT JOIN mtbl_Property p ON c.PropertyId = p.PropertyId
            LEFT JOIN mtbl_User u ON c.AgentId = u.UserId
            LEFT JOIN mtbl_User v ON p.VendorId = v.UserId
            WHERE c.IsDeleted = 0
            ORDER BY c.CreatedAt DESC";

            return await connection.QueryAsync<Commission>(sql);
        }

        public async Task<Commission?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT c.*, p.Title as PropertyTitle, u.FullName as AgentName
            FROM tbl_Commission c
            LEFT JOIN mtbl_Property p ON c.PropertyId = p.PropertyId
            LEFT JOIN mtbl_User u ON c.AgentId = u.UserId
            WHERE c.CommissionId = @CommissionId AND c.IsDeleted = 0";

            return await connection.QueryFirstOrDefaultAsync<Commission>(sql, new { CommissionId = id });
        }

        public async Task UpdateAsync(Commission commission)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "UPDATE tbl_Commission SET Status = @Status, PaidAt = @PaidAt " +
                "WHERE CommissionId = @CommissionId",
                new
                {
                    commission.CommissionId,
                    commission.Status,
                    commission.PaidAt
                });
        }

        public async Task<IEnumerable<Commission>> GetByAgentAsync(int agentId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT c.*, p.Title as PropertyTitle
            FROM tbl_Commission c
            LEFT JOIN mtbl_Property p ON c.PropertyId = p.PropertyId
            WHERE c.AgentId = @AgentId AND c.IsDeleted = 0
            ORDER BY c.CreatedAt DESC";

            return await connection.QueryAsync<Commission>(sql, new { AgentId = agentId });
        }

        public async Task<IEnumerable<Commission>> GetPendingCommissionsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT c.*, p.Title as PropertyTitle, u.FullName as AgentName
            FROM tbl_Commission c
            LEFT JOIN mtbl_Property p ON c.PropertyId = p.PropertyId
            LEFT JOIN mtbl_User u ON c.AgentId = u.UserId
            WHERE c.Status = 'Calculated' AND c.IsDeleted = 0
            ORDER BY c.CreatedAt DESC";

            return await connection.QueryAsync<Commission>(sql);
        }

        public async Task<int> AddAsync(Commission commission)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_CommissionMaster @Flag = 'INSERT', @PropertyId = @PropertyId, " +
                "@VisitId = @VisitId, @AgentId = @AgentId, @TotalDealAmount = @TotalDealAmount, " +
                "@CompanyPct = @CompanyPct, @AgentPct = @AgentPct, @ActionBy = @CreatedBy",
                new
                {
                    commission.PropertyId,
                    commission.VisitId,
                    commission.AgentId,
                    commission.TotalDealAmount,
                    CompanyPct = commission.CompanyAmount > 0
                        ? Math.Round((commission.CompanyAmount / commission.TotalDealAmount) * 100, 2)
                        : 2.0m,
                    AgentPct = commission.AgentAmount > 0
                        ? Math.Round((commission.AgentAmount / commission.TotalDealAmount) * 100, 2)
                        : 50.0m,
                    commission.CreatedBy
                });
            return result?.NewCommissionId ?? 0;
        }

        public async Task DeleteAsync(int id, int actionBy)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_CommissionMaster @Flag = 'DELETE', @CommissionId = @CommissionId, @ActionBy = @ActionBy",
                new { CommissionId = id, ActionBy = actionBy });
        }
    }
}
