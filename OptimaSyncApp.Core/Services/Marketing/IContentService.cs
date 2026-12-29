using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Core.Services.Marketing;

public interface IContentService
{
    Task<IReadOnlyList<Content>> GetAllAsync(Guid planId, CancellationToken ct = default);
    Task<Content?> GetByIdAsync(Guid planId, Guid contentId, CancellationToken ct = default);
    Task<Content?> CreateAsync(Content content, CancellationToken ct = default);
    Task<Content?> UpdateAsync(Guid planId, Guid contentId, ContentUpdate update, CancellationToken ct = default);
    Task<bool> ConfirmCostAsync(Guid planId, Guid contentId, string actorUserId, CancellationToken ct = default);
    Task<bool> ChangeStatusAsync(
        Guid planId,
        Guid contentId,
        ContentStatus newStatus,
        bool isAdmin,
        string actorUserId,
        CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid planId, Guid contentId, CancellationToken ct = default);
}
