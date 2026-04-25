using System;
using System.Collections.Generic;

namespace PasswordApp
{
    public static class UserDatabase
    {
        public static Dictionary<string, string> UserPhones { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "+7 (999) 123-45-67", "admin123" },
            { "+7 (999) 765-43-21", "user123" }
        };

        public static Dictionary<string, string> UserLogins { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin", "admin123" },
            { "user", "user123" }
        };

        public static Dictionary<string, string> UserRoles { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin", "Admin" },
            { "user", "User" }
        };
    }
}