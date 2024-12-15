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
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.CartId)
                .IsRequired();

            builder.Property(ci => ci.Quantity)
                .IsRequired();

            builder.HasOne(ci => ci.Media)
                .WithMany()
                .HasForeignKey(ci => ci.MediaId);
            builder.HasOne(ci => ci.Media)
                .WithMany()
                .HasForeignKey(ci => ci.MediaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
