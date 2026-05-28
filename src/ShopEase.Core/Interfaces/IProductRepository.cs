using ShopEase.Core.DTOs.Product;
using ShopEase.Core.Entities;

namespace ShopEase.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<PagedResponse<ProductResponseDto>> GetAllAsync(ProductQueryParams queryParams);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<Product> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
