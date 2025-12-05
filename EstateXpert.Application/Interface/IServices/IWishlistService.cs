using EstateXpert.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EstateXpert.Application.Interface.IServices
{
    public interface IWishlistService
    {
        Task<IEnumerable<Wishlist>> GetUserWishlistAsync(int userId);
        Task<bool> AddToWishlistAsync(int userId, int propertyId);
        Task<bool> RemoveFromWishlistAsync(int userId, int propertyId);
        Task<bool> IsInWishlistAsync(int userId, int propertyId);
    }
}

