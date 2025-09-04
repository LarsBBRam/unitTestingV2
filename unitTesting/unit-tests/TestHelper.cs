using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;

public static class TestHelpers
{
    private const string _jsonMediaType = "application/json";
    private const int _expectedMaxElapsedMilliseconds = 1000;

    private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public static void AssertResponseWithGivenStatusCode(Stopwatch stopwatch, HttpResponseMessage response, HttpStatusCode expectedCode)
    {
        Assert.Equal(expectedCode, response.StatusCode);
        Assert.True(stopwatch.ElapsedMilliseconds < _expectedMaxElapsedMilliseconds);
    }

    public static void AssertContentIsOfSpesifiedType<T>(Stopwatch stopwatch, HttpResponseMessage response, HttpStatusCode expectedCode, T content)
    {
        AssertResponseWithGivenStatusCode(stopwatch, response, expectedCode);
        Assert.IsType<T>(content);
    }
    public static async Task AssertExpectedContent<T>(Stopwatch stopwatch, HttpResponseMessage response, HttpStatusCode expectedCode)
    {
        Assert.Equal(_jsonMediaType, response.Content.Headers.ContentType?.MediaType);
        var content = await JsonSerializer.DeserializeAsync<T>(await response.Content.ReadAsStreamAsync());
        AssertContentIsOfSpesifiedType(stopwatch, response, expectedCode, content);

    }


    public static StringContent GetJsonStringContent<T>(T model) => new(JsonSerializer.Serialize(model), Encoding.UTF8, _jsonMediaType);
}