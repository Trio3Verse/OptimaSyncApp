using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Marketing;
using OptimaSyncApp.Core.Services.Marketing;
using OptimaSyncApp.Entityframework.DbContextFactory;

namespace OptimaSyncApp.Entityframework.Services.Marketing;

public class ContentService(AppDbContext dbContext) : IContentService
{
    public async Task<IReadOnlyList<Content>> GetAllAsync(Guid planId, CancellationToken ct = default)
    {
        return await dbContext.Contents
            .AsNoTracking()
            .Where(c => c.MarketingPlanId == planId)
            .OrderBy(c => c.Title)
            .ToListAsync(ct);
    }

    public async Task<Content?> GetByIdAsync(Guid planId, Guid contentId, CancellationToken ct = default)
    {
        return await dbContext.Contents
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == contentId && c.MarketingPlanId == planId, ct);
    }

    public async Task<Content?> CreateAsync(Content content, CancellationToken ct = default)
    {
        var planExists = await dbContext.MarketingPlans.AnyAsync(
            p => p.Id == content.MarketingPlanId, ct);

        if (!planExists)
            return null;

        await EnsureUniqueTitleOnChannelAsync(
            content.MarketingPlanId,
            content.ChannelId,
            content.Title,
            excludeContentId: null,
            ct);

        dbContext.Contents.Add(content);
        await dbContext.SaveChangesAsync(ct);
        return content;
    }

    public async Task<Content?> UpdateAsync(
        Guid planId,
        Guid contentId,
        ContentUpdate update,
        CancellationToken ct = default)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);

        if (content is null)
            return null;

        await EnsureUniqueTitleOnChannelAsync(
            planId,
            update.ChannelId,
            update.Title,
            excludeContentId: contentId,
            ct);

        content.UpdateDetails(
            update.ChannelId,
            update.Title,
            update.Type,
            update.Description,
            update.Script,
            update.Cost);

        await dbContext.SaveChangesAsync(ct);
        return content;
    }

    public async Task<bool> ChangeStatusAsync(
        Guid planId,
        Guid contentId,
        ContentStatus newStatus,
        bool isAdmin,
        string actorUserId,
        CancellationToken ct = default)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        content.ChangeStatus(newStatus, isAdmin, actorUserId);
        await dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ConfirmCostAsync(
        Guid planId,
        Guid contentId,
        string actorUserId,
        CancellationToken ct = default)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        content.ConfirmCost(actorUserId);
        await dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid planId, Guid contentId, CancellationToken ct = default)
    {
        var content = await FindTrackedAsync(planId, contentId, ct);
        if (content is null) return false;

        dbContext.Contents.Remove(content);
        await dbContext.SaveChangesAsync(ct);
        return true;
    }

    private Task<Content?> FindTrackedAsync(Guid planId, Guid contentId, CancellationToken ct) =>
        dbContext.Contents.FirstOrDefaultAsync(c => c.Id == contentId && c.MarketingPlanId == planId, ct);

    private async Task EnsureUniqueTitleOnChannelAsync(
        Guid planId,
        Guid? channelId,
        string title,
        Guid? excludeContentId,
        CancellationToken ct)
    {
        var duplicateExists = await dbContext.Contents.AnyAsync(c =>
            c.MarketingPlanId == planId &&
            c.ChannelId == channelId &&
            c.Title == title &&
            c.Id != excludeContentId, ct);

        if (duplicateExists)
            throw new DomainConflictException("Content with the same title already exists on this channel.");
    }
}
