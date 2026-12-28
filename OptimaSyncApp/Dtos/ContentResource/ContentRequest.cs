using System.ComponentModel.DataAnnotations;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.ContentResource;

public sealed class ContentRequest
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;
    public Guid? ChannelId { get; init; }
    [Required, StringLength(50)]
    public string Type { get; init; } = string.Empty;
    [StringLength(4000)]
    public string? Description { get; init; }
    public string? Script { get; init; }
    [Range(typeof(decimal), "0", "99999999")]
    public decimal? Cost { get; init; }


    public Content ToModel(Guid marketingPlanId, string assigneeId)
    {
        return new Content(
            marketingPlanId,
            ChannelId,
            Title,
            Type,
            Description,
            Script,
            Cost,
            assigneeId);
    }
}
