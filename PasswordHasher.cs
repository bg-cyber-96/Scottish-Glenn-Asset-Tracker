// References
// Microsoft (no date) Rfc2898DeriveBytes Class, Microsoft Learn.
// Available at: https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Scottish_Glen_Asset_Tracking
{
    // Creates and checks salted password hashes using PBKDF2 with SHA-256
    internal static class PasswordHasher
    {
        private const int SaltSize = 16;        // 128-bit random salt
        private const int HashSize = 32;        // 256-bit hash
        private const int Iterations = 100000;  // slows down guessing attacks

        // Turns a plain password into a string that is safe to store
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = DeriveHash(password, salt, Iterations, HashSize);

            return Iterations + "." +
                   Convert.ToBase64String(salt) + "." +
                   Convert.ToBase64String(hash);
        }

        // Checks a typed password against a stored hash
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split('.');

            if (parts.Length != 3 ||
                !int.TryParse(parts[0], out int iterations))
            {
                return false;
            }

            byte[] salt;
            byte[] expectedHash;

            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expectedHash = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualHash =
                DeriveHash(password, salt, iterations, expectedHash.Length);

            return FixedTimeEquals(actualHash, expectedHash);
        }

        private static byte[] DeriveHash(
            string password, byte[] salt, int iterations, int length)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(length);
            }
        }

        // Compares every byte, so the time taken doesn't reveal
        // how much of the hash matched
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int difference = 0;

            for (int i = 0; i < a.Length; i++)
            {
                difference |= a[i] ^ b[i];
            }

            return difference == 0;
        }
    }
}
