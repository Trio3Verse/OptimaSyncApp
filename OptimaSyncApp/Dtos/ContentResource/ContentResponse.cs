using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.ContentResource;

public sealed record ContentResponse(
     Guid Id,
     Guid MarketingPlanId,
     Guid? ChannelId,
     string Title,
     string Type,
     string Status,
     string? Description,
     string? Script,
     decimal? Cost,
     string? CostConfirmedById,
     DateTime? CostConfirmedAt,
     string? PublishedById,
     DateTime? PublishedAt,
     string? AssignedById,
     DateTime? ApprovedAt,
     bool IsCostConfirmed,
     DateTime CreatedAt,
     DateTime UpdatedAt
)
{
    public static ContentResponse FromModel(Content content) =>
     new(
         content.Id,
         content.MarketingPlanId,
         content.ChannelId,
         content.Title,
         content.Type,
         content.Status.ToString(),
         content.Description,
         content.Script,
         content.Cost,
         content.CostConfirmedById,
         content.CostConfirmedAt,
         content.PublishedById,
         content.PublishedAt,
         content.AssignedById,
         content.ApprovedAt,
         content.IsCostConfirmed,
         content.CreatedAt,
         content.UpdatedAt
     );
}
