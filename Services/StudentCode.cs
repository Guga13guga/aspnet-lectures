using System.Security.Cryptography;

namespace Lectures.Services;

public static class StudentCode
{
    // No 0/O or 1/I/L, so a code is easy to copy from paper.
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    public static string Create() => RandomNumberGenerator.GetString(Alphabet, 8);

    public static string Normalize(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();
}
