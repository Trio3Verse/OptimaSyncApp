using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.CityResources;

namespace OptimaSyncApp.Controllers.RefrenceData
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class CityController : ControllerBase
    {
        private readonly IReferenceDataService<City> _dataService;
        public CityController(IReferenceDataService<City> dataService)
        {
            _dataService = dataService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCities(CancellationToken ct)
        {
            IEnumerable<City> cities = await _dataService.GetAsync(ct);
            var result = cities.Select(c => new CityResponse(c)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity([FromBody] CityRequest dto, CancellationToken ct)
        {
            var city = await _dataService.CreateAsync(dto.ToModel(), ct);
            var result = new CityResponse(city);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCity(Guid id, [FromBody] CityRequest dto, CancellationToken ct)
        {
            try
            {
                City city = dto.ToModel();
                city.Id = id;
                var updated = await _dataService.UpdateAsync(city, ct);
                return Ok(new CityResponse(updated));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoveCity(Guid id, CancellationToken ct)
        {
            var removed = await _dataService.DeleteAsync(id, ct);
            if (!removed)
                return NotFound("City was not found.");
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCityById(Guid id, CancellationToken ct)
        {
            try
            {
                var city = await _dataService.GetByIdAsync(id, ct);
                return Ok(new CityResponse(city));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
