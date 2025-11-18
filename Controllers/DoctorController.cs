using Microsoft.AspNetCore.Mvc;
using PFIII_ApiRest.DTOs.Doctors;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResponseDto>>> GetAll()
        {
            var doctors = await _doctorService.GetAllAsync();
            return Ok(doctors);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorResponseDto>> GetById(int id)
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            if (doctor == null) return NotFound(new { message = "Doctor not found" });

            return Ok(doctor);
        }
        //GETBYIDDEtails
        [HttpGet("detail/{id}")]
        public async Task<ActionResult<DoctorDetailDto>> GetDetailById(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdDetailedAsync(id);
            if (doctor == null) return NotFound(new { message = "Doctor not found" });

            return Ok(doctor);
        }
        
        // ✅ CREATE
        [HttpPost]
        public async Task<ActionResult<DoctorResponseDto>> Create(DoctorCreateDto dto)
        {
            var created = await _doctorService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult<DoctorResponseDto>> Update(int id, DoctorUpdateDto dto)
        {
            var updated = await _doctorService.UpdateAsync(id, dto);
            if (updated == null) return NotFound(new { message = "Doctor not found" });

            return Ok(updated);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _doctorService.DeleteAsync(id);
            if (!success) return NotFound(new { message = "Doctor not found" });

            return NoContent();
        }
    }
}
