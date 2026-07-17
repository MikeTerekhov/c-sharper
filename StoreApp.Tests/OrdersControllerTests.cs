using System.Net;
using Xunit;

namespace StoreApp.Tests;

public class OrdersControllerTests : IDisposable
{
    private readonly StoreAppFactory _factory = new();
    private readonly HttpClient _client;

    public OrdersControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    // Task 6 — Order 4 (Carla): 2x Clean Code (38.50) + 1x Design Patterns (55.00) = 132.00
    [Fact]
    public async Task GetTotal_ReturnsSumOfLineItems()
    {
        var response = await _client.GetAsync("/api/orders/4/total");
        response.EnsureSuccessStatusCode();

        var result = await JsonHelpers.ReadAsync<OrderTotalDto>(response);

        Assert.NotNull(result);
        Assert.Equal(132.00m, result!.Total);
    }

    // Task 6
    [Fact]
    public async Task GetTotal_Returns404_WhenOrderDoesNotExist()
    {
        var response = await _client.GetAsync("/api/orders/999/total");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Task 7 — server must price from the product table, not trust the client
    [Fact]
    public async Task Post_CreatesOrder_AndPricesItemsFromProductTable()
    {
        var payload = new
        {
            customerId = 4,
            orderDate = new DateTime(2026, 4, 1),
            items = new[]
            {
                new { productId = 1, quantity = 3 } // Wireless Mouse @ 25.99 -> 77.97
            }
        };

        var response = await _client.PostAsync("/api/orders", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await JsonHelpers.ReadAsync<OrderTotalDto>(response);
        Assert.NotNull(created);
        Assert.Equal(77.97m, created!.Total);
    }

    // Task 7
    [Fact]
    public async Task Post_Returns400_WhenProductDoesNotExist()
    {
        var payload = new
        {
            customerId = 1,
            orderDate = new DateTime(2026, 4, 1),
            items = new[] { new { productId = 999, quantity = 1 } }
        };

        var response = await _client.PostAsync("/api/orders", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Task 7
    [Fact]
    public async Task Post_Returns400_WhenQuantityIsNotPositive()
    {
        var payload = new
        {
            customerId = 1,
            orderDate = new DateTime(2026, 4, 1),
            items = new[] { new { productId = 1, quantity = 0 } }
        };

        var response = await _client.PostAsync("/api/orders", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Task 8 — Jan: 93.98 | Feb: 104.98 + 132.00 = 236.98 | Mar: 89.99 + 25.99 + 91.00 = 206.98
    [Fact]
    public async Task MonthlyReport_GroupsAndSumsByMonth_InChronologicalOrder()
    {
        var response = await _client.GetAsync("/api/orders/report/monthly");
        response.EnsureSuccessStatusCode();

        var report = await JsonHelpers.ReadAsync<List<MonthlyRevenueDto>>(response);

        Assert.NotNull(report);
        Assert.Equal(3, report!.Count);

        Assert.Equal(2026, report[0].Year);
        Assert.Equal(1, report[0].Month);
        Assert.Equal(93.98m, report[0].TotalRevenue);

        Assert.Equal(2, report[1].Month);
        Assert.Equal(236.98m, report[1].TotalRevenue);

        Assert.Equal(3, report[2].Month);
        Assert.Equal(206.98m, report[2].TotalRevenue);
    }

    private record OrderTotalDto(int OrderId, decimal Total);
    private record MonthlyRevenueDto(int Year, int Month, decimal TotalRevenue);
}
