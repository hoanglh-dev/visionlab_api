using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs;
using BusinessObject.Models;

namespace BusinessObject.Services.AccountServices
{
    public interface IAccountServices
    {
        Task<ResultModel> Login(string email, string password);
        Task<ResultModel> Register(RegisterRequest request);
    }
}