using ClinicManagement.Entities;

namespace ClinicManagement.DTOs.Doctors
{
    public class CreateDoctorDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }

    }
}
