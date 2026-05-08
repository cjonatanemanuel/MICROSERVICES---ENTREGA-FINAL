using System.Net.Http.Json;
using Order.API.Services.DTOs;

namespace Order.API.Services;

public class CustomerServiceClient : ICustomerServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CustomerServiceClient> _logger;

    public CustomerServiceClient(HttpClient httpClient, ILogger<CustomerServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<CustomerResponse?> GetCustomerAsync(int customerId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/customers/{customerId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Cliente {CustomerId} no encontrado. StatusCode: {StatusCode}", customerId, response.StatusCode);
                return null;
            }

            return await response.Content.ReadFromJsonAsync<CustomerResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el cliente {CustomerId} desde Customer.API", customerId);
            return null;
        }
    }
}
