namespace ClinicManagement.DTOs.Doctors
{
    public class DoctorDto
    {
        public int id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = string.Empty;
    }
}
