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
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasMany(i => i.PaymentTransactions)
                .WithOne(pt => pt.Invoice)
                .HasForeignKey(pt => pt.InvoiceId);
        }
    }

}
