using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Helpers
{
    public class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();

                foreach (var b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        public static bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            var hash = HashPassword(plainPassword);
            return hash == hashedPassword;
        }
    }
}
