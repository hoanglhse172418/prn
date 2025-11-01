using Cosmestic.Repo.Models;
using CVSTS.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmestic.Repo
{
    public class SystemAccountRepo: GenericRepository<SystemAccount>
    {
        public async Task<SystemAccount> GetUserAccount(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null; // or throw an exception, depending on your requirements

            var userAccount = await _context.SystemAccounts
                .FirstOrDefaultAsync(u => u.EmailAddress == username && u.AccountPassword == password);

            return userAccount;
        }
    }
}
