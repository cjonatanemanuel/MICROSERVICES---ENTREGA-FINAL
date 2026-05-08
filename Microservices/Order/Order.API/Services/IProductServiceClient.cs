using Order.API.Services.DTOs;

namespace Order.API.Services;

public interface IProductServiceClient
{
    Task<ProductResponse?> GetProductAsync(int productId);
    Task<bool> UpdateProductStockAsync(int productId, int quantitySold);
}
