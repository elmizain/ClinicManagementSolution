using ClinicManagement.DTOs.Patients;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllAsync(ct));
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var Patient = await _patientService.GetByIdAsync(id, ct);
            return Patient is null ? NotFound() : Ok(Patient);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<PatientDto>> Update(int id, UpdatePatientDto dto, CancellationToken ct)
        {
            return await _patientService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> Delete(int id, CancellationToken ct)
        {
            return await _patientService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
