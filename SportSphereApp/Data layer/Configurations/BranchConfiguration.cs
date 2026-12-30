using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportSphereApp.Data_layer.Entities;

namespace SportSphereApp.Data_layer.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(b => b.Name).IsRequired().HasMaxLength(20);
            builder.Property(b => b.OpenAt).HasDefaultValueSql("GetDate()");
            builder.Property(b => b.ClosedAt).HasDefaultValueSql("GetDate()");

            builder.ComplexProperty(b => b.Location);

            builder.HasMany(b => b.Facilities).WithOne(f => f.Branch).HasForeignKey(f => f.BranchId);
        }
    }
}
