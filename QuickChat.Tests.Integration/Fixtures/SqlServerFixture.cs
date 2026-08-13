using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;
using Xunit;

namespace QuickChat.Tests.Integration.Fixtures;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private const string TestPassword = "QuickChat_Test_2026!";
    private const string DatabaseName = "QuickChatTestDb";

    public MsSqlContainer Container { get; } =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword(TestPassword)
            .WithEnvironment("ACCEPT_EULA", "Y")
            // Avoid pulling the Ryuk helper image. DisposeAsync still removes
            // this explicitly managed container when the collection finishes.
            .WithCleanUp(false)
            .Build();

    public string ConnectionString =>
        Container.GetConnectionString().Replace("Database=master", $"Database={DatabaseName}");

    public async Task InitializeAsync()
    {
        await Container.StartAsync();

        await using var connection = new SqlConnection(Container.GetConnectionString());
        await connection.OpenAsync();

        await using var command = new SqlCommand($"CREATE DATABASE [{DatabaseName}]", connection);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DisposeAsync()
    {
        await Container.DisposeAsync().AsTask();
    }
}
