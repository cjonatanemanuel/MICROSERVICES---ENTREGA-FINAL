using System.Net.Http.Json;
using Order.API.Services.DTOs;

namespace Order.API.Services;

public class ProductServiceClient : IProductServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductServiceClient> _logger;

    public ProductServiceClient(HttpClient httpClient, ILogger<ProductServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductResponse?> GetProductAsync(int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/products/{productId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Producto {ProductId} no encontrado. StatusCode: {StatusCode}", productId, response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<ProductResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el producto {ProductId} desde Product.API", productId);
            return null;
        }
    }

    public async Task<bool> UpdateProductStockAsync(int productId, int quantitySold)
    {
        try
        {
            // Obtener el producto actual para calcular el nuevo stock
            var product = await GetProductAsync(productId);
            if (product == null)
                return false;

            // Calcular el nuevo stock
            var updatedProduct = new
            {
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                Stock = product.Stock - quantitySold
            };

            var response = await _httpClient.PutAsJsonAsync($"api/products/{productId}", updatedProduct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Error al actualizar stock del producto {ProductId}. StatusCode: {StatusCode}", productId, response.StatusCode);
                return false;
            }

            _logger.LogInformation("Stock del producto {ProductId} actualizado. Cantidad vendida: {Quantity}", productId, quantitySold);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el stock del producto {ProductId}", productId);
            return false;
        }
    }
}
