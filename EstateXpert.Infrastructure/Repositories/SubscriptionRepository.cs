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
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly string _connectionString;

        public SubscriptionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(Subscription subscription)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_SubscriptionMaster @Flag = 'INSERT', @UserId = @UserId, " +
                "@Plans = @Plans, @Amount = @Amount, @ActivatedAt = @ActivatedAt, " +
                "@ExpiresAt = @ExpiresAt, @ActionBy = @ActivatedBy",
                new
                {
                    subscription.UserId,
                    subscription.Plans,
                    subscription.Amount,
                    subscription.ActivatedAt,
                    subscription.ExpiresAt,
                    subscription.ActivatedBy
                });
            return result?.NewSubscriptionId ?? 0;
        }

        public async Task<IEnumerable<Subscription>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<Subscription>(
                "EXEC sp_SubscriptionMaster @Flag = 'GETALL'");
            return result;
        }

        public async Task DeleteAsync(int id, int actionBy)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_SubscriptionMaster @Flag = 'DELETE', @SubscriptionId = @SubscriptionId, " +
                "@ActionBy = @ActionBy",
                new { SubscriptionId = id, ActionBy = actionBy });
        }

        public async Task<bool> IsUserPremiumAsync(int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT COUNT(1) FROM mtbl_User 
            WHERE UserId = @UserId AND IsPremium = 1 
            AND (PremiumExpires IS NULL OR PremiumExpires > GETDATE())";

            return await connection.ExecuteScalarAsync<bool>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            SELECT s.*, u.FullName as UserFullName, u.Email as UserEmail
            FROM tbl_Subscription s
            JOIN mtbl_User u ON s.UserId = u.UserId
            WHERE s.IsDeleted = 0 AND s.ExpiresAt > GETDATE()
            ORDER BY s.ExpiresAt DESC";

            return await connection.QueryAsync<Subscription>(sql);
        }

        public async Task<Subscription?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Subscription>(
                "EXEC sp_SubscriptionMaster @Flag = 'GETBYID', @SubscriptionId = @SubscriptionId",
                new { SubscriptionId = id });
        }

        public async Task UpdateAsync(Subscription subscription)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_SubscriptionMaster @Flag = 'UPDATE', @SubscriptionId = @SubscriptionId, " +
                "@Plans = @Plans, @Amount = @Amount, @ActivatedAt = @ActivatedAt, " +
                "@ExpiresAt = @ExpiresAt, @ActionBy = @ActivatedBy",
                new
                {
                    subscription.SubscriptionId,
                    subscription.Plans,
                    subscription.Amount,
                    subscription.ActivatedAt,
                    subscription.ExpiresAt,
                    subscription.ActivatedBy
                });
        }
    }
}
