using QuickChat.Tests.Integration.Fixtures;
using Xunit;

namespace QuickChat.Tests.Integration;

[Collection("Integration")]
public abstract class BaseIntegrationTest : IAsyncLifetime
{
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected BaseIntegrationTest(SqlServerFixture fixture)
    {
        Factory = new CustomWebApplicationFactory(fixture.ConnectionString);
        Client = Factory.CreateClient();
    }

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
    }
}
