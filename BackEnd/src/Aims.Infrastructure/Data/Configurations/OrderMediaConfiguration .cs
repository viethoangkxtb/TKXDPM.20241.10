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
    public class OrderMediaConfiguration : IEntityTypeConfiguration<OrderMedia>
    {
        public void Configure(EntityTypeBuilder<OrderMedia> builder)
        {
            builder.HasKey(om => om.Id);

            builder.Property(om => om.Quantity)
                .IsRequired();

            builder.Property(om => om.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(om => om.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(om => om.OrderId);

            builder.HasOne(om => om.Media)
                .WithMany()
                .HasForeignKey(om => om.MediaId);
        }
    }
}
