

using ClinicBooking.Domain.Enums;

namespace ClinicBooking.Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid SlotId {  get; set; }
        public Slot Slot { get; set; } = null!;

        public Guid PatientId { get; set; }
        public User Patient { get; set; } = null!;
        public AppointmentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }


    }
}
