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
    public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
        {
            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.Status)
                .IsRequired()
                .HasMaxLength(50);

            //builder.HasOne(pt => pt.CreditCard)
            //    .WithMany()
            //    .HasForeignKey(pt => pt.CreditCardId);
        }
    }
}
