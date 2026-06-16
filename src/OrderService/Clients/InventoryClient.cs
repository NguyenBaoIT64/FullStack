using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace OrderService.Clients;

public interface IInventoryClient
{
    Task<InventoryDto?> GetInventoryAsync(Guid productId);
}

public sealed class InventoryClient : IInventoryClient
{
    private readonly HttpClient _http;

    public InventoryClient(HttpClient http) => _http = http;

    public async Task<InventoryDto?> GetInventoryAsync(Guid productId)
    {
        // GET api/inventory/{productId}
        try
        {
            return await _http.GetFromJsonAsync<InventoryDto>($"api/inventory/{productId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}

public sealed class InventoryDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public int Threshold { get; set; }
}
