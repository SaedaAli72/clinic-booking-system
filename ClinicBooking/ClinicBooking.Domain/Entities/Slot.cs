
namespace ClinicBooking.Domain.Entities
{
    public class Slot
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = [];
    }
}
