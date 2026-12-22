using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> ClinicExistsAsync(int clinicId, CancellationToken ct = default);
        Task<Doctor> AddAsync(Doctor doctor, CancellationToken ct = default);
        Task UpdateAsync(Doctor doctor, CancellationToken ct = default);
        Task DeleteAsync(Doctor doctor, CancellationToken ct = default);
    }
}
