using System;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyDoAnNhanh.Helpers
{
    /// <summary>
    /// Helper class for password hashing using SHA256
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Hash a password using SHA256
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <returns>SHA256 hashed password</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password), "Password cannot be null or empty");
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert password to bytes
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                
                // Compute hash
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);
                
                // Convert to hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                
                return sb.ToString();
            }
        }

        /// <summary>
        /// Verify if a plain text password matches a hashed password
        /// </summary>
        /// <param name="plainPassword">Plain text password to verify</param>
        /// <param name="hashedPassword">Hashed password to compare against</param>
        /// <returns>True if passwords match, false otherwise</returns>
        public static bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(hashedPassword))
            {
                return false;
            }

            string hashedInput = HashPassword(plainPassword);
            return hashedInput.Equals(hashedPassword, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get the default password hash for "123456"
        /// Used for password reset
        /// </summary>
        /// <returns>Hashed value of "123456"</returns>
        public static string GetDefaultPasswordHash()
        {
            return HashPassword("123456");
        }
    }
}
