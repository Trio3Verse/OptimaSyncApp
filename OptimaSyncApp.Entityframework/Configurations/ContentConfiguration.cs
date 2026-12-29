using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OptimaSyncApp.Core.Models.Marketing;

namespace OptimaSyncApp.Entityframework.Configurations;

public class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> builder)
    {
        // throw new NotImplementedException();
        builder.ToTable("Contents");
        builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Type).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Description).HasMaxLength(4000);
        builder.Property(c => c.ChannelId).IsRequired(false);
        builder.Property(c => c.Script);                       // nvarchar(max)
        builder.Property(c => c.Cost).HasPrecision(18, 2);     // decimal(18,2)

        builder.HasIndex(c => new { c.MarketingPlanId, c.ChannelId, c.Title })
         .IsUnique();
        builder.HasIndex(c => new { c.OrganizationId, c.Status });

        builder.HasOne(c => c.MarketingPlan)
            .WithMany(plan => plan.Contents)
            .HasForeignKey(c => c.MarketingPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        // لو حاول أحد حذف مستخدم عنده محتوى، قاعدة البيانات ترفض.
        builder.HasOne(c => c.AssignedBy).WithMany()
            .HasForeignKey(c => c.AssignedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.CostConfirmedBy).WithMany()
            .HasForeignKey(c => c.CostConfirmedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.PublishedBy).WithMany()
            .HasForeignKey(c => c.PublishedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Channel).WithMany().HasForeignKey(c => c.ChannelId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
