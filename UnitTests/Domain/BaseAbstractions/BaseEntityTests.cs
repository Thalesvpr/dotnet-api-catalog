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
    
}