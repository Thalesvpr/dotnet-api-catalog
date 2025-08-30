using Domain.BaseAbstractions;
using FluentAssertions;

namespace UnitTests.Domain.BaseAbstractions;

public class BaseEntityTests
{
    private class TestEntity : BaseEntity
    {
    }
    
    [Fact]
    public void Given_NewEntity_When_Create_Then_ShouldAutoGenerateIdAndTimestamps()
    {
        // Act
        var entity = new TestEntity();

        // Assert
        entity.Id.Should().NotBeEmpty();
        entity.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.DeletedAt.Should().BeNull();
        entity.IsDeleted.Should().BeFalse();
    }
    
    [Fact]
    public void Given_Entity_When_Touch_Then_ShouldUpdateTimestamp()
    {
        // Arrange
        var entity = new TestEntity();
        var originalUpdatedAt = entity.UpdatedAt;
        Thread.Sleep(10); // Garantir diferença de tempo

        // Act
        entity.Touch();

        // Assert
        entity.UpdatedAt.Should().BeAfter(originalUpdatedAt);
        entity.CreatedAt.Should().Be(originalUpdatedAt); // CreatedAt não muda
    }
    [Fact]
    public void Given_Entity_When_SoftDelete_Then_ShouldMarkAsDeleted()
    {
        // Arrange
        var entity = new TestEntity();
    
        // Act
        entity.MarkAsDeleted();
    
        // Assert
        entity.DeletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.IsDeleted.Should().BeTrue();
    }
    [Fact]
    public void Given_DeletedEntity_When_Restore_Then_ShouldRestoreEntity()
    {
        // Arrange
        var entity = new TestEntity();
        entity.MarkAsDeleted();
    
        // Act
        entity.Restore();
    
        // Assert
        entity.DeletedAt.Should().BeNull();
        entity.IsDeleted.Should().BeFalse();
    }
    private class TestEntityWithId : BaseEntity
    {
        public TestEntityWithId(Guid id) : base(id) { }
    }
    [Fact]
    public void Given_TwoEntitiesWithSameId_When_CompareEquality_Then_ShouldBeEqual()
    {
        // Arrange
        var id = Guid.NewGuid();
        var entity1 = new TestEntityWithId(id);
        var entity2 = new TestEntityWithId(id);

        // Act & Assert
        entity1.Should().Be(entity2);
        entity1.Equals(entity2).Should().BeTrue();
        (entity1 == entity2).Should().BeTrue();
        (entity1 != entity2).Should().BeFalse();
    }
}