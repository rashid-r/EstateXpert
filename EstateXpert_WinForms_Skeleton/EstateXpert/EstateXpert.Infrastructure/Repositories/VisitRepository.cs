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
    public class VisitRepository : IVisitRepository
    {
        private readonly string _connectionString;

        public VisitRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Visit>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<Visit>(
                "EXEC sp_VisitMaster @Flag = 'GETALL'");
            return result;
        }

        public async Task<Visit?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var visits = await connection.QueryAsync<Visit>(
                "EXEC sp_VisitMaster @Flag = 'GETALL'");
            return visits.FirstOrDefault(v => v.VisitId == id);
        }

        public async Task<int> AddAsync(Visit visit)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_VisitMaster @Flag = 'INSERT', @PropertyId = @PropertyId, " +
                "@BuyerId = @BuyerId, @BuyerName = @BuyerName, @BuyerPhone = @BuyerPhone, " +
                "@AgentId = @AgentId, @ScheduledDate = @ScheduledDate, @Status = @Status",
                new
                {
                    visit.PropertyId,
                    visit.BuyerId,
                    visit.BuyerName,
                    visit.BuyerPhone,
                    visit.AgentId,
                    visit.ScheduledDate,
                    visit.Status
                });

            // Safely extract inserted Visit Id from various possible shapes
            int newId = 0;
            try
            {
                if (result != null)
                {
                    // Try common property names
                    try { newId = (int)result.NewVisitId; }
                    catch { try { newId = (int)result.VisitId; } catch { try { newId = (int)result.Id; } catch { } } }
                }
            }
            catch
            {
                // If dynamic access fails, try scalar query fallback
                try
                {
                    newId = await connection.ExecuteScalarAsync<int>(
                        "EXEC sp_VisitMaster @Flag = 'LAST_INSERT_ID'"
                    );
                }
                catch { newId = 0; }
            }

            return newId;
        }

        public async Task UpdateAsync(Visit visit)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_VisitMaster @Flag = 'UPDATE', @VisitId = @VisitId, " +
                "@AgentId = @AgentId, @ScheduledDate = @ScheduledDate, " +
                "@Status = @Status, @Feedback = @Feedback, @Rating = @Rating",
                new
                {
                    visit.VisitId,
                    visit.AgentId,
                    visit.ScheduledDate,
                    visit.Status,
                    visit.Feedback,
                    visit.Rating
                });
        }

        public async Task DeleteAsync(int id, int actionBy)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_VisitMaster @Flag = 'DELETE', @VisitId = @VisitId, @ActionBy = @ActionBy",
                new { VisitId = id, ActionBy = actionBy });
        }

        public async Task<IEnumerable<Visit>> GetByAgentAsync(int agentId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT v.*, p.Title as PropertyTitle, u.FullName as BuyerFullName
            FROM tbl_Visit v
            LEFT JOIN mtbl_Property p ON v.PropertyId = p.PropertyId
            LEFT JOIN mtbl_User u ON v.BuyerId = u.UserId
            WHERE v.AgentId = @AgentId AND v.IsDeleted = 0
            ORDER BY v.ScheduledDate DESC";

            return await connection.QueryAsync<Visit>(sql, new { AgentId = agentId });
        }

        public async Task<IEnumerable<Visit>> GetByPropertyAsync(int propertyId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT v.*, p.Title as PropertyTitle, u.FullName as BuyerFullName, 
                   a.FullName as AgentName
            FROM tbl_Visit v
            LEFT JOIN mtbl_Property p ON v.PropertyId = p.PropertyId
            LEFT JOIN mtbl_User u ON v.BuyerId = u.UserId
            LEFT JOIN mtbl_User a ON v.AgentId = a.UserId
            WHERE v.PropertyId = @PropertyId AND v.IsDeleted = 0
            ORDER BY v.ScheduledDate DESC";

            return await connection.QueryAsync<Visit>(sql, new { PropertyId = propertyId });
        }
    }
}
