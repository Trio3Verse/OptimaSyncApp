using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Entityframework.DbContextFactory;

namespace OptimaSyncApp.Entityframework.Services.Marketing;

public class ContentService : IContentService
{
    private readonly AppDbContext _db;
    public ContentService(AppDbContext db) => _db = db;


    public async Task<IReadOnlyList<Content>> GetAllAsync(Guid planId, CancellationToken ct = default)
    {
        return await _db.Contents.
            AsNoTracking().
            Where(c => c.MarketingPlanId == planId).
            OrderBy(c => c.Title)
            .ToListAsync(ct);
    }

    public async Task<Content?> GetByIdAsync(Guid planId, Guid contentId, CancellationToken ct)
    {
        return await _db.Contents.AsNoTracking().FirstOrDefaultAsync(c => c.Id == contentId && c.MarketingPlanId == planId, ct);
    }

    public async Task<Content?> CreateAsync(Content contentObject, CancellationToken ct = default)
    {
        var planExists = await _db.MarketingPlans.AnyAsync(
            p => p.Id == contentObject.MarketingPlanId, ct
        );

        if (!planExists)
            return null;

        var duplicate = await _db.Contents.AnyAsync(c =>
            c.MarketingPlanId == contentObject.MarketingPlanId &&
            c.ChannelId == contentObject.ChannelId &&
            c.Title == contentObject.Title, ct);

        if (duplicate)
            throw new InvalidOperationException("content with same titile already exists on this channel .");

        _db.Contents.Add(contentObject);
        await _db.SaveChangesAsync(ct);
        return contentObject;
    }


    public async Task<Content?> UpdateAsync(Guid planId, Guid contentId, Content updatedContent, CancellationToken ct = default)
    {
        var contentExists = await FindTrackedAsync(planId, contentId, ct);

        if (contentExists is null)
            return null;
        contentExists.UpdateDetails(
            updatedContent.Title,
            updatedContent.Type,
            updatedContent.Description,
            updatedContent.Script,
            updatedContent.Cost
        );
        await _db.SaveChangesAsync(ct);
        return contentExists;
    }

    public async Task<bool> ChangeStatusAsync(Guid planId, Guid contentId, ContentStatus newStatus, bool IsAdmin, string actoreUserId, CancellationToken ct)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        content.ChangeStatus(newStatus, IsAdmin, actoreUserId);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ConfiremCostAsync(Guid planId, Guid contentId, string actorUserId, CancellationToken ct)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        content.ConfirmCost(actorUserId);
        await _db.SaveChangesAsync(ct);
        return true;
    }



    public async Task<bool> DeleteAsync(Guid planId, Guid contentId, CancellationToken ct = default)
    {
        
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        _db.Contents.Remove(content);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private Task<Content?> FindTrackedAsync(Guid planId, Guid contentId, CancellationToken ct) =>
        _db.Contents.FirstOrDefaultAsync(c => c.Id == contentId && c.MarketingPlanId == planId, ct);

}
