using System.ComponentModel.DataAnnotations;
using OptimaSyncApp.Core.Enums;

namespace OptimaSyncApp.Dtos.ContentResource;

public record ChangeContentStatusRequest
{
    [Required]
    [EnumDataType(typeof(ContentStatus), ErrorMessage = "Invalid Content status.")]
    public ContentStatus? Status { get; init; }
}
