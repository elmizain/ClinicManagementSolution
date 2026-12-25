using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Patients
{
    public class UpdatePatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
