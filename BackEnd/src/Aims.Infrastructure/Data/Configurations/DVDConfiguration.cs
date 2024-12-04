using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Aims.Infrastructure.Data.Configurations
{
    public class DVDConfiguration : IEntityTypeConfiguration<DVD>
    {
        public void Configure(EntityTypeBuilder<DVD> builder)
        {
            builder.Property(d => d.Capacity)
           .IsRequired();

            builder.Property(d => d.DeviceSupports)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(c => c[0])
                        .ToArray()
                )
                .Metadata.SetValueComparer(new ValueComparer<char[]>(
                    (c1, c2) => c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToArray()));
        }
    }

}
