using Domain.Entities;
using Domain.ValueObjects;
using Domain.Enums;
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

    [Fact]
    public async Task Given_ExistingEntityId_When_GetByIdAsync_Then_ShouldReturnEntity()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        // Act
        var result = await repository.GetByIdAsync(user.Id);
        
        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Value.Should().Be("test@domain.com");
    }

    [Fact]
    public async Task Given_NonExistentId_When_GetByIdAsync_Then_ShouldReturnNull()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var nonExistentId = Guid.NewGuid();
        
        // Act
        var result = await repository.GetByIdAsync(nonExistentId);
        
        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Given_DeletedEntity_When_GetByIdAsync_Then_ShouldReturnNull()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        user.MarkAsDeleted();
        
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        // Act
        var result = await repository.GetByIdAsync(user.Id);
        
        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Given_MultipleEntities_When_GetAllAsync_Then_ShouldReturnAllNonDeleted()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        
        var user1 = new User(new Email("user1@domain.com"), new Password("senha123"));
        var user2 = new User(new Email("user2@domain.com"), new Password("senha456"));
        var user3 = new User(new Email("user3@domain.com"), new Password("senha789"));
        user3.MarkAsDeleted(); // Este deve ser filtrado
        
        await repository.AddAsync(user1);
        await repository.AddAsync(user2);
        await repository.AddAsync(user3);
        await context.SaveChangesAsync();
        
        // Act
        var result = await repository.GetAllAsync();
        
        // Assert
        result.Should().HaveCount(2); // Apenas user1 e user2
        result.Should().Contain(u => u.Id == user1.Id);
        result.Should().Contain(u => u.Id == user2.Id);
        result.Should().NotContain(u => u.Id == user3.Id);
    }

    [Fact]
    public async Task Given_NoEntities_When_GetAllAsync_Then_ShouldReturnEmptyCollection()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        
        // Act
        var result = await repository.GetAllAsync();
        
        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_ExistingEntity_When_UpdateAsync_Then_ShouldUpdateAndTouchTimestamp()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10); // Garantir diferença de tempo
        
        // Act
        user.SetRole(UserRole.Admin);
        var result = await repository.UpdateAsync(user);
        
        // Assert
        result.Should().Be(user);
        result.Role.Should().Be(UserRole.Admin);
        result.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public async Task Given_DetachedEntity_When_UpdateAsync_Then_ShouldUpdateSuccessfully()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        var userId = user.Id;
        
        // Clear context and get fresh entity to simulate detached scenario
        context.ChangeTracker.Clear();
        var detachedUser = await repository.GetByIdAsync(userId);
        detachedUser!.SetRole(UserRole.Admin);
        
        // Act
        var result = await repository.UpdateAsync(detachedUser);
        await context.SaveChangesAsync();
        
        // Assert
        result.Role.Should().Be(UserRole.Admin);
        
        // Verify in database
        var updatedUser = await repository.GetByIdAsync(userId);
        updatedUser!.Role.Should().Be(UserRole.Admin);
    }

    [Fact]
    public async Task Given_ExistingEntityId_When_DeleteAsync_Then_ShouldMarkAsDeleted()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        // Act
        await repository.DeleteAsync(user.Id);
        await context.SaveChangesAsync();
        
        // Assert - Entity deve estar marcada como deletada
        var deletedUser = await context.Set<User>().FindAsync(user.Id);
        
        deletedUser.Should().NotBeNull();
        deletedUser!.IsDeleted.Should().BeTrue();
        deletedUser.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        
        // E não deve aparecer em consultas normais
        var normalQuery = await repository.GetByIdAsync(user.Id);
        normalQuery.Should().BeNull();
    }

    [Fact]
    public async Task Given_NonExistentId_When_DeleteAsync_Then_ShouldThrowException()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var nonExistentId = Guid.NewGuid();
        
        // Act & Assert
        var action = async () => await repository.DeleteAsync(nonExistentId);
        
        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Entity with ID {nonExistentId} not found*");
    }

    [Fact]
    public async Task Given_AlreadyDeletedEntity_When_DeleteAsync_Then_ShouldThrowException()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        var user = new User(new Email("test@domain.com"), new Password("senha123"));
        user.MarkAsDeleted();
        
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        // Act & Assert
        var action = async () => await repository.DeleteAsync(user.Id);
        
        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Entity with ID {user.Id} not found*");
    }

    [Fact]
    public async Task Given_Repository_When_CallMultipleMethods_Then_ShouldWorkTogether()
    {
        // Arrange
        using var context = InMemoryDbContext.Create();
        var repository = new BaseRepository<User>(context);
        
        // Act & Assert - Integration test
        var user = new User(new Email("integration@test.com"), new Password("senha123"));
        
        // Add
        await repository.AddAsync(user);
        await context.SaveChangesAsync();
        
        // Get
        var retrieved = await repository.GetByIdAsync(user.Id);
        retrieved.Should().NotBeNull();
        
        // Update
        retrieved!.SetRole(UserRole.Admin);
        await repository.UpdateAsync(retrieved);
        await context.SaveChangesAsync();
        
        // Verify update
        var updated = await repository.GetByIdAsync(user.Id);
        updated!.Role.Should().Be(UserRole.Admin);
        
        // Get all
        var all = await repository.GetAllAsync();
        all.Should().Contain(u => u.Id == user.Id);
        
        // Delete
        await repository.DeleteAsync(user.Id);
        await context.SaveChangesAsync();
        
        // Verify deletion
        var deleted = await repository.GetByIdAsync(user.Id);
        deleted.Should().BeNull();
    }
}