using Microsoft.AspNetCore.Identity;

namespace SecureApplicationUser.Services
{
    public class PasswordService
    {
        private readonly PasswordHasher<string> _hasher = new();

        public string Hash(string password) =>
            _hasher.HashPassword("SafeVault", password);

        public bool Verify(string hash, string password) =>
            _hasher.VerifyHashedPassword("SafeVault", hash, password) == PasswordVerificationResult.Success;
    }
}
