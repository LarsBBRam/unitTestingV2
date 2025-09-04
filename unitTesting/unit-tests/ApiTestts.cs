using System.Diagnostics;
using System.Net;

public class ApiTests : IDisposable
{
    private readonly HttpClient _client = new() { BaseAddress = new Uri("http://localhost:5002") };

    [Fact]
    public async Task TestGetExpected200StatusCodeFromUserRepositoryAfterGetRequest()
    {
        // Given
        var result = await _client.GetAsync("/users");
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        // When

        // Then

        TestHelpers.AssertResponseWithGivenStatusCode(stopwatch, result, HttpStatusCode.OK);
    }

    [Fact]
    public async Task TestGetExpectedTypeFromUserRepositoryGetAfterSerialization()
    {
        var result = await _client.GetAsync("users");
        var stopwatch = Stopwatch.StartNew();
        await TestHelpers.AssertExpectedContent<List<User>>(stopwatch, result, HttpStatusCode.OK);
    }


    [Fact]
    public async Task TestGetExpectedBadRequestMissingHeaderCodeFromUserRepositoryPost()
    {
        var content = TestHelpers.GetJsonStringContent<User>(new User(8, "John", DateTime.UtcNow));
        var stopwatch = Stopwatch.StartNew();
        var result = await _client.PostAsync("users", content);

        TestHelpers.AssertResponseWithGivenStatusCode(stopwatch, result, HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("empty")]
    [InlineData(" ")]
    [InlineData("Absolutely valid api key")]
    [InlineData("Absolutely valid api key1")]
    [InlineData("Absolutely valid api key2")]
    public async Task TestNonViableApiKeysGetExpectedForbiddenResultFromUserRepositoryPost(string apiKey)
    {
        var content = TestHelpers.GetJsonStringContent<User>(new User(8, "John", DateTime.UtcNow));
        var stopwatch = Stopwatch.StartNew();
        var request = new HttpRequestMessage(HttpMethod.Post, "/users");
        request.Headers.Add("X-Api-Key", apiKey);
        request.Content = content;
        var result = await _client.SendAsync(request);

        TestHelpers.AssertResponseWithGivenStatusCode(stopwatch, result, HttpStatusCode.Forbidden);
    }
    internal record User(int Id, string Name, DateTime Added);

    public void Dispose()
    {
        _client.DeleteAsync("/reset").GetAwaiter().GetResult();
    }
}