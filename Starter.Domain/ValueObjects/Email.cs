using OneOf;

namespace Starter.Domain.ValueObjects;

public class Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static OneOf<Email, InvalidEmail> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new InvalidEmail("Email cannot be empty.");
        }

        value = value.Trim();

        if (!value.Contains('@'))
        {
            return new InvalidEmail("Email must contain '@' symbol.");
        }

        var idx = value.IndexOf('@');
        if (idx == 0 || idx == value.Length - 1)
        {
            return new InvalidEmail("Email must have characters before and after '@' symbol.");
        }

        return new Email(value.ToLowerInvariant());
    }
}

public sealed record InvalidEmail(string Message);
