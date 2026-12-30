using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportSphereApp.Data_layer.Entities;

namespace SportSphereApp.Data_layer.Configurations
{
    public class SportConfiguration : IEntityTypeConfiguration<Sport>
    {
        public void Configure(EntityTypeBuilder<Sport> builder)
        {
            builder.Property(s => s.Name).IsRequired().HasMaxLength(15);
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.Property(s => s.Type).HasConversion<string>();
            builder.Property(s => s.BookingType).HasConversion<string>();

            builder.HasMany(s => s.Facilities).WithOne(f => f.Sport).HasForeignKey(f => f.SportId);
        }
    }
}
