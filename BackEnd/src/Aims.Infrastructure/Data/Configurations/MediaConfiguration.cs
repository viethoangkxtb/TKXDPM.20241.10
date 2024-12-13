using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Aims.Infrastructure.Data.Configurations
{
    public class MediaConfiguration : IEntityTypeConfiguration<Media>
    {
        public void Configure(EntityTypeBuilder<Media> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Author)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.PublisherName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(m => m.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

            // Set up TPH (Table-per-Hierarchy) inheritance
            builder.HasDiscriminator<string>("MediaType")
                .HasValue<Book>("Book")
                .HasValue<CD>("CD")
                .HasValue<DVD>("DVD");
        }
    }
}
