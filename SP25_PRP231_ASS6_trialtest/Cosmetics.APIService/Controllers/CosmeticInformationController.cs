using Cosmestic.Repo.Models;
using CosmeticService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;

namespace Cosmetics.APIService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CosmeticInformationController : Controller
    {
       private readonly CosmeticInformationService _service;

        public CosmeticInformationController(CosmeticInformationService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "1,3,4")]
        
        public async Task<IEnumerable<CosmeticInformation>> Get()
        {
            return await _service.GetAllCosmeticInformation();
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<CosmeticInformation>> GetById(string id)
        {
            var result = await _service.GetCosmeticInformationById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "1")]
        public async Task<ActionResult<int>> Create([FromBody] CosmeticInformation model)
        {
            if (model == null) return BadRequest();
            var createdId = await _service.CreateCosmeticInformation(model);
            return CreatedAtAction(nameof(GetById), new { id = createdId }, createdId);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Update(string id, [FromBody] CosmeticInformation model)
        {
            if (model == null || id != model.CosmeticId) return BadRequest();
            var updatedId = await _service.UpdateCosmeticInformation(model);
            if (updatedId == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Delete(string id)
        {
            var success = await _service.RemoveCosmeticInformation(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("search")]
        [Authorize(Roles = "1,3,4")]
        public async Task<ActionResult<IEnumerable<CosmeticInformation>>> Search(
            [FromQuery] string cosmeticName,
            [FromQuery] string cosmeticSize,
            [FromQuery] string skinType)
        {
            var results = await _service.Search(cosmeticName, cosmeticSize, skinType);

            if (results == null || !results.Any())
                return NotFound("No matching cosmetics found.");

            return Ok(results);
        }

    }
}
