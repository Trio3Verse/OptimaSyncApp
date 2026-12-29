namespace OptimaSyncApp.Core.Models.Marketing;

public sealed record ContentUpdate(
    Guid? ChannelId,
    string Title,
    string Type,
    string? Description,
    string? Script,
    decimal? Cost);
