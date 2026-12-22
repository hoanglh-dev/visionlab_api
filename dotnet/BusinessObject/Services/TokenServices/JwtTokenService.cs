using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessObject.Helpers;
using DataAccess.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BusinessObject.Services.TokenServices
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;

        public JwtTokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public string Generate(Account account)
        {
            if (string.IsNullOrWhiteSpace(_settings.SecretKey) || _settings.SecretKey.Length < 32)
            {
                throw new InvalidOperationException("JwtSettings:SecretKey must be at least 32 characters.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var claims = new List<Claim>
            {
                new("userid", account.Id.ToString()),
                new("email", account.Email ?? string.Empty),
                new("name", account.Name ?? string.Empty),
                new("role", string.IsNullOrWhiteSpace(account.Role) ? "Editor" : account.Role),
                new("ver", account.TokenVersion.ToString()),
            };

            var minutes = _settings.AccessTokenExpirationMinutes > 0
                ? _settings.AccessTokenExpirationMinutes
                : 60;

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(minutes),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
