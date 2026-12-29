using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models;

namespace OptimaSyncApp.Core.Models.RefrenceData;

public class Channel : BaseEntity, ITenantEntity, IReferenceDataEntity<Channel>
{
    public Guid OrganizationId { get; set; }

    public required string Name { get; set; }
    public string Color { get; set; } = string.Empty;

    public void MergeWith(Channel newChannel)
    {
        Name = newChannel.Name;
        Color = newChannel.Color;
    }
}
