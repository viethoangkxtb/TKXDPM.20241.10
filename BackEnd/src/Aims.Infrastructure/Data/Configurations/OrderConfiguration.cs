using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Aims.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            // Configure UserId as nullable
            builder.Property(o => o.UserId)
                .IsRequired(false);

            builder.Property(o => o.SessionId)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(o => o.ShippingFee)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(o => o.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(o => o.IsRushShipping)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property<Dictionary<string, string>>("_deliveryInfo")
                .HasColumnName("DeliveryInfo")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions)null)
                )
                .Metadata.SetValueComparer(new ValueComparer<Dictionary<string, string>>(
                    (c1, c2) => c1.Count == c2.Count && !c1.Except(c2).Any(),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.Key.GetHashCode(), v.Value.GetHashCode())),
                    c => new Dictionary<string, string>(c)
                ));

            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Add check constraint to ensure either UserId or SessionId is not null
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Order_UserIdOrSessionId",
                "([UserId] IS NOT NULL OR [SessionId] IS NOT NULL)"
            ));

            // Indexes for better query performance
            builder.HasIndex(o => o.SessionId);
            builder.HasIndex(o => o.Status);
        }
    }
}
