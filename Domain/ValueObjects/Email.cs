using System.Text.RegularExpressions;
using Domain.BaseAbstractions;

namespace Domain.ValueObjects;

public class Email : BaseValueObject
{

    public static string EmptyEmailError = "Email cannot be null or white space.*"; 
    public static string InvalidEmailError = "Email format is invalid.*";
    public string Value { get; }
    
    public Email(string value)
    {
        ValidateEmail(value);
        Value = value;
    }
    
    private static void ValidateEmail(string value)
    {
        ValidateNotEmpty(value);
        ValidateFormat(value);
    }
    
    private static void ValidateNotEmpty(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(EmptyEmailError, nameof(value));
    }

    private static void ValidateFormat(string value)
    {
        if (!value.Contains("@")) throw new ArgumentException(InvalidEmailError, nameof(value));
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}