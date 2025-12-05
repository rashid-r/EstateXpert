using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EstateXpert.Domain.Entities;

namespace EstateXpert.Application.Interface.IServices
{
    public interface ISubscriptionService
    {
        Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync();
        Task<Subscription?> GetSubscriptionByIdAsync(int id);
        Task<int> CreateSubscriptionAsync(Subscription subscription);
        Task CancelSubscriptionAsync(int subscriptionId, int actionBy);
        Task<bool> IsUserPremiumAsync(int userId);
        Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync();
    }
}
