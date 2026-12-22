
using BusinessObject.DTOs;
using BusinessObject.Models;

namespace BusinessObject.Services.AccountServices
{
    public interface IAccountServices
    {
        Task<ResultModel> Login(string email, string password);
        Task<ResultModel> Refresh(string refreshToken);
        Task<ResultModel> Logout(string refreshToken);
        Task<ResultModel> LogoutAll(Guid accountId);
        Task<ResultModel> Register(RegisterRequest request);
    }
}