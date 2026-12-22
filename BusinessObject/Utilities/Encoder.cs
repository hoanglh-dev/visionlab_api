using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BusinessObject.Helpers;
using BusinessObject.DTOs;
using DataAccess.Models;

namespace BusinessObject.Utilities
{
    public class Encoder
    {
        private static readonly JwtSecurityTokenHandler _tokenHandler = new JwtSecurityTokenHandler();
        private static readonly AppConfig _appConfig;

        static Encoder()
        {
            _appConfig = ConfigurationHelper.LoadConfiguration();
            _tokenHandler = new JwtSecurityTokenHandler();
        }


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
            return !Encoding.UTF8.GetString(storedPassword).StartsWith("$2");
        }

        public static bool VerifyPasswordHashed(string password, byte[]? salt, byte[]? storedPassword)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));
            if (storedPassword == null) return false;

            string stored = Encoding.UTF8.GetString(storedPassword);
            if (stored.StartsWith("$2"))
            {
                try { return BCrypt.Net.BCrypt.Verify(password, stored); }
                catch (BCrypt.Net.SaltParseException) { return false; }
            }

            // Legacy salted SHA-256 hashes, upgraded after the next successful login.
            byte[] combinedBytes = CombineBytes(Encoding.UTF8.GetBytes(password), salt ?? Array.Empty<byte>());
            return storedPassword.AsSpan().SequenceEqual(LegacyHashPassword(combinedBytes));
        }

        private static byte[] LegacyHashPassword(byte[] passwordCombined)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(passwordCombined);
        }

        private static byte[] CombineBytes(byte[] first, byte[] second)
        {
            var combined = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, combined, 0, first.Length);
            Buffer.BlockCopy(second, 0, combined, first.Length, second.Length);
            return combined;
        }

        public static string GenerateJWT(Account user)
        {
            var key = _appConfig.JwtSettings.SecretKey;
            var issuer = _appConfig.JwtSettings.Issuer;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim("userid", user.Id.ToString()),
            new Claim("email", user.Email ?? string.Empty),
            new Claim("name", user.Name ?? string.Empty),
        };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: issuer,
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials
            );

            return _tokenHandler.WriteToken(token);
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

        public static string? DecodeToken(string jwtToken, string claimType)
        {
            if (string.IsNullOrEmpty(jwtToken) || string.IsNullOrEmpty(claimType))
                return null;

            try
            {
                var token = _tokenHandler.ReadJwtToken(jwtToken);
                return token.Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}