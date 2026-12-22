using System.Security.Cryptography;
using System.Text;

using BusinessObject.DTOs;

namespace BusinessObject.Utilities
{
    public class Encoder
    {
        private const int BcryptWorkFactor = 10;

        public static CreateHashPasswordDTO CreateHashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));

            // bcrypt embeds its own random salt in the hash string.
            string hash = BCrypt.Net.BCrypt.HashPassword(password, BcryptWorkFactor);

            return new CreateHashPasswordDTO
            {
                Salt = Array.Empty<byte>(),
                HashedPassword = Encoding.UTF8.GetBytes(hash)
            };
        }

        public static bool NeedsRehash(byte[]? storedPassword)
        {
            if (storedPassword == null || storedPassword.Length == 0) return true;
            string text = Encoding.UTF8.GetString(storedPassword);
            if (!text.StartsWith("$2")) return true;
            string[] parts = text.Split('$');
            return parts.Length < 3 || !int.TryParse(parts[2], out int cost) || cost < BcryptWorkFactor;
        }

        public static bool VerifyPasswordHashed(string password, byte[]? salt, byte[]? storedPassword)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));
            if (storedPassword == null) return false;

            string stored = Encoding.UTF8.GetString(storedPassword);
            if (!stored.StartsWith("$2")) return false;

            try { return BCrypt.Net.BCrypt.Verify(password, stored); }
            catch (BCrypt.Net.SaltParseException) { return false; }
        }


        public static string GenerateRandomPassword(int length = 12)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
            using var rng = RandomNumberGenerator.Create();
            var result = new char[length];
            var buffer = new byte[sizeof(uint)];

            for (int i = 0; i < length; i++)
            {
                rng.GetBytes(buffer);
                uint randomNumber = BitConverter.ToUInt32(buffer, 0);
                result[i] = chars[(int)(randomNumber % (uint)chars.Length)];
            }

            return new string(result);
        }

    }
}