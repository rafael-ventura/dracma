namespace Dracma.Shared.Redaction;

public enum RedactMode { Mask, Last4, Hash, Omit }

[AttributeUsage(AttributeTargets.Property)]
public sealed class RedactAttribute(RedactMode mode) : Attribute
{
    public RedactMode Mode { get; } = mode;
}
