using System;
using System.Security.Cryptography;
using System.Text;

namespace Grocery_Management_System.Helpers
{
    /// <summary>
    /// Provides password hashing and verification using SHA-256.
    /// Passwords are never stored or compared in plain text.
    /// </summary>
    internal static class PasswordHelper
    {
        /// <summary>
        /// Returns the SHA-256 hex digest of the given plain-text password.
        /// </summary>
        public static string Hash(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Password cannot be empty.", nameof(plainText));

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                StringBuilder sb = new StringBuilder(64);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Constant-time comparison to prevent timing attacks.
        /// </summary>
        public static bool Verify(string plainText, string storedHash)
        {
            if (string.IsNullOrEmpty(plainText) || string.IsNullOrEmpty(storedHash))
                return false;

            string inputHash = Hash(plainText);

            // XOR every character so the loop never short-circuits
            int diff = inputHash.Length ^ storedHash.Length;
            int len = Math.Min(inputHash.Length, storedHash.Length);
            for (int i = 0; i < len; i++)
                diff |= inputHash[i] ^ storedHash[i];

            return diff == 0;
        }
    }
}
