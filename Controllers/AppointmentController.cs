using Microsoft.AspNetCore.Mvc;
using PFIII_ApiRest.DTOs.Appointments;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<ActionResult<List<AppointmentResponseDto>>> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return Ok(appointments);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentResponseDto>> GetById(int id)
        {
            var appt = await _appointmentService.GetByIdAsync(id);
            if (appt == null) return NotFound($"No se encontró el turno con id {id}");

            return Ok(appt);
        }
        // ✅ GET BY ID DETAILED
        [HttpGet("detail/{id}")]
        public async Task<ActionResult<AppointmentDetailDto>> GetByIdDetailed(int id)
        {
            var appt = await _appointmentService.GetByIdDetailedAsync(id);
            if (appt == null) return NotFound($"No se encontró el turno con id {id}");

            return Ok(appt);
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<ActionResult<AppointmentResponseDto>> Create(AppointmentCreateDto dto)
        {
            var appt = await _appointmentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = appt.Id }, appt);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult<AppointmentResponseDto>> Update(int id, AppointmentUpdateDto dto)
        {
            var updated = await _appointmentService.UpdateAsync(id, dto);
            if (updated == null) return NotFound($"No se encontró el turno con id {id}");

            return Ok(updated);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _appointmentService.DeleteAsync(id);
            if (!deleted) return NotFound($"No se encontró el turno con id {id}");

            return NoContent();
        }
    }
}
