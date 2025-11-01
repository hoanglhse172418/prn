using SCPSS.Repository;
using SCPSS.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPSS.Services
{
    public interface IUserAccountService
    {
        Task<List<UserAccount>> GetAll();
        Task<UserAccount> GetById(int id);
        Task<bool> Create(UserAccount userAccount);
        Task<bool> Update(UserAccount userAccount);
        Task<bool> Delete(int id);
        Task<UserAccount> Search(int id);
        public Task<UserAccount> Authenticate(string username, string password);

    }

    public class UserAccountService : IUserAccountService
    {
        private readonly UserAccountRepository _userAccountRepo;

        public UserAccountService() => _userAccountRepo = new UserAccountRepository();
        public async Task<UserAccount> Authenticate(string username, string password)
        {
            return await _userAccountRepo.GetUserAccount(username, password);
        }
        public Task<bool> Create(UserAccount userAccount)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<UserAccount>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<UserAccount> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserAccount> Search(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(UserAccount userAccount)
        {
            throw new NotImplementedException();
        }
    }
}