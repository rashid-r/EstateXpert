using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;

        public SubscriptionService(ISubscriptionRepository subscriptionRepository)
        {
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync() =>
            await _subscriptionRepository.GetAllAsync();

        public async Task<Subscription?> GetSubscriptionByIdAsync(int id) =>
            await _subscriptionRepository.GetByIdAsync(id);

        public async Task<int> CreateSubscriptionAsync(Subscription subscription)
        {
            if (subscription.UserId <= 0)
                throw new ArgumentException("A valid user is required", nameof(subscription.UserId));

            if (subscription.ExpiresAt <= subscription.ActivatedAt)
                throw new ArgumentException("Expiry date must be after activation date", nameof(subscription.ExpiresAt));

            return await _subscriptionRepository.AddAsync(subscription);
        }

        public async Task CancelSubscriptionAsync(int subscriptionId, int actionBy)
        {
            await _subscriptionRepository.DeleteAsync(subscriptionId, actionBy);
        }

        public async Task<bool> IsUserPremiumAsync(int userId) =>
            await _subscriptionRepository.IsUserPremiumAsync(userId);

        public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync() =>
            await _subscriptionRepository.GetActiveSubscriptionsAsync();
    }
}
































