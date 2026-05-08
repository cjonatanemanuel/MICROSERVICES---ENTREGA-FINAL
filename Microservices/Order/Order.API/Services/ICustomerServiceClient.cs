using Order.API.Services.DTOs;

namespace Order.API.Services;

public interface ICustomerServiceClient
{
    Task<CustomerResponse?> GetCustomerAsync(int customerId);
}
