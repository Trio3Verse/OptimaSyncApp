using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Models.RefrenceData;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.ChannelResources;

namespace OptimaSyncApp.Controllers.RefrenceData
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class ChannelController : ControllerBase
    {
        private readonly IReferenceDataService<Channel> _dataService;
        public ChannelController(IReferenceDataService<Channel> dataService)
        {
            _dataService = dataService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllChannels(CancellationToken ct)
        {
            IEnumerable<Channel> channels = await _dataService.GetAsync(ct);
            var result = channels.Select(channel => new ChannelResponse(channel)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateChannel([FromBody] ChannelRequest dto, CancellationToken ct)
        {
            var channel = await _dataService.CreateAsync(dto.ToModel(), ct);
            var result = new ChannelResponse(channel);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateChannel(Guid id, [FromBody] ChannelRequest dto, CancellationToken ct)
        {
            try
            {
                Channel channel = dto.ToModel();
                channel.Id = id;
                var updated = await _dataService.UpdateAsync(channel, ct);
                return Ok(new ChannelResponse(updated));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoveChannel(Guid id, CancellationToken ct)
        {
            var removed = await _dataService.DeleteAsync(id, ct);
            if (!removed)
                return NotFound("Channel was not found.");
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetChannelById(Guid id, CancellationToken ct)
        {
            try
            {
                var channel = await _dataService.GetByIdAsync(id, ct);
                return Ok(new ChannelResponse(channel));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }

}
