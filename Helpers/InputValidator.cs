using System;
using System.Text.RegularExpressions;

namespace Grocery_Management_System.Helpers
{
    /// <summary>
    /// Centralised input-validation helpers used across all forms.
    /// </summary>
    internal static class InputValidator
    {
        // Matches basic email format: something@domain.tld
        private static readonly Regex EmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        /// <summary>Returns true if the string is a well-formed e-mail address.</summary>
        public static bool IsValidEmail(string email) =>
            !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);

        /// <summary>Returns true when <paramref name="value"/> can be parsed as a positive decimal.</summary>
        public static bool IsPositiveDecimal(string value, out decimal result)
        {
            result = 0;
            return decimal.TryParse(value, out result) && result > 0;
        }

        /// <summary>Returns true when <paramref name="value"/> can be parsed as a non-negative integer.</summary>
        public static bool IsNonNegativeInt(string value, out int result)
        {
            result = 0;
            return int.TryParse(value, out result) && result >= 0;
        }

        /// <summary>
        /// Password must be at least 6 characters.
        /// Returns an error message, or null when valid.
        /// </summary>
        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password cannot be empty.";
            if (password.Length < 6)
                return "Password must be at least 6 characters.";
            return null;
        }
    }
}
