using System.Data;

namespace ClinicManagement.Entities
{
    public class Doctor
    {
        public int id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;
    }
}
