using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.OData.Query;
using SPSS.Repository.Models;
using SPSS.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SPSS.Blazor.APIServices.Controller
{
    [Route("api/[controller]")]
    [ApiController]
  //  [EnableQuery]
    public class PromotionController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }


        // GET: api/<PromotionController>
        [HttpGet]
     //   [Authorize(Roles ="1,2")]

        public async Task<IEnumerable<Promotion>> Get()
        {
            return await _promotionService.GetAll();
        }

        // GET api/<PromotionController>/5
        [HttpGet("{id}")]
       // [Authorize(Roles = "1,2")]
        public async Task<Promotion> Get(int id)
        {
            return await _promotionService.GetById(id);
        }

        [HttpGet("(promotionName)/(promotionCode)/(minimumOrderValue)")]
        public async Task<IEnumerable<Promotion>> Get(string promotionName, string promotionCode, decimal? minimumOrderValue)
        {
            return await _promotionService.Search(promotionName, promotionCode, minimumOrderValue);
        }

        // POST api/<PromotionController>
        [HttpPost]
        public async Task<int> Post(Promotion promotion)
        {
            return await _promotionService.Create(promotion);
        }

        // PUT api/<PromotionController>/5
        [HttpPut("{id}")]
        public async Task<int> Put(Promotion promotion)
        {
            return await (_promotionService.Update(promotion));
        }

        // DELETE api/<PromotionController>/5
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _promotionService.DeleteById(id);
        }
    }
}



