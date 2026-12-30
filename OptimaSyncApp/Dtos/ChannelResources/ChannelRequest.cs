using OptimaSyncApp.Core.Models.RefrenceData;

namespace OptimaSyncApp.Dtos.ChannelResources;

public class ChannelRequest
{
    public required string Name { get; set; }
    public string Color { get; set; } = string.Empty;

    public Channel ToModel()
    {
        return new Channel { Name = Name, Color = Color };
    }
}
