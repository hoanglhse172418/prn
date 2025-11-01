using Microsoft.EntityFrameworkCore;
using SCPSS.Repository;
using SCPSS.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPSS.Services
{
    public interface IProductServices
    {
        Task<List<Product>> GetAll();
        Task<Product> GetById(int id);
        Task<int> Create(Product product);
        Task<int> Update(Product product);
        Task<bool> Delete(int id);
        Task<List<Product>> search(string productName, decimal? price, decimal? rating);
    }


    public class ProductServices : IProductServices
    {
        private readonly ProductRepository _repository;

        public ProductServices()=> _repository= new ProductRepository();

        public async Task<List<Product>> GetAll()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product> GetById(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<int> Create(Product product)
        {
            // Check if the product has recommendations
            if (product.ProductRecommendations == null || !product.ProductRecommendations.Any())
            {
                // Add a default ProductRecommendation if none exists
                product.ProductRecommendations = new List<ProductRecommendation>
                {
                    new ProductRecommendation
                    {
                        SkinTypeId = product.SkinTypeId ?? 0, // Use the product's SkinTypeId or default to 0
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };
            }

            // Set Product Timestamps
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            // Call the repository to save the product
            return await _repository.CreateAsync(product);
        }

        public async Task<int> Update(Product product)
        {
            return await _repository.UpdateAsync(product);
        }

        public async Task<bool> Delete(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item != null)
            {
                return await _repository.RemoveAsync(item);
            }
            return false;
        }

        public async Task<List<Product>> search(string productName, decimal? price, decimal? rating)
        {
            return await _repository.Search(productName, price, rating);
        }
    }
}
