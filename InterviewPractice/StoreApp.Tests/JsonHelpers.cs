using System.Net.Http.Json;
using System.Text.Json;

namespace StoreApp.Tests;

internal static class JsonHelpers
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<T?> ReadAsync<T>(HttpResponseMessage response)
    {
        var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(stream, Options);
    }

    public static HttpContent ToJsonContent(object value) => JsonContent.Create(value);
}
