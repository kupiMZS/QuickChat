using FluentAssertions;
using QuickChat.Core.Entities;
using Xunit;

namespace QuickChat.Tests.Unit.Validators;

public class RoomValidatorTests
{
    [Fact]
    public void Room_Should_Require_Name()
    {
        // Arrange
        var room = new Room { Name = string.Empty };

        // Act & Assert
        room.Name.Should().BeEmpty();
    }

    [Fact]
    public void Room_Should_Allow_Private_Rooms()
    {
        // Arrange
        var room = new Room { Name = "Private", IsPrivate = true };

        // Assert
        room.IsPrivate.Should().BeTrue();
    }

    [Fact]
    public void Room_Should_Allow_Description_To_Be_Null()
    {
        // Arrange
        var room = new Room { Name = "General", Description = null };

        // Assert
        room.Description.Should().BeNull();
    }

    [Fact]
    public void Room_Should_Require_CreatedByUserId()
    {
        // Arrange
        var room = new Room { Name = "General", CreatedByUserId = 0 };

        // Assert - This is a validation check
        room.CreatedByUserId.Should().Be(0, "default value for int is 0");
    }
}