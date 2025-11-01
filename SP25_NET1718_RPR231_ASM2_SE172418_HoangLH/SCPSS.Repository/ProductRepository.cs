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
    public class ProductRepository : GenericRepository<Product>
    {
        public ProductRepository() { }

        //get all
        public async Task<List<Product>> GetAll()
        {
            var products = await _context.Products.Include(p => p.ProductRecommendations).ToListAsync();
            return products;
        }

        //search by product name product price and product rating
        public async Task<List<Product>> Search(string productName, decimal? price, decimal? rating)
        {
            var products = await _context.Products.Include(p => p.ProductRecommendations)
                .Where(p => (productName == null || p.ProductName.Contains(productName)) &&
                            (!price.HasValue || p.Price == price) &&
                            (!rating.HasValue || p.Rating == rating))
                .ToListAsync();
            return products;
        }
    }
}
