using SCPSS.Repository;
using SCPSS.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPSS.Services
{
    public interface IProductRecommendationServices
    {
        Task<List<ProductRecommendation>> GetAll();
        Task<ProductRecommendation> GetById(int id);
        Task<bool> Create(ProductRecommendation ProductRecommendation);
        Task<bool> Update(ProductRecommendation ProductRecommendation);
        Task<bool> Delete(int id);
        Task<ProductRecommendation> Search(int id);
    }
    public class ProductRecommendationServices : IProductRecommendationServices
    {
        private readonly ProductRecommendationRepository _productRecommendationRepo;
        public ProductRecommendationServices() => _productRecommendationRepo = new ProductRecommendationRepository();
        public Task<bool> Create(ProductRecommendation ProductRecommendation)
        {
            throw new NotImplementedException();
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }
        public Task<List<ProductRecommendation>> GetAll()
        {
            throw new NotImplementedException();
        }
        public Task<ProductRecommendation> GetById(int id)
        {
            throw new NotImplementedException();
        }
        public Task<ProductRecommendation> Search(int id)
        {
            throw new NotImplementedException();
        }
        public Task<bool> Update(ProductRecommendation ProductRecommendation)
        {
            throw new NotImplementedException();
        }
    }
}
