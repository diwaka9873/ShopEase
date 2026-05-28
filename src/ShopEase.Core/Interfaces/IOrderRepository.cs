using ShopEase.Core.Entities;

namespace ShopEase.Core.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<List<Order>> GetAllOrdersAsync(); // Admin only
        Task<Order?> GetByIdAsync(int id);
        Task<Order> CreateAsync(Order order);
        Task<Order> UpdateStatusAsync(int id, string status);
    }
}
