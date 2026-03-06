using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace net.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int Iterations = 10000;
        private const int SaltSize  = 16;
        private const int HashSize  = 32;

        public string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = KeyDerivation.Pbkdf2(
                password:       password,
                salt:           salt,
                prf:            KeyDerivationPrf.HMACSHA256,
                iterationCount: Iterations,
                numBytesRequested: HashSize);

            return $"{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        public bool Verify(string password, string storedHash)
        {
            string[] parts = storedHash.Split(':');
            if (parts.Length != 3) return false;
            if (!int.TryParse(parts[0], out int iterations)) return false;

            byte[] salt         = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);

            byte[] actualHash = KeyDerivation.Pbkdf2(
                password:       password,
                salt:           salt,
                prf:            KeyDerivationPrf.HMACSHA256,
                iterationCount: iterations,
                numBytesRequested: expectedHash.Length);

            // Constant-time comparison to prevent timing attacks
            if (actualHash.Length != expectedHash.Length) return false;
            uint diff = 0;
            for (int i = 0; i < actualHash.Length; i++)
            {
                diff |= (uint)(actualHash[i] ^ expectedHash[i]);
            }
            return diff == 0;
        }
    }
}
