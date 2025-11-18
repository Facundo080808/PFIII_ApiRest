using Microsoft.EntityFrameworkCore;
using PFIII_ApiRest.Data;
using PFIII_ApiRest.DTOs.Appointments;
using PFIII_ApiRest.DTOs.Doctors;
using PFIII_ApiRest.DTOs.Patients;
using PFIII_ApiRest.DTOs.Users;
using PFIII_ApiRest.Models;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Services.Services
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _context;

        public PatientService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<PatientResponseDto>> GetAllAsync()
        {
            return await _context.Patients
                .Include(p => p.Appointments)
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    DNI = p.DNI,
                    PhoneNumber = p.PhoneNumber,
                    Address = p.Address,
                    AppointmentCount = p.Appointments.Count
                })
                .ToListAsync();
        }

        // GET BY ID
        public async Task<PatientResponseDto?> GetByIdAsync(int id)
        {
            var p = await _context.Patients
                .Include(p => p.Appointments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (p == null) return null;

            return new PatientResponseDto
            {
                Id = p.Id,
                FullName = p.FullName,
                DNI = p.DNI,
                PhoneNumber = p.PhoneNumber,
                Address = p.Address,
                AppointmentCount = p.Appointments.Count
            };
        }

        //GET DETAILED BY ID
        public async Task<PatientDetailDto?> GetByIdDetailedAsync(int id)
        {
            var p = await _context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.CreatedByUser)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (p == null) return null;

            return new PatientDetailDto
            {
                Id = p.Id,
                FullName = p.FullName,
                DNI = p.DNI,
                PhoneNumber = p.PhoneNumber,
                Address = p.Address,

                Appointments = p.Appointments.Select(a => new AppointmentDetailDto
                {
                    Id = a.Id,
                    Date = a.Date,
                    Reason = a.Reason,
                    Price = a.Price,

                    Doctor = a.Doctor == null ? null : new DoctorResponseDto
                    {
                        Id = a.Doctor.Id,
                        FullName = a.Doctor.FullName,
                        Specialty = a.Doctor.Specialty
                    },

                    User = a.CreatedByUser == null ? null : new UserResponseDto
                    {
                        Id = a.CreatedByUser.Id,
                        FullName = a.CreatedByUser.FullName
                    }

                }).ToList()
            };
        }

        // CREATE
        public async Task<PatientResponseDto> CreateAsync(PatientCreateDto dto)
        {
            var patient = new Patient
            {
                FullName = dto.FullName,
                DNI = dto.DNI,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(patient.Id);
        }

        // UPDATE
        public async Task<PatientResponseDto?> UpdateAsync(int id, PatientUpdateDto dto)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return null;

            if (dto.FullName != null) patient.FullName = dto.FullName;
            if (dto.DNI != null) patient.DNI = dto.DNI;
            if (dto.PhoneNumber != null) patient.PhoneNumber = dto.PhoneNumber;
            if (dto.Address != null) patient.Address = dto.Address;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return false;

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
