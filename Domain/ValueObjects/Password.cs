using Domain.BaseAbstractions;

namespace Domain.ValueObjects;

public class Password : BaseValueObject
{
    public static string EmptyPasswordError = "Password cannot be null or white space.*";
    public static string TooShortPasswordError = "Password must be at least 6 characters long.*";
    public static string TooLongPasswordError = "Password cannot exceed 100 characters.*";
    
    public string Value { get; }
    
    public Password(string value)
    {
        ValidatePassword(value);
        Value = value;
    }
    
    private static void ValidatePassword(string value)
    {
        ValidateNotEmpty(value);
        ValidateMinLength(value);
        ValidateMaxLength(value);
    }
    
    private static void ValidateNotEmpty(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(EmptyPasswordError, nameof(value));
    }

    private static void ValidateMinLength(string value)
    {
        if (value.Length < 6)
            throw new ArgumentException(TooShortPasswordError, nameof(value));
    }
    
    private static void ValidateMaxLength(string value)
    {
        if (value.Length > 100)
            throw new ArgumentException(TooLongPasswordError, nameof(value));
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}