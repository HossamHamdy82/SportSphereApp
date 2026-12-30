using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportSphereApp.Data_layer.Entities;

namespace SportSphereApp.Data_layer.Configurations
{
    public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
    {
        public void Configure(EntityTypeBuilder<Facility> builder)
        {
            builder.Property(f => f.Price).IsRequired();
            builder.Property(f => f.Capacity).IsRequired();


            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Facility_Price", "[Price] > 0");
            });

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Facility_Capacity", "[Capacity] > 0");
            });

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Facility_EndTime", "[EndTime] > [StartTime]");
            });

            builder.HasMany(f => f.Bookings).WithOne(b => b.Facility).HasForeignKey(b => b.FacilityId);
        }
    }
}
