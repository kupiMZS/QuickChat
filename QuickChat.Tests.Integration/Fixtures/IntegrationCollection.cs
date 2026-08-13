using Xunit;

namespace QuickChat.Tests.Integration.Fixtures;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SqlServerFixture>
{
    // This class has no code, and is never created.
    // Its purpose is simply to be the anchor for the CollectionDefinition attribute.
}