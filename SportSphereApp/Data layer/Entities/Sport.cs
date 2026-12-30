using SportSphereApp.Data_layer.Enums;

namespace SportSphereApp.Data_layer.Entities
{
    public class Sport : BaseEntity
    {
        public string Name { get; set; } = default!;
        public SportType Type { get; set; }
        public BookingType BookingType { get; set; }
        public ICollection<Facility> Facilities { get; set; } = new HashSet<Facility>();
    }
}
