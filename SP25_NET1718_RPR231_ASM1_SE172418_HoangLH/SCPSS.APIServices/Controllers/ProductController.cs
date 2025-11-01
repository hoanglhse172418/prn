using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCPSS.Repository.Models;
using SCPSS.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SCPSS.APIServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _repository;

        public ProductController(IProductServices repository) => _repository = repository;

        // GET: api/<ProductController>
        [HttpGet]
        [Authorize (Roles ="1,2")]
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await _repository.GetAll();
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<Product> Get(int id)
        {
            return await _repository.GetById(id);
        }

        // POST api/<ProductController>
        [HttpPost]
        [Authorize(Roles = "1,2")]
        public async Task<int> Post(Product product)
        {
            return await _repository.Create(product);
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<int> Put(Product product)
        {
            return await _repository.Update(product);
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "1")]
        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        [HttpGet("search")]
        [Authorize(Roles = "1,2")]
        public async Task<IEnumerable<Product>> Search(string productName, decimal? price, decimal? rating)
        {
            return await _repository.search(productName, price, rating);
        }
    }
}