using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// builder.Services.AddAuthentication();
// builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var users = new List<User>();

string[] names = [
    "Alice",
    "Benjamin",
    "Clara",
    "David",
    "Elena",
    "Felix",
    "Gabriella",
    "Henry",
    "Isabella",
    "James",
    "Katrina",
    "Liam",
    "Maya",
    "Noah",
    "Olivia",
    "Patrick",
    "Quinn",
    "Sophia",
    "Thomas",
    "Victoria"
];

void FillUsers() => users = [.. Enumerable.Range(1, 5).Select(i => new User(i, names[Random.Shared.Next() % names.Length], DateTime.UtcNow))];


app.MapPost("/users", ([FromHeader(Name = "X-Api-Key")] string apiKey, User user) =>
{
    if (apiKey != "SecretKey") return Results.Unauthorized();
    if (users.Any(u => u.Id == user.Id)) return Results.BadRequest();
    users.Add(user);
    return Results.Ok();
});

app.MapGet("/users", () => users);

app.MapPut("/users", (User user) =>
{
    users.RemoveAll(u => u.Id == user.Id);
    users.Add(user);
    return Results.Ok(user);
});

app.MapDelete("/users", (int userId) => Results.Ok(users.RemoveAll(u => u.Id == userId)));

app.MapDelete("/reset", () =>
{
    FillUsers();
    return Results.NoContent();
});

FillUsers();

// app.UseAuthentication();
// app.UseAuthorization();

app.Run();
internal record User(int Id, string Name, DateTime Added);
