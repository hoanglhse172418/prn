using Cosmestic.Repo.Models;
using CVSTS.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Cosmestic.Repo
{
    public class CosmeticInformationRepo : GenericRepository<CosmeticInformation>
    {
        public async Task<List<CosmeticInformation>> Search(string cosmeticName, string cosmeticSize, string skinType)
        {
            
            
                var query = _context.CosmeticInformations.AsQueryable();

                if (!string.IsNullOrEmpty(cosmeticName))
                {
                    query = query.Where(ci => ci.CosmeticName.Contains(cosmeticName));
                }

                if (!string.IsNullOrEmpty(cosmeticSize))
                {
                    query = query.Where(ci => ci.CosmeticSize.Contains(cosmeticSize));
                }

                if (!string.IsNullOrEmpty(skinType))
                {
                    query = query.Where(ci => ci.SkinType.Contains(skinType));
                }

                return await query.ToListAsync();
            
        }

    }
}
