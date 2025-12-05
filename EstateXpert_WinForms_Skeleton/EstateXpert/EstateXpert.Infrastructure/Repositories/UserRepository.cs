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
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<User>(
                "EXEC sp_UserMaster @Flag = 'GETBYID', @UserId = @UserId",
                new { UserId = id });
            return result;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<User>(
                "EXEC sp_UserMaster @Flag = 'GETALL'");
            return result;
        }

        public async Task<int> AddAsync(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_UserMaster @Flag = 'INSERT', @Email = @Email, @PasswordHash = @PasswordHash, " +
                "@FullName = @FullName, @Phone = @Phone, @Role = @Role, @ActionBy = @CreatedBy",
                new
                {
                    user.Email,
                    user.PasswordHash,
                    user.FullName,
                    user.Phone,
                    user.Role,
                    user.CreatedBy
                });
            return result?.NewUserId ?? 0;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            var users = await connection.QueryAsync<User>(
                "EXEC sp_UserMaster @Flag = 'GETALL'");
            return users.FirstOrDefault(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            var users = await connection.QueryAsync<User>(
                "EXEC sp_UserMaster @Flag = 'GETALL'");
            return users.Any(u => u.Email == email);
        }

        public async Task<User?> AuthenticateAsync(string email, string passwordHash)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                // Call sp_Login - it will throw if credentials are invalid
                await connection.ExecuteAsync(
                    "EXEC sp_Login @Email = @Email, @PasswordHash = @PasswordHash",
                    new { Email = email, PasswordHash = passwordHash });
                
                // If no exception, credentials are valid, get the user by email directly
                var user = await connection.QueryFirstOrDefaultAsync<User>(
                    "SELECT UserId, Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium, PremiumExpires, " +
                    "FailedLoginCount, LockedUntil, IsDeleted, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy " +
                    "FROM dbo.mtbl_User WHERE Email = @Email AND IsDeleted = 0",
                    new { Email = email });
                
                return user;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"Authentication failed: {ex.Message}");
                return null;
            }
        }

        public async Task UpdateAsync(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_UserMaster @Flag = 'UPDATE', @UserId = @UserId, " +
                "@Email = @Email, @FullName = @FullName, @Phone = @Phone, " +
                "@Role = @Role, @IsActive = @IsActive, @IsPremium = @IsPremium, @ActionBy = @UpdatedBy",
                new
                {
                    user.UserId,
                    user.Email,
                    user.FullName,
                    user.Phone,
                    user.Role,
                    user.IsActive,
                    user.IsPremium,
                    UpdatedBy = user.UpdatedBy
                });
        }

        public async Task DeleteAsync(int id, int actionBy)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "EXEC sp_UserMaster @Flag = 'DELETE', @UserId = @UserId, @ActionBy = @ActionBy",
                new { UserId = id, ActionBy = actionBy });
        }

        public async Task<bool> PhoneExistsAsync(long phone)
        {
            using var connection = new SqlConnection(_connectionString);
            var users = await connection.QueryAsync<User>(
                "EXEC sp_UserMaster @Flag = 'GETALL'");
            return users.Any(u => u.Phone == phone);
        }

        public async Task UpdateLoginAttemptsAsync(string email, bool success)
        {
            const int maxAttempts = 5;
            const int lockoutMinutes = 15;

            using var connection = new SqlConnection(_connectionString);
            if (success)
            {
                await connection.ExecuteAsync(
                    "UPDATE mtbl_User SET FailedLoginCount = 0, LockedUntil = NULL WHERE Email = @Email",
                    new { Email = email });
            }
            else
            {
                await connection.ExecuteAsync(
                    @"UPDATE mtbl_User
                      SET FailedLoginCount = ISNULL(FailedLoginCount, 0) + 1,
                          LockedUntil = CASE
                              WHEN ISNULL(FailedLoginCount, 0) + 1 >= @MaxAttempts THEN DATEADD(MINUTE, @LockoutMinutes, GETDATE())
                              ELSE LockedUntil END
                      WHERE Email = @Email",
                    new { Email = email, MaxAttempts = maxAttempts, LockoutMinutes = lockoutMinutes });
            }
        }
    }
}
