using Domain.ValueObjects;
using FluentAssertions;

namespace UnitTests.Domain.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Given_NullEmptyOrWhitespace_When_Create_Then_ShouldThrowArgumentException(string input)
    {
        // Act
        Action action = () => new Email(input); // ! só pra silenciar warning

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage(Email.EmptyEmailError)
            .Which.ParamName.Should().Be("value");
    }
    
    [Fact]
    public void Given_InvalidEmail_When_Create_Then_ShouldThrowArgumentException()
    {
        var input = "invalid-email";
    
        Action action = () => new Email(input);
    
        action.Should().Throw<ArgumentException>()
            .WithMessage(Email.InvalidEmailError)
            .Which.ParamName.Should().Be("value");
    }
    
    [Fact]
    public void Given_ValidEmail_When_Create_Then_ShouldCreateEmailSuccessfully()
    {
        var input = "thalesvpereira017@gmail.com";
        ;
        var result = new Email(input);
    
        result.Value.Should().Be(input);
    }
}