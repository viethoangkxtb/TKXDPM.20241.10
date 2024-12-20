using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Infrastructure.Data.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            // Cấu hình SessionId
            builder.Property(c => c.SessionId)
                .HasMaxLength(100)
                .IsRequired(false);

            // Mối quan hệ optional với User
            builder.HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .IsRequired(false)  // Quan trọng: Cho phép UserId là null
                .OnDelete(DeleteBehavior.SetNull); // Khi xóa User, Cart vẫn tồn tại

            builder.HasMany(c => c.Items)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index cho việc tìm kiếm
            builder.HasIndex(c => c.SessionId);
            builder.HasIndex(c => c.UserId);

            // Constraint đảm bảo hoặc có UserId hoặc có SessionId
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Cart_UserIdOrSessionId",
                "([UserId] IS NOT NULL OR [SessionId] IS NOT NULL)"));
        }
    }
}
