using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Dtos.ContentResource;

public sealed class UpdateContentRequest : ContentRequest
{
    public ContentUpdate ToModel()
    {
        return new ContentUpdate(
            ChannelId,
            Title,
            Type,
            Description,
            Script,
            Cost);
    }
}
