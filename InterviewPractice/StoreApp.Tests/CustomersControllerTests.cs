using System.Net;
using Xunit;

namespace StoreApp.Tests;

public class CustomersControllerTests : IDisposable
{
    private readonly StoreAppFactory _factory = new();
    private readonly HttpClient _client;

    public CustomersControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    // Task 4
    // Alice (customer 1) has two orders:
    //   Order 1 (Jan 15): 2x Wireless Mouse (25.99) + 1x Pragmatic Programmer (42.00) = 93.98
    //   Order 2 (Mar 2):  1x Mechanical Keyboard (89.99) = 89.99
    [Fact]
    public async Task GetOrders_ReturnsOrdersWithItemsAndTotals()
    {
        var response = await _client.GetAsync("/api/customers/1/orders");
        response.EnsureSuccessStatusCode();

        var orders = await JsonHelpers.ReadAsync<List<OrderDto>>(response);

        Assert.NotNull(orders);
        Assert.Equal(2, orders!.Count);

        var order1 = orders.Single(o => o.OrderId == 1);
        Assert.Equal(93.98m, order1.Total);
        Assert.Equal(2, order1.Items.Count);

        var order2 = orders.Single(o => o.OrderId == 2);
        Assert.Equal(89.99m, order2.Total);
        Assert.Single(order2.Items);
    }

    // Task 4
    [Fact]
    public async Task GetOrders_Returns404_WhenCustomerDoesNotExist()
    {
        var response = await _client.GetAsync("/api/customers/999/orders");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Task 5
    // Total spent: Bob 195.98, Alice 183.97, Carla 132.00, David 25.99
    [Fact]
    public async Task TopSpenders_DefaultsToTopThree_OrderedDescending()
    {
        var response = await _client.GetAsync("/api/customers/top-spenders");
        response.EnsureSuccessStatusCode();

        var top = await JsonHelpers.ReadAsync<List<TopSpenderDto>>(response);

        Assert.NotNull(top);
        Assert.Equal(3, top!.Count);
        Assert.Equal("Bob Smith", top[0].CustomerName);
        Assert.Equal(195.98m, top[0].TotalSpent);
        Assert.Equal("Alice Johnson", top[1].CustomerName);
        Assert.Equal("Carla Diaz", top[2].CustomerName);
    }

    // Task 5
    [Fact]
    public async Task TopSpenders_RespectsCountParameter()
    {
        var response = await _client.GetAsync("/api/customers/top-spenders?count=1");
        response.EnsureSuccessStatusCode();

        var top = await JsonHelpers.ReadAsync<List<TopSpenderDto>>(response);

        Assert.NotNull(top);
        Assert.Single(top!);
        Assert.Equal("Bob Smith", top![0].CustomerName);
    }

    private record OrderItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
    private record OrderDto(int OrderId, DateTime OrderDate, decimal Total, List<OrderItemDto> Items);
    private record TopSpenderDto(int CustomerId, string CustomerName, decimal TotalSpent);
}
