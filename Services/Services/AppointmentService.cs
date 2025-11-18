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
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;

        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<AppointmentResponseDto>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.CreatedByUser)
                .Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    Date = a.Date,
                    Reason = a.Reason,
                    Price = a.Price,
                    PatientId = a.PatientId,
                    PatientFullName = a.Patient.FullName,
                    DoctorId = a.DoctorId,
                    DoctorFullName = a.Doctor.FullName,
                    CreatedByUserId = a.CreatedByUserId,
                    UserFullName = a.CreatedByUser.FullName
                })
                .ToListAsync();
        }

        // GET BY ID
        public async Task<AppointmentResponseDto?> GetByIdAsync(int id)
        {
            var a = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.CreatedByUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (a == null) return null;

            return new AppointmentResponseDto
            {
                Id = a.Id,
                Date = a.Date,
                Reason = a.Reason,
                Price = a.Price,
                PatientId = a.PatientId,
                PatientFullName = a.Patient?.FullName,
                DoctorId = a.DoctorId,
                DoctorFullName = a.Doctor?.FullName,
                CreatedByUserId = a.CreatedByUserId,
                UserFullName = a.CreatedByUser?.FullName
            };
        }
        //GET DETAILED BY ID
        public async Task<AppointmentDetailDto?> GetByIdDetailedAsync(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.CreatedByUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return null;

            return new AppointmentDetailDto
            {
                Id = appointment.Id,
                Date = appointment.Date,
                Reason = appointment.Reason,
                Price = appointment.Price,

                Patient = appointment.Patient == null ? null : new PatientResponseDto
                {
                    Id = appointment.Patient.Id,
                    FullName = appointment.Patient.FullName,
                    DNI = appointment.Patient.DNI,
                    PhoneNumber = appointment.Patient.PhoneNumber,
                    Address = appointment.Patient.Address
                },

                Doctor = appointment.Doctor == null ? null : new DoctorResponseDto
                {
                    Id = appointment.Doctor.Id,
                    FullName = appointment.Doctor.FullName,
                    Specialty = appointment.Doctor.Specialty,
                    DNI = appointment.Doctor.DNI
                },

                User = appointment.CreatedByUser == null ? null : new UserResponseDto
                {
                    Id = appointment.CreatedByUser.Id,
                    FullName = appointment.CreatedByUser.FullName,
                    Email = appointment.CreatedByUser.Email,
                    Role = appointment.CreatedByUser.Role
                }
            };
        }

        // CREATE
        public async Task<AppointmentResponseDto> CreateAsync(AppointmentCreateDto dto)
        {
            var appointment = new Appointment
            {
                Date = dto.Date,
                Reason = dto.Reason,
                Price = dto.Price,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                CreatedByUserId = dto.CreatedByUserId
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(appointment.Id);
        }

        // UPDATE
        public async Task<AppointmentResponseDto?> UpdateAsync(int id, AppointmentUpdateDto dto)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return null;

            if (dto.Date.HasValue) appointment.Date = dto.Date.Value;
            if (dto.Reason != null) appointment.Reason = dto.Reason;
            if (dto.Price.HasValue) appointment.Price = dto.Price.Value;
            if (dto.PatientId.HasValue) appointment.PatientId = dto.PatientId;
            if (dto.DoctorId.HasValue) appointment.DoctorId = dto.DoctorId;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return false;

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
