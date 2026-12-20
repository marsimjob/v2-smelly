using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Time.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Starter.Api.Features.Todos;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Starter.Tests.Features.Todos;


/// <summary>Starts the real API in memory, with its own throwaway SQLite file, and talks to it over HTTP.</summary>
public sealed class TodosApiTests : IClassFixture<TodosApiTests.ApiFactory>
{
    private readonly HttpClient _client;
    private readonly ApiFactory _factory;

    public TodosApiTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_then_get_returns_the_created_todo()
    {
        var created = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest("Write a test"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var todos = await _client.GetFromJsonAsync<List<TodoResponse>>("/api/todos");

        Assert.Contains(todos!, t => t.Title == "Write a test");
    }

    [Fact]
    public async Task Post_with_empty_title_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest(""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    [Trait("Krav", "AK-1.1")]
    public async Task Overdue_shows_yesterdays_todo_but_not_todays_at_nine()
    {
        // Klockan står redan på 09:00 svensk tid, den 20 december 2026
        await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest("Due today", new DateOnly(2026, 12, 20)));
        await _client.PostAsJsonAsync("/api/todos", new CreateTodoRequest("Due yesterday", new DateOnly(2026, 12, 19)));

        var overdue = await _client.GetFromJsonAsync<List<OverdueTodoResponse>>("/api/todos/overdue");

        Assert.Contains(overdue!, t => t.Title == "Due yesterday");
        Assert.DoesNotContain(overdue!, t => t.Title == "Due today");
    }

    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.Zero));

        private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"starter-test-{Guid.NewGuid()}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:Default", $"Data Source={_databasePath}");
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(Clock));
        }
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            File.Delete(_databasePath);
        }
    }
}
