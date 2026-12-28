using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Core.Services.Marketing;

public interface IContentService
{
    Task<IReadOnlyList<Content>> GetAllAsync(Guid planId, CancellationToken ct = default);
    Task<Content?> CreateAsync(
     // Guid currentUserId,
     Content contentObject,
     CancellationToken ct = default);

    Task<Content?> GetByIdAsync(Guid planId, Guid contentId, CancellationToken ct);
    Task<Content?> UpdateAsync(Guid planId, Guid contentId, Content updatedContent, CancellationToken ct = default);

    //this function need bussines roles and authrorization 
    Task<bool> ConfiremCostAsync(Guid planId, Guid contentId, string actorUserId, CancellationToken ct);

    //this function need bussines roles and authrorization 
    Task<bool> ChangeStatusAsync(Guid planId, Guid contentId, ContentStatus newStatus, bool IsAdmin, string actoreUserId, CancellationToken ct);

    Task<bool> DeleteAsync(Guid planId, Guid contentId, CancellationToken ct = default);
}
