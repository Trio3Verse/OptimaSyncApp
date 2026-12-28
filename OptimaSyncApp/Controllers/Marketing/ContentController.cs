using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Extensions.OrganizationGuard;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Dtos.ContentResource;

namespace OptimaSyncApp.Controllers.Marketing
{
    [Route("api/marketing-plans/{planId:guid}/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class ContentController(IContentService _service, ICurrentOrganizationService _currentOrgService) : ControllerBase
    {

        private string UserId => _currentOrgService.UserId!;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContentResponse>>> GetAll(Guid planId, CancellationToken ct)
        {
            var items = await _service.GetAllAsync(planId, ct);
            return Ok(items.Select(ContentResponse.FromModel));
        }

        [HttpGet("{contentId:guid}")]
        public async Task<ActionResult<ContentResponse>> Get(Guid planId, Guid contentId, CancellationToken ct)
        {
            var content = await _service.GetByIdAsync(planId, contentId, ct);
            return content is null ? NotFound() : Ok(ContentResponse.FromModel(content));
        }

        [HttpPost]
        public async Task<ActionResult<ContentResponse>> CreateContent(
            Guid planId,
            [FromBody] ContentRequest request,
            CancellationToken ct)
        {
            // var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(this.UserId))
                return Unauthorized();

            var content = await _service.CreateAsync(request.ToModel(planId, this.UserId), ct);
            if (content is null)
                return NotFound("Marketing plan not found.");

            var response = ContentResponse.FromModel(content);
            return CreatedAtAction(
                nameof(Get),
                new { planId, contentId = content.Id },
                response);
        }

        [HttpPut("{contentId:guid}")]
        public async Task<ActionResult<ContentResponse>> UpdateContent(Guid planId, Guid contentId, [FromBody] ContentRequest request, CancellationToken ct)
        {

            if (string.IsNullOrWhiteSpace(this.UserId))
                return Unauthorized();
            var updated = await _service.UpdateAsync(planId, contentId, request.ToModel(planId, this.UserId), ct);

            return updated is null ? NotFound() : Ok(ContentResponse.FromModel(updated));
        }

        [HttpPut("{contentId:guid}/status")]
        public async Task<ActionResult<ContentResponse>> ChangeStatus(
        Guid planId, Guid contentId, ChangeContentStatusRequest request, CancellationToken ct)
        {
            try
            {
                var updated = await _service.ChangeStatusAsync(planId, contentId, request.Status, true, this.UserId, ct);
                return updated is false ? NotFound() : Ok();
            }
            catch (InvalidOperationException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
        }


        [HttpPost("{contentId:guid}/cost/confirm")]
        public async Task<ActionResult<ContentResponse>> ConfirmCost(
            Guid planId, Guid contentId, CancellationToken ct)
        {
            // if (!IsAdmin()) return Forbid();

            var updated = await _service.ConfiremCostAsync(planId, contentId, UserId, ct);
            return updated is false ? NotFound() : Ok();
        }

        [HttpDelete("{contentId:guid}")]
        public async Task<IActionResult> Delete(Guid planId, Guid contentId, CancellationToken ct)
        {
            // if (!IsAdmin()) return Forbid();

            return await _service.DeleteAsync(planId, contentId, ct) ? NoContent() : NotFound();
        }
    }

}
