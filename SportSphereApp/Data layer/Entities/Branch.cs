namespace SportSphereApp.Data_layer.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = default!;
        public Location Location { get; set; } = default!;
        public DateTime OpenAt { get; set; }
        public DateTime ClosedAt { get; set; }
        public ICollection<Facility> Facilities { get; set; } = new HashSet<Facility>();
        public int ProviderId { get; set; }
        public Provider Provider { get; set; } = default!;

    }
}

public class Location
{
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;
}
