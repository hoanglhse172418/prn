using Microsoft.EntityFrameworkCore;
using SCPSS.Repository.Base;
using SCPSS.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPSS.Repository
{
    public class UserAccountRepository : GenericRepository<UserAccount>
    {
        public UserAccountRepository() { }

        public async Task<UserAccount> GetUserAccount(string username, string password)
        {
            return await _context.UserAccounts.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password && u.IsActive == true);

            // return await _context.UserAccounts.FirstOrDefaultAsync(u => u.Email == username && u.Password == password && u.IsActive == true);
            // return await _context.UserAccounts.FirstOrDefaultAsync(u => u.Phone == username && u.Password == password && u.IsActive == true);
            // return await _context.UserAccounts.FirstOrDefaultAsync(u => u.EmployeeCode == username && u.Password == password && u.IsActive == true);
        }
        
    }
}
