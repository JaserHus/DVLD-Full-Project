using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPasswordHasher
    {

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
                    {
                byte[] hashByte = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashByte).Replace("-", "").ToLower();

            }
        }

        public static bool VerifyPassword(string enteredPassword, string actualPassword)
        {
            bool verified = false;

            if (actualPassword == HashPassword(enteredPassword))
            {
                verified = true;
            }
            return verified;

        }
    }
}
