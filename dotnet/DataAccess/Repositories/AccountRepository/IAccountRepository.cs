using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.AccountRepository
{
    public interface IAccountRepository : IRepository<Account>
    {
        Task<Account?> GetByEmail(string email);
    }
}