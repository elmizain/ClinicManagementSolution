using AutoMapper;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;


namespace ClinicManagement.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient>_patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> PatientRepository,IMapper mapper)
        {
           _patientRepository = PatientRepository;
            _mapper = mapper;
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"Patient with the phone '{dto.Phone}' already exists. ");

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            await _patientRepository.DeleteAsync(patient, ct);

            return true;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var Patient = await _patientRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PatientDto>>(Patient);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return null;

            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"Patient with the phone '{dto.Phone}' already exists. ");

            _mapper.Map(dto, patient);

            await _patientRepository.UpdateAsync(patient, ct);
            return true;
        }
    }
}
