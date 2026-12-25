using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinicExists = await _doctorRepository.ClinicExistsAsync(dto.ClinicId, ct);
            if (!clinicExists)
                throw new KeyNotFoundException($"Clinic with Id {dto.ClinicId} was not found.");

            var doctor = _mapper.Map<Doctor>(dto);
            var created = await _doctorRepository.AddAsync(doctor, ct);

            
            var createdWithClinic = await _doctorRepository.GetByIdAsync(created.id, ct) ?? created;
            return _mapper.Map<DoctorDto>(createdWithClinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }

        public async Task<List<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<List<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetByIdAsync(id, ct);
            return doctors is null ? null : _mapper.Map<DoctorDto>(doctors);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            var clinicExists = await _doctorRepository.ClinicExistsAsync(dto.ClinicId, ct);
            if (!clinicExists)
                throw new KeyNotFoundException($"Clinic with Id {dto.ClinicId} was not found.");

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }
    }
}
