using Microsoft.AspNetCore.DataProtection;

namespace SecureApplicationUser.Security
{
    public class SecretCryptoService
    {
        private readonly IDataProtector _protector;

        public SecretCryptoService(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("SafeVault.SecretItem.v1");
        }

        public string Encrypt(string plaintext) => _protector.Protect(plaintext);
        public string Decrypt(string ciphertext) => _protector.Unprotect(ciphertext);
    }
}
