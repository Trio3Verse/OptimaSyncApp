using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Enums;
using OptimaSyncApp.Core.Models.Authentication;
using OptimaSyncApp.Core.Models.RefrenceData;

namespace OptimaSyncApp.Core.Models.Marketing
{
    public class Content : BaseEntity, ITenantEntity
    {
        public Guid OrganizationId { get; set; }
        public Guid MarketingPlanId { get; private set; }
        public MarketingPlan MarketingPlan { get; private set; } = null!;
        public Guid? ChannelId { get; private set; }
        public Channel Channel {get; private  set;}

        public string Title { get; private set; } = null!;
        public string Type { get; private set; } = null!;
        public string? Description { get; private set; }
        public string? Script { get; private set; }
        public decimal? Cost { get; private set; }

        public string? CostConfirmedById { get; private set; }
        public OptimaUser? CostConfirmedBy { get; private set; }
        public DateTime? CostConfirmedAt { get; private set; }

        public string? PublishedById { get; private set; }
        public OptimaUser? PublishedBy { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        public ContentStatus Status { get; private set; }

        public string? AssignedById { get; private set; }
        public OptimaUser? AssignedBy { get; private set; }
        public DateTime? ApprovedAt { get; private set; }

        // Computed: get-only, so EF does not map it to a column.
        public bool IsCostConfirmed => CostConfirmedAt.HasValue;

        private Content()
        {
        }

        public Content(
            Guid marketingPlanId,
            Guid? channelId,
            string title,
            string type,
            string? description,
            string? script,
            decimal? cost,
            string? assignedById)
        {
            MarketingPlanId = marketingPlanId;
            AssignedById = assignedById;

            UpdateDetails(channelId, title, type, description, script, cost);
            Status = ContentStatus.Draft;
        }

        public void UpdateDetails(
            Guid? channelId,
            string title,
            string type,
            string? description,
            string? script,
            decimal? cost)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(type);
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));

            // Rule: changing the cost after confirmation invalidates the confirmation.
            if (IsCostConfirmed && Cost != cost)
            {
                CostConfirmedById = null;
                CostConfirmedAt = null;
            }

            ChannelId = channelId;
            Title = title;
            Type = type;
            Description = description;
            Script = script;
            Cost = cost;

            MarkAsUpdated();
        }

        public void ChangeStatus(ContentStatus newStatus, bool isAdmin, string? actorUserId = null)
        {
            if (!ContentTransitionPolicy.CanTransition(Status, newStatus, isAdmin))
                throw new DomainConflictException(
                    $"Transition from {Status} to {newStatus} is not allowed.");

            if (newStatus == ContentStatus.Published)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
                PublishedById = actorUserId;
                PublishedAt = DateTime.UtcNow;
            }
            else if (Status == ContentStatus.Published)
            {
                // Rule: leaving Published clears the publish metadata.
                PublishedById = null;
                PublishedAt = null;
            }

            if (newStatus == ContentStatus.Approved)
            {
                ApprovedAt = DateTime.UtcNow;
            }
            else if (newStatus != ContentStatus.Published)
            {
                // Rule: approval metadata is valid only for Approved or Published content.
                ApprovedAt = null;
            }

            Status = newStatus;
            MarkAsUpdated();
        }

        public void ConfirmCost(string actorUserId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            // Rule: a missing cost is confirmed as 0.
            Cost ??= 0m;

            CostConfirmedById = actorUserId;
            CostConfirmedAt = DateTime.UtcNow;
            MarkAsUpdated();
        }
    }
}
