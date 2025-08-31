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
    [Fact]
    public void Given_User_When_SetRoleToAdmin_Then_ShouldHaveAdminRole()
    {
        // Arrange
        var user = new User(new Email("user@domain.com"), new Password("senha123"));
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10);
    
        // Act
        user.SetRole(UserRole.Admin);
    
        // Assert
        user.Role.Should().Be(UserRole.Admin);
        user.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }
    [Fact]
    public void Given_User_When_ChangePassword_Then_ShouldUpdatePassword()
    {
        // Arrange
        var user = new User(new Email("user@domain.com"), new Password("senha123"));
        var newPassword = new Password("novasenha456");
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10);
    
        // Act
        user.ChangePassword(newPassword);
    
        // Assert
        user.Password.Should().Be(newPassword);
        user.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }
    [Fact]
    public void Given_User_When_IsAdmin_Then_ShouldReturnCorrectly()
    {
        // Arrange
        var user = new User(new Email("user@domain.com"), new Password("senha123"));
        var admin = new User(new Email("admin@domain.com"), new Password("senha123"));
        admin.SetRole(UserRole.Admin);
    
        // Act & Assert
        user.IsAdmin().Should().BeFalse();
        admin.IsAdmin().Should().BeTrue();
    }
    [Fact]
    public void Given_User_When_Deactivate_Then_ShouldMarkAsDeleted()
    {
        // Arrange
        var user = new User(new Email("user@domain.com"), new Password("senha123"));
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10);
    
        // Act
        user.Deactivate();
    
        // Assert
        user.IsDeleted.Should().BeTrue();
        user.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }
}