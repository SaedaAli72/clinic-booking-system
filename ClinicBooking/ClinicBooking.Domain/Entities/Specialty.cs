
namespace ClinicBooking.Domain.Entities
{
    public class Specialty
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public ICollection<Doctor> Doctors { get; set; } = [];
    }
}
