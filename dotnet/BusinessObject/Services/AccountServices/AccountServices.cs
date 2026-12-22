using BusinessObject.DTOs;
using BusinessObject.Models;
using BusinessObject.Services.TokenServices;
using BusinessObject.Utilities;

using DataAccess.Models;
using DataAccess.Repositories.AccountRepository;

namespace BusinessObject.Services.AccountServices
{
    public class AccountServices : IAccountServices
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IJwtTokenService _jwtTokenService;
        public AccountServices(IAccountRepository accountRepository, IJwtTokenService jwtTokenService)
        {
            _accountRepository = accountRepository;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<ResultModel> Login(string email, string password)
        {
            var account = await _accountRepository.GetByEmail(email);
            if (account == null)
            {
                return new ResultModel { IsSuccess = false, Code = 400, Message = "Invalid email or password" };
            }
            if (!Encoder.VerifyPasswordHashed(password, account.Salt, account.Password))
            {
                return new ResultModel { IsSuccess = false, Code = 400, Message = "Invalid email or password" };
            }
            if (Encoder.NeedsRehash(account.Password))
            {
                var upgraded = Encoder.CreateHashPassword(password);
                account.Password = upgraded.HashedPassword;
                account.Salt = upgraded.Salt;
                await _accountRepository.Update(account);
            }
            var token = _jwtTokenService.Generate(account);
                return new ResultModel { IsSuccess = true, Code = 200, Message = "Login successful", Data = new { Token = token, Account = new { account.Id, account.Email, account.Name, Role = string.IsNullOrWhiteSpace(account.Role) ? "Editor" : account.Role } } };
        }

        public async Task<ResultModel> Register(RegisterRequest request)
        {
            var account = await _accountRepository.GetByEmail(request.Email);
            if (account != null)
            {
                return new ResultModel { IsSuccess = false, Code = 400, Message = "Email already exists" };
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