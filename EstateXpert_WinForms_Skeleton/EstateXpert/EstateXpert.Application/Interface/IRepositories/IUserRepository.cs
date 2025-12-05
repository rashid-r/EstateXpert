using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IRepositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(long phone);
        Task<User?> AuthenticateAsync(string email, string passwordHash);
        Task UpdateLoginAttemptsAsync(string email, bool success);
    }
}
