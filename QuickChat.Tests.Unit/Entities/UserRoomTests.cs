using FluentAssertions;
using QuickChat.Core.Entities;
using Xunit;

namespace QuickChat.Tests.Unit.Entities;

public class UserRoomTests
{
    [Fact]
    public void UserRoom_Should_Have_Default_Values()
    {
        // Arrange & Act
        var userRoom = new UserRoom();

        // Assert
        userRoom.JoinedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        userRoom.LastReadAt.Should().BeNull();
    }

    [Fact]
    public void UserRoom_Should_Set_Properties()
    {
        // Arrange
        var userRoom = new UserRoom
        {
            UserId = 1,
            RoomId = 2,
            LastReadAt = DateTime.UtcNow.AddMinutes(-5)
        };

        // Assert
        userRoom.UserId.Should().Be(1);
        userRoom.RoomId.Should().Be(2);
        userRoom.LastReadAt.Should().NotBeNull();
        userRoom.LastReadAt.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(-5), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void UserRoom_Should_Have_Relationships()
    {
        // Arrange
        var user = new User { Id = 1, DisplayName = "Alice" };
        var room = new Room { Id = 1, Name = "General" };
        var userRoom = new UserRoom
        {
            User = user,
            Room = room,
            UserId = 1,
            RoomId = 1
        };

        // Assert
        userRoom.User.Should().Be(user);
        userRoom.Room.Should().Be(room);
        userRoom.User.DisplayName.Should().Be("Alice");
        userRoom.Room.Name.Should().Be("General");
    }
}