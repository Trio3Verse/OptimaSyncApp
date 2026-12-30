using OptimaSyncApp.Core.Models.RefrenceData;

namespace OptimaSyncApp.Dtos.ChannelResources;

public class ChannelResponse(Channel channel)
{
    public Guid Id => channel.Id;
    public string Name => channel.Name;
    public string Color => channel.Color;
}
