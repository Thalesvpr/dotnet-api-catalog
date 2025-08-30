using Domain.BaseAbstractions;
using FluentAssertions;

namespace UnitTests.Domain.BaseAbstractions;

public class BaseValueObjectTests
{
    private class TestValueObject : BaseValueObject
    {
        public string Value { get; }

        public TestValueObject(string value)
        {
            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
    
    [Fact]
    public void Given_TwoValueObjectsWithSameValues_When_CompareEquality_Then_ShouldBeEqual()
    {
        // Arrange
        var valueObject1 = new TestValueObject("same-value");
        var valueObject2 = new TestValueObject("same-value");

        // Act & Assert
        valueObject1.Should().Be(valueObject2);
        valueObject1.Equals(valueObject2).Should().BeTrue();
        (valueObject1 == valueObject2).Should().BeTrue();
        (valueObject1 != valueObject2).Should().BeFalse();
    }

}