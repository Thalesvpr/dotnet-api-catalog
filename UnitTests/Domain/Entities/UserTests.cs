using Domain;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentAssertions;

namespace UnitTests.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Given_ValidEmailAndPassword_When_CreateUser_Then_ShouldCreateSuccessfully()
    {
        // Arrange
        var email = new Email("user@domain.com");
        var password = new Password("senha123");
    
        // Act
        var user = new User(email, password);
    
        // Assert
        user.Email.Should().Be(email);
        user.Password.Should().Be(password);
        user.Role.Should().Be(UserRole.User);
    }
}