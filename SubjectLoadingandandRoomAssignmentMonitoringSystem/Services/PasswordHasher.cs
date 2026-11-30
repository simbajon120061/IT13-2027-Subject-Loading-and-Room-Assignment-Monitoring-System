using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Hashes passwords with PBKDF2 and a random salt. Never store plain passwords.</summary>
    public static class PasswordHasher
    {
        private const int Iterations = 10000;

        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(salt);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Derive(password, salt));
        }

        public static bool Verify(string password, string stored)
        {
            string[] parts = stored.Split(':');
            if (parts.Length != 2) return false;

            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Derive(password, Convert.FromBase64String(parts[0]));
            if (expected.Length != actual.Length) return false;

            int diff = 0;
            for (int i = 0; i < expected.Length; i++) diff |= expected[i] ^ actual[i];
            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations)) return kdf.GetBytes(32);
        }
    }
}
