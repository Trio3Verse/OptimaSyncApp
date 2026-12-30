using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.ContentResource;

public sealed class CreateContentRequest : ContentRequest
{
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
