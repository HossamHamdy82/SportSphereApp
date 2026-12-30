using SportSphereApp.Data_layer.Enums;

namespace SportSphereApp.Data_layer.Entities
{
    public class Booking : BaseEntity
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public decimal TotalPrice { get; set; }
        public PaymentType PaymentType { get; set; }
        public string? VodafoneCashNumber { get; set; }
        public int FacilityId { get; set; }
        public Facility Facility { get; set; } = default!;
    }
}
