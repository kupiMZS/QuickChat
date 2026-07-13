using FluentAssertions;
using QuickChat.Core.Entities;
using Xunit;

namespace QuickChat.Tests.Unit;

public class UserTests
{
    [Fact]
    public void User_Should_Have_Default_Values()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.DisplayName.Should().BeEmpty();
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.IsOnline.Should().BeFalse();
    }

    [Fact]
    public void User_Should_Set_Properties()
    {
        // Arrange
        var user = new User
        {
            DisplayName = "Alice",
            Email = "alice@example.com",
            UserName = "alice",
            IsOnline = true
        };

        // Assert
        user.DisplayName.Should().Be("Alice");
        user.Email.Should().Be("alice@example.com");
        user.UserName.Should().Be("alice");
        user.IsOnline.Should().BeTrue();
    }
}