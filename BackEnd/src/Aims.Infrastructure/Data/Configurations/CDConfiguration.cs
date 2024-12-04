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
    public class CDConfiguration : IEntityTypeConfiguration<CD>
    {
        public void Configure(EntityTypeBuilder<CD> builder)
        {
            builder.Property(c => c.Capacity)
                .IsRequired();
        }
    }
}
