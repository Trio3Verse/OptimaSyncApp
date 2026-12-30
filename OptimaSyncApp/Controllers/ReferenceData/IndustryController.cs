using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.IndustryResources;

namespace OptimaSyncApp.Controllers.RefrenceData
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class IndustryController : ControllerBase
    {
        private readonly IReferenceDataService<Industry> _dataService;
        public IndustryController(IReferenceDataService<Industry> dataService)
        {
            _dataService = dataService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllIndustries(CancellationToken ct)
        {
            IEnumerable<Industry> industries = await _dataService.GetAsync(ct);
            var result = industries.Select(c => new IndustryResponse(c)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIndustry([FromBody] IndustryRequest dto, CancellationToken ct)
        {
            var industry = await _dataService.CreateAsync(dto.ToModel(), ct);
            var result = new IndustryResponse(industry);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateIndustry(Guid id, [FromBody] IndustryRequest dto, CancellationToken ct)
        {
            try
            {
                Industry industry = dto.ToModel();
                industry.Id = id;
                var updated = await _dataService.UpdateAsync(industry, ct);
                return Ok(new IndustryResponse(updated));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoveIndustry(Guid id, CancellationToken ct)
        {
            var removed = await _dataService.DeleteAsync(id, ct);
            if (!removed)
                return NotFound("Industry was not found.");
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetIndustryById(Guid id, CancellationToken ct)
        {
            try
            {
                var industry = await _dataService.GetByIdAsync(id, ct);
                return Ok(new IndustryResponse(industry));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }

}
