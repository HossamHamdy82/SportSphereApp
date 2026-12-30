using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportSphereApp.Data_layer.Entities;

namespace SportSphereApp.Data_layer.Configurations
{
    public class ServiceProviderConfiguration : IEntityTypeConfiguration<Provider>
    {
        public void Configure(EntityTypeBuilder<Provider> builder)
        {
            builder.Property(sp => sp.ProviderName).IsRequired().HasMaxLength(20);
            builder.Property(sp => sp.Type).HasConversion<string>();

            builder.HasMany(sp => sp.Facilities).WithOne(f => f.Provider).HasForeignKey(f => f.ProviderId);

            builder.HasMany(sp => sp.Branches).WithOne(b => b.Provider).HasForeignKey(b => b.ProviderId);
        }
    }
}
