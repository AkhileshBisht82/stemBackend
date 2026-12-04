using System.Security.Cryptography;
using System.Text;

namespace STEMApp.Application.Services
{
    public static class UserPasswordHasher
    {
        private const int Iterations = 310_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string HashPrefix = "pbkdf2-sha256";
        private const string LegacySalt = "STEM_SALT_2026";

        public static string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{HashPrefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string passwordHash)
        {
            if (passwordHash.StartsWith($"{HashPrefix}$", StringComparison.Ordinal))
            {
                var parts = passwordHash.Split('$');
                if (parts.Length != 4
                    || !int.TryParse(parts[1], out var iterations)
                    || iterations is < 100_000 or > 1_000_000)
                    return false;

                try
                {
                    var salt = Convert.FromBase64String(parts[2]);
                    var expectedHash = Convert.FromBase64String(parts[3]);
                    if (salt.Length != SaltSize || expectedHash.Length != HashSize)
                        return false;

                    var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
                    return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            using var sha = SHA256.Create();
            var legacyHash = sha.ComputeHash(Encoding.UTF8.GetBytes(password + LegacySalt));
            try
            {
                return CryptographicOperations.FixedTimeEquals(legacyHash, Convert.FromBase64String(passwordHash));
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool NeedsUpgrade(string passwordHash)
        {
            return !passwordHash.StartsWith($"{HashPrefix}$", StringComparison.Ordinal);
        }
    }
}
