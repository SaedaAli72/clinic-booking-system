

namespace ClinicBooking.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;
        public ICollection<Slot> Slots { get; set; } = [];
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = [];
    }
}
