using Domain.BaseAbstractions;

namespace Domain.ValueObjects;

public class Password : BaseValueObject
{
    public static string EmptyPasswordError = "Password cannot be null or white space.*";
    public string Value { get; }
    
    public Password(string value)
    {
        ValidatePassword(value);
        Value = value;
    }
    
    private void ValidatePassword(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(EmptyPasswordError, nameof(value));
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}