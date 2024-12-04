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
    public class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
    {
        public void Configure(EntityTypeBuilder<CreditCard> builder)
        {
            builder.HasKey(cc => cc.Id);

            builder.Property(cc => cc.CardNumber)
                .IsRequired()
                .HasMaxLength(16);

            builder.Property(cc => cc.OwnerName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(cc => cc.Password)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(cc => cc.CardNumber)
                .IsUnique();
        }
    }
}
