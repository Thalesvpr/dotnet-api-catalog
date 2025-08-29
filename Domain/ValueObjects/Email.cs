using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public class Email
{

    public static string EmptyEmailError = "Email cannot be null or white space.*"; 
    public string Value { get; }
    
    public Email(string value)
    {
        Value = value;
    }
    
}