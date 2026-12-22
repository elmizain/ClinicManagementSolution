using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ClinicDbContext _context;

        public DoctorRepository(ClinicDbContext Context)
        {
            _context = Context;
        }
        public async Task<Doctor> AddAsync(Doctor doctor, CancellationToken ct = default)
        {
            await _context.Doctors.AddAsync(doctor, ct);
            await _context.SaveChangesAsync(ct);
            return doctor;
        }

        public async Task<bool> ClinicExistsAsync(int clinicId, CancellationToken ct = default)
        {
            return await _context.Clinics.AnyAsync(c => c.Id == clinicId, ct);
        }

        public async Task DeleteAsync(Doctor doctor, CancellationToken ct = default)
        {
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<Doctor>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Doctors.Include(d => d.Clinic).AsNoTracking().ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Doctors.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.id == id, ct);
        }

        public async Task UpdateAsync(Doctor doctor, CancellationToken ct = default)
        {
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync(ct);
        }
    }
}
