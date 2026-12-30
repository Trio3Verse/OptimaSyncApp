using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Extensions.OrganizationGuard;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Dtos.ContentResource;

namespace OptimaSyncApp.Controllers.Marketing;

[Route("api/marketing-plans/{planId:guid}/[controller]")]
[ApiController]
[Authorize(Policy = "OrgContext")]
public class ContentController(IContentService contentService, ICurrentOrganizationService currentOrgService) : ControllerBase
{
    private string? UserId => currentOrgService.UserId;

    private bool IsAdmin => currentOrgService.OrgRole is "Owner" or "Admin";

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContentResponse>>> GetAll(Guid planId, CancellationToken ct)
    {
        var items = await contentService.GetAllAsync(planId, ct);
        return Ok(items.Select(ContentResponse.FromModel).ToList());
    }

    [HttpGet("{contentId:guid}")]
    public async Task<ActionResult<ContentResponse>> Get(Guid planId, Guid contentId, CancellationToken ct)
    {
        var content = await contentService.GetByIdAsync(planId, contentId, ct);
        return content is null ? NotFound() : Ok(ContentResponse.FromModel(content));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<ContentResponse>> CreateContent(
        Guid planId,
        [FromBody] CreateContentRequest request,
        CancellationToken ct)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var content = await contentService.CreateAsync(request.ToModel(planId, userId), ct);
        if (content is null)
            return NotFound("Marketing plan not found.");

        var response = ContentResponse.FromModel(content);
        return CreatedAtAction(
            nameof(Get),
            new { planId, contentId = content.Id },
            response);
    }

    [HttpPut("{contentId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<ActionResult<ContentResponse>> UpdateContent(
        Guid planId,
        Guid contentId,
        [FromBody] UpdateContentRequest request,
        CancellationToken ct)
    {
        var updated = await contentService.UpdateAsync(planId, contentId, request.ToModel(), ct);
        return updated is null ? NotFound() : Ok(ContentResponse.FromModel(updated));
    }

    [HttpPut("{contentId:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid planId,
        Guid contentId,
        [FromBody] ChangeContentStatusRequest request,
        CancellationToken ct)
    {
        if (request.Status is not { } status)
            return ValidationProblem();

        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var updated = await contentService.ChangeStatusAsync(
            planId,
            contentId,
            status,
            IsAdmin,
            userId,
            ct);

        return updated ? NoContent() : NotFound();
    }

    [HttpPost("{contentId:guid}/cost/confirm")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> ConfirmCost(Guid planId, Guid contentId, CancellationToken ct)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var updated = await contentService.ConfirmCostAsync(planId, contentId, userId, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{contentId:guid}")]
    [Authorize(Roles = "Owner,Admin")]
    public async Task<IActionResult> Delete(Guid planId, Guid contentId, CancellationToken ct)
    {
        return await contentService.DeleteAsync(planId, contentId, ct) ? NoContent() : NotFound();
    }
}
