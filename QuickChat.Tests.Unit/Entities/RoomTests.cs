using FluentAssertions;
using QuickChat.Core.Entities;
using Xunit;

namespace QuickChat.Tests.Unit.Entities;

public class RoomTests
{
    [Fact]
    public void Room_Should_Have_Default_Values()
    {
        // Arrange & Act
        var room = new Room();

        // Assert
        room.Name.Should().BeEmpty();
        room.Description.Should().BeNull();
        room.IsPrivate.Should().BeFalse();
        room.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Room_Should_Set_Properties()
    {
        // Arrange
        var room = new Room
        {
            Name = "General",
            Description = "General discussion room",
            CreatedByUserId = 1,
            IsPrivate = false
        };

        // Assert
        room.Name.Should().Be("General");
        room.Description.Should().Be("General discussion room");
        room.CreatedByUserId.Should().Be(1);
        room.IsPrivate.Should().BeFalse();
    }

    [Fact]
    public void Room_Should_Have_Collections()
    {
        // Arrange & Act
        var room = new Room();

        // Assert
        room.Messages.Should().NotBeNull();
        room.Messages.Should().BeEmpty();
        room.UserRooms.Should().NotBeNull();
        room.UserRooms.Should().BeEmpty();
    }
}