using Microsoft.EntityFrameworkCore;
using PFIII_ApiRest.Data;
using PFIII_ApiRest.DTOs.Appointments;
using PFIII_ApiRest.DTOs.Doctors;
using PFIII_ApiRest.Models;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Services.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly AppDbContext _context;

        public DoctorService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL
        public async Task<List<DoctorResponseDto>> GetAllAsync()
        {
            return await _context.Doctors
                .Select(d => new DoctorResponseDto
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Specialty = d.Specialty,
                    DNI = d.DNI,
                    PatientCount = d.Appointments
                        .Where(a => a.PatientId != null)
                        .Select(a => a.PatientId)
                        .Distinct()
                        .Count(),
                    AppointmentCount = d.Appointments.Count
                })
                .ToListAsync();
        }

        // ✅ GET BY ID
        public async Task<DoctorResponseDto?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return null;

            return new DoctorResponseDto
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialty = doctor.Specialty,
                DNI = doctor.DNI,
                PatientCount = doctor.Appointments
                    .Where(a => a.PatientId != null)
                    .Select(a => a.PatientId)
                    .Distinct()
                    .Count(),
                AppointmentCount = doctor.Appointments.Count
            };
        }
        //GET DETAIL BY ID
        public async Task<DoctorDetailDto?> GetDoctorByIdDetailedAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.CreatedByUser)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return null;

            return new DoctorDetailDto
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialty = doctor.Specialty,
                DNI = doctor.DNI,

                Appointments = doctor.Appointments.Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    Date = a.Date,
                    Reason = a.Reason,
                    Price = a.Price,
                    UserFullName = a.CreatedByUser != null ? a.CreatedByUser.FullName : "N/A",
                    PatientFullName = a.Patient != null ? a.Patient.FullName : "N/A",
                    DoctorFullName = doctor.FullName,
                    CreatedByUserId = a.CreatedByUserId,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId
                }).ToList()
            };
        }

        // ✅ CREATE
        public async Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto)
        {
            var doctor = new Doctor
            {
                FullName = dto.FullName,
                Specialty = dto.Specialty,
                DNI = dto.DNI
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(doctor.Id);
        }

        // ✅ UPDATE
        public async Task<DoctorResponseDto?> UpdateAsync(int id, DoctorUpdateDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return null;

            if (dto.FullName != null) doctor.FullName = dto.FullName;
            if (dto.Specialty != null) doctor.Specialty = dto.Specialty;
            if (dto.DNI.HasValue) doctor.DNI = dto.DNI.Value;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // ✅ DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
