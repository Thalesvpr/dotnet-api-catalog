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
            .WithMessage(Password.EmptyPasswordError)
            .Which.ParamName.Should().Be("value");
    }
    [Theory]
    [InlineData("1")]
    [InlineData("12")]
    [InlineData("123")]
    [InlineData("1234")]
    [InlineData("12345")]
    public void Given_PasswordTooShort_When_Create_Then_ShouldThrowArgumentException(string input)
    {
        // Act
        Action action = () => new Password(input);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Password must be at least 6 characters long.*")
            .Which.ParamName.Should().Be("value");
    }
    [Fact]
    public void Given_PasswordTooLong_When_Create_Then_ShouldThrowArgumentException()
    {
        // Arrange
        var input = new string('a', 101); // 101 caracteres

        // Act
        Action action = () => new Password(input);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Password cannot exceed 100 characters.*")
            .Which.ParamName.Should().Be("value");
    }
}