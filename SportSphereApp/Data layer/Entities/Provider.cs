using SportSphereApp.Data_layer.Enums;

namespace SportSphereApp.Data_layer.Entities
{
    public class Provider : BaseEntity
    {
        public string ProviderName { get; set; } = default!;
        public ProviderType Type { get; set; }
        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();

    }
}
