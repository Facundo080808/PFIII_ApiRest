using Microsoft.AspNetCore.Mvc;
using PFIII_ApiRest.DTOs.Patients;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<List<PatientResponseDto>>> GetAll()
        {
            var patients = await _patientService.GetAllAsync();
            return Ok(patients);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientResponseDto>> GetById(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null)
                return NotFound($"No se encontró el paciente con id {id}");

            return Ok(patient);
        }
        //GET BY ID DETAILED
        [HttpGet("detailed/{id}")]
        public async Task<ActionResult<PatientDetailDto>> GetDetailedById(int id)
        {
            var patient = await _patientService.GetByIdDetailedAsync(id);
            if (patient == null)
                return NotFound($"No se encontró el paciente con id {id}");

            return Ok(patient);
        }
        // CREATE
        [HttpPost]
        public async Task<ActionResult<PatientResponseDto>> Create(PatientCreateDto dto)
        {
            var patient = await _patientService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = patient.Id },
                patient
            );
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult<PatientResponseDto>> Update(int id, PatientUpdateDto dto)
        {
            var updated = await _patientService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound($"No se encontró el paciente con id {id}");

            return Ok(updated);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _patientService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"No se encontró el paciente con id {id}");

            return NoContent();
        }
    }
}
