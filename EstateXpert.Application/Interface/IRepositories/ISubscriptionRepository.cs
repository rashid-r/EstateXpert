using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EstateXpert.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IRepositories
{
    public interface ISubscriptionRepository
    {
        Task<int> AddAsync(Subscription subscription);
        Task<IEnumerable<Subscription>> GetAllAsync();
        Task<Subscription?> GetByIdAsync(int id);
        Task UpdateAsync(Subscription subscription);
        Task DeleteAsync(int id, int actionBy);
        Task<bool> IsUserPremiumAsync(int userId);
        Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync();
    }
}
