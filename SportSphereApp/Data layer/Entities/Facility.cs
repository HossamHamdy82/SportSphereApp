namespace SportSphereApp.Data_layer.Entities
{
    public class Facility : BaseEntity
    {
        public int SportId { get; set; }
        public Sport Sport { get; set; } = default!;
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int ProviderId { get; set; }
        public Provider Provider { get; set; } = default!;
        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = default!;
    }
}
