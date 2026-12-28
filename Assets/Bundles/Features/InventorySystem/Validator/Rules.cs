/// <summary>
/// ? Each rule if not followed, will throw an error, error severity is
/// ? described by this enum.
/// </summary>
public enum ErrorSeverity
{
    Order, // Low severity, involves syntax errors and typing mistakes
    Warning, // Uncompiled fields
    Error, // Invalid Values
    Critical, // Problems with underlying structure of the database
}

/// <summary>
/// ? Interface that every validator rule needs to inherit from
/// </summary>
public interface IISValidatorRule
{
    public ErrorSeverity severity { get; set; }

    public void ProcessRule();
}

