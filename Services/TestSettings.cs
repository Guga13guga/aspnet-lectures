namespace Lectures.Services;

public class TestSettings
{
    /// <summary>False when results cannot be kept, so tests are not offered.</summary>
    public required bool Enabled { get; init; }

    public string? AdminPassword { get; init; }
}

public static class RateLimits
{
    public const string Forms = "forms";
}
