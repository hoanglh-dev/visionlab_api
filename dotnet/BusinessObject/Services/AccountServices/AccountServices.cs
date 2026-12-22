using System.Security.Cryptography;
using System.Text;

using BusinessObject.DTOs;
using BusinessObject.Models;
using BusinessObject.Services.TokenServices;
using BusinessObject.Utilities;

using DataAccess.Models;
using DataAccess.Repositories.AccountRepository;
using DataAccess.Repositories.RefreshTokenRepository;

using Encoder = BusinessObject.Utilities.Encoder;

namespace BusinessObject.Services.AccountServices
{
    public class AccountServices : IAccountServices
    {
        private const int RefreshTokenDays = 7;

        private readonly IAccountRepository _accountRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtTokenService _jwtTokenService;

        public AccountServices(
            IAccountRepository accountRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IJwtTokenService jwtTokenService)
        {
            _accountRepository = accountRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtTokenService = jwtTokenService;
        }

        private static string Hash(string value) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

        private static (string Raw, RefreshToken Row) BuildRefreshToken(Guid accountId)
        {
            var raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            return (raw, new RefreshToken
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                TokenHash = Hash(raw),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenDays),
            });
        }

        private async Task<string> IssueRefreshToken(Guid accountId)
        {
            var (raw, row) = BuildRefreshToken(accountId);
            await _refreshTokenRepository.Add(row);
            return raw;
        }

        public async Task<ResultModel> Login(string email, string password)
        {
            var account = await _accountRepository.GetByEmail(email);
            if (account == null)
            {
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid email or password" };
            }
            if (!Encoder.VerifyPasswordHashed(password, account.Salt, account.Password))
            {
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid email or password" };
            }
            if (Encoder.NeedsRehash(account.Password))
            {
                var upgraded = Encoder.CreateHashPassword(password);
                account.Password = upgraded.HashedPassword;
                account.Salt = upgraded.Salt;
                await _accountRepository.Update(account);
            }

            var token = _jwtTokenService.Generate(account);
            await _refreshTokenRepository.PurgeExpired(DateTime.UtcNow);
            var refreshToken = await IssueRefreshToken(account.Id);

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Login successful",
                Data = new
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    Account = new
                    {
                        account.Id,
                        account.Email,
                        account.Name,
                        Role = string.IsNullOrWhiteSpace(account.Role) ? "Editor" : account.Role
                    }
                }
            };
        }

        public async Task<ResultModel> Refresh(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new ResultModel { IsSuccess = false, Code = 400, Message = "Refresh token is required" };
            }

            var stored = await _refreshTokenRepository.GetByHash(Hash(refreshToken));
            if (stored == null)
            {
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid refresh token" };
            }

            if (stored.RevokedAt != null)
            {
                // A rotated token was reused: revoke every session for that account.
                await _refreshTokenRepository.RevokeAll(stored.AccountId);
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid refresh token" };
            }

            if (stored.ExpiresAt <= DateTime.UtcNow)
            {
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid refresh token" };
            }

            var account = await _accountRepository.Get(stored.AccountId);
            if (account == null)
            {
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid refresh token" };
            }

            var (replacement, replacementRow) = BuildRefreshToken(account.Id);
            if (!await _refreshTokenRepository.Rotate(stored, replacementRow))
            {
                await _refreshTokenRepository.RevokeAll(stored.AccountId);
                return new ResultModel { IsSuccess = false, Code = 401, Message = "Invalid refresh token" };
            }

            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Token refreshed",
                Data = new { Token = _jwtTokenService.Generate(account), RefreshToken = replacement }
            };
        }

        public async Task<ResultModel> Logout(string refreshToken)
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                var stored = await _refreshTokenRepository.GetByHash(Hash(refreshToken));
                if (stored != null && stored.RevokedAt == null)
                {
                    stored.RevokedAt = DateTime.UtcNow;
                    await _refreshTokenRepository.Update(stored);
                }
            }
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Logged out" };
        }

        public async Task<ResultModel> LogoutAll(Guid accountId)
        {
            var account = await _accountRepository.Get(accountId);
            if (account == null)
            {
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Account not found" };
            }
            account.TokenVersion++;
            await _accountRepository.Update(account);
            await _refreshTokenRepository.RevokeAll(accountId);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "All sessions revoked" };
        }

        public async Task<ResultModel> Register(RegisterRequest request)
        {
            var account = await _accountRepository.GetByEmail(request.Email);
            if (account != null)
            {
                return new ResultModel { IsSuccess = false, Code = 409, Message = "Email already exists" };
            }
            var passwordHash = Encoder.CreateHashPassword(request.Password);
            var newAccount = new Account
            {
                Email = request.Email,
                Password = passwordHash.HashedPassword,
                Salt = passwordHash.Salt,
                Name = request.Name,
                Role = "Editor"
            };
            await _accountRepository.Insert(newAccount);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Register successful" };
        }
    }
}
