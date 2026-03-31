using Microsoft.AspNetCore.Identity;

public class PasswordService
{
    private readonly PasswordHasher<string> _hasher = new();

    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty");

        return _hasher.HashPassword("user", password); // 👈 null না দিয়ে string দিলাম
    }

    public bool VerifyPassword(string hashedPassword, string password)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword) || string.IsNullOrWhiteSpace(password))
            return false;

        var result = _hasher.VerifyHashedPassword("user", hashedPassword, password);

        return result == PasswordVerificationResult.Success;
    }
}