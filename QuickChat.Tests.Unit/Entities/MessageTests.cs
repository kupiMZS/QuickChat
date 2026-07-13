using FluentAssertions;
using QuickChat.Core.Entities;
using Xunit;

namespace QuickChat.Tests.Unit.Entities;

public class MessageTests
{
    [Fact]
    public void Message_Should_Have_Default_Values()
    {
        // Arrange & Act
        var message = new Message();

        // Assert
        message.Content.Should().BeEmpty();
        message.IsDeleted.Should().BeFalse();
        message.SentAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Message_Should_Set_Properties()
    {
        // Arrange
        var message = new Message
        {
            Content = "Hello, World!",
            UserId = 1,
            RoomId = 1,
            IsDeleted = false
        };

        // Assert
        message.Content.Should().Be("Hello, World!");
        message.UserId.Should().Be(1);
        message.RoomId.Should().Be(1);
        message.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Message_Should_Have_Relationships()
    {
        // Arrange
        var user = new User { Id = 1, DisplayName = "Alice" };
        var room = new Room { Id = 1, Name = "General" };
        var message = new Message
        {
            Content = "Test message",
            User = user,
            Room = room,
            UserId = 1,
            RoomId = 1
        };

        // Assert
        message.User.Should().Be(user);
        message.Room.Should().Be(room);
        message.User.DisplayName.Should().Be("Alice");
        message.Room.Name.Should().Be("General");
    }
}