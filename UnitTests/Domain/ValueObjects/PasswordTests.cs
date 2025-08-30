using Domain.ValueObjects;
using FluentAssertions;

namespace UnitTests.Domain.ValueObjects;

public class PasswordTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Given_NullEmptyOrWhitespace_When_Create_Then_ShouldThrowArgumentException(string input)
    {
        // Act
        Action action = () => new Password(input);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Password cannot be null or white space.*")
            .Which.ParamName.Should().Be("value");
    }
}