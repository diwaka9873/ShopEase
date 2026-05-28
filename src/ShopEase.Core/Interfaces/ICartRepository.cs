using ShopEase.Core.Entities;

namespace ShopEase.Core.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetUserCartAsync(string userId);
        Task<CartItem?> GetCartItemAsync(string userId, int productId);
        Task<CartItem?> GetByIdAsync(int id);
        Task<CartItem> AddAsync(CartItem cartItem);
        Task<CartItem> UpdateAsync(CartItem cartItem);
        Task<bool> RemoveAsync(int id);
        Task ClearCartAsync(string userId);
    }
}
