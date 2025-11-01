using Cosmestic.Repo;
using Cosmestic.Repo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CosmeticService
{

    public class SystemAccountService
    {
        public readonly SystemAccountRepo repository;

        public SystemAccountService() => repository = new SystemAccountRepo();

        public async Task<SystemAccount> Authenticate(string email, string password)
        {
            return await repository.GetUserAccount(email, password);
        }


        public async Task<bool> Delete(int id)
        {
            var user = await repository.GetByIdAsync(id);
            if (user != null)
            {
                return await repository.RemoveAsync(user);
            }
            return false;
        }

        public async Task<SystemAccount> GetById(int id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<SystemAccount>> Search(string email, string fullname, string phone)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(SystemAccount user)
        {

            return await repository.UpdateAsync(user);
        }
        public async Task<int> Create(SystemAccount user)
        {
            return await repository.CreateAsync(user);
        }
    }
}
