using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class WishlistService : IWishlistService
    {
        // TODO: Inject IWishlistRepository when created
        private readonly List<Wishlist> _wishlistStore = new();

        public async Task<IEnumerable<Wishlist>> GetUserWishlistAsync(int userId)
        {
            await Task.Delay(1); // Simulate async
            return _wishlistStore.Where(w => w.UserId == userId && !w.IsDeleted).ToList();
        }

        public async Task<bool> AddToWishlistAsync(int userId, int propertyId)
        {
            await Task.Delay(1);
            
            // Check if item already exists (including deleted ones)
            var existingItem = _wishlistStore.FirstOrDefault(w => w.UserId == userId && w.PropertyId == propertyId);
            
            if (existingItem != null)
            {
                // If it exists but is deleted, restore it
                if (existingItem.IsDeleted)
                {
                    existingItem.IsDeleted = false;
                    existingItem.AddedAt = System.DateTime.Now;
                    return true;
                }
                // If it exists and is not deleted, it's already in wishlist
                return false;
            }

            // Create new wishlist item
            _wishlistStore.Add(new Wishlist
            {
                WishlistId = _wishlistStore.Count + 1,
                UserId = userId,
                PropertyId = propertyId,
                AddedAt = System.DateTime.Now
            });
            return true;
        }

        public async Task<bool> RemoveFromWishlistAsync(int userId, int propertyId)
        {
            await Task.Delay(1);
            var item = _wishlistStore.FirstOrDefault(w => w.UserId == userId && w.PropertyId == propertyId && !w.IsDeleted);
            if (item != null)
            {
                item.IsDeleted = true;
                return true;
            }
            return false;
        }

        public async Task<bool> IsInWishlistAsync(int userId, int propertyId)
        {
            await Task.Delay(1);
            return _wishlistStore.Any(w => w.UserId == userId && w.PropertyId == propertyId && !w.IsDeleted);
        }
    }
}

