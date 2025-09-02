using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.BaseAbstractions;
using FluentAssertions;
using UnitTests.Infrastructure.Data;

namespace UnitTests.Infrastructure.BaseAbstractions;

public class BaseRepositoryTests
{
    [Fact]
    public async Task Given_ValidEntity_When_AddAsync_Then_ShouldReturnSameEntity()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var email = new Email("test@domain.com");
        var password = new Password("senha123");
        var user = new User(email, password);
    
        // Act
        var result = await repository.AddAsync(user);
    
        // Assert
        result.Should().Be(user);
        result.Id.Should().NotBeEmpty();
        result.Email.Should().Be(email);
        result.Password.Should().Be(password);
    
    }
}