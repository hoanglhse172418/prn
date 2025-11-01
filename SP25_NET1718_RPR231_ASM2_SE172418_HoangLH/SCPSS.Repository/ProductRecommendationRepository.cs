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
    public class ProductRecommendationRepository : GenericRepository<ProductRecommendation>
    {
        public ProductRecommendationRepository() { }

        public async Task<List<ProductRecommendation>> GetAllScheduleLogs()
        {
            return await _context.ProductRecommendations.Include(s => s.Product).ToListAsync();
        }

        public async Task<List<ProductRecommendation>> Search(int ProductId, int SkintypeId, int ProductRecommentdationId)
        {
            return await _context.ProductRecommendations
                .Include(sl => sl.Product).
                Where(sl => sl.Product.ProductId == ProductId &&
                sl.ProductId == ProductRecommentdationId && sl.SkinTypeId == SkintypeId)
                .ToListAsync();
        }
    }
}
