using System.Net;
using Xunit;

namespace StoreApp.Tests;

public class ProductsControllerTests : IDisposable
{
    private readonly StoreAppFactory _factory = new();
    private readonly HttpClient _client;

    public ProductsControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    // Task 1
    [Fact]
    public async Task GetAll_ReturnsAllEightSeededProducts()
    {
        var response = await _client.GetAsync("/api/products");
        response.EnsureSuccessStatusCode();

        var products = await JsonHelpers.ReadAsync<List<ProductDto>>(response);

        Assert.NotNull(products);
        Assert.Equal(8, products!.Count);
    }

    // Task 1
    [Fact]
    public async Task GetAll_FiltersByCategoryId()
    {
        // Category 2 = Books: Pragmatic Programmer, Clean Code, Design Patterns
        var response = await _client.GetAsync("/api/products?categoryId=2");
        response.EnsureSuccessStatusCode();

        var products = await JsonHelpers.ReadAsync<List<ProductDto>>(response);

        Assert.NotNull(products);
        Assert.Equal(3, products!.Count);
        Assert.All(products, p => Assert.Equal("Books", p.CategoryName));
    }

    // Task 2
    [Fact]
    public async Task GetById_ReturnsProduct_WhenItExists()
    {
        var response = await _client.GetAsync("/api/products/2");
        response.EnsureSuccessStatusCode();

        var product = await JsonHelpers.ReadAsync<ProductDto>(response);

        Assert.NotNull(product);
        Assert.Equal("Mechanical Keyboard", product!.Name);
        Assert.Equal(89.99m, product.Price);
        Assert.Equal("Electronics", product.CategoryName);
    }

    // Task 2
    [Fact]
    public async Task GetById_Returns404_WhenProductDoesNotExist()
    {
        var response = await _client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Task 3
    [Fact]
    public async Task Post_CreatesProduct_WhenValid()
    {
        var payload = new { name = "Desk Lamp", price = 19.99m, categoryId = 3 };

        var response = await _client.PostAsync("/api/products", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await JsonHelpers.ReadAsync<ProductDto>(response);
        Assert.NotNull(created);
        Assert.Equal("Desk Lamp", created!.Name);
        Assert.True(created.Id > 0);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        getResponse.EnsureSuccessStatusCode();
    }

    // Task 3
    [Fact]
    public async Task Post_Returns400_WhenPriceIsNotPositive()
    {
        var payload = new { name = "Broken Item", price = 0m, categoryId = 1 };

        var response = await _client.PostAsync("/api/products", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Task 3
    [Fact]
    public async Task Post_Returns400_WhenCategoryDoesNotExist()
    {
        var payload = new { name = "Mystery Item", price = 9.99m, categoryId = 999 };

        var response = await _client.PostAsync("/api/products", JsonHelpers.ToJsonContent(payload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private record ProductDto(int Id, string Name, decimal Price, string CategoryName);
}
