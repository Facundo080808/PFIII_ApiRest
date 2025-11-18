using Microsoft.EntityFrameworkCore;
using PFIII_ApiRest.Data;
using PFIII_ApiRest.DTOs.Appointments;
using PFIII_ApiRest.DTOs.Users;
using PFIII_ApiRest.Models;
using PFIII_ApiRest.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace PFIII_ApiRest.Services.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        // Create
        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = dto.Role,
                PasswordHash = HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAppointmentsCount = 0
            };
        }
        // Login
        public async Task<UserResponseDto?> LoginAsync(UserLoginDto dto)
        {
            var hashedPassword = HashPassword(dto.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.PasswordHash == hashedPassword);

            if (user == null)
                return null;

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        // Read por Id
        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.CreatedAppointments)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAppointmentsCount = user.CreatedAppointments.Count
            };
        }
        //Read Details by ID
         public async Task<UserDetailDto?> GetUserDetailsByIdAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.CreatedAppointments)
                    .ThenInclude(a => a.Patient)
                .Include(u => u.CreatedAppointments)
                    .ThenInclude(a => a.Doctor)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            return new UserDetailDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,

                Appointments = user.CreatedAppointments
                    .Select(a => new AppointmentResponseDto
                    {
                        Id = a.Id,
                        Date = a.Date,
                        Reason = a.Reason,
                        Price = a.Price,
                        PatientFullName = a.Patient?.FullName,
                        DoctorFullName = a.Patient?.FullName
                    })
                    .ToList()
            };
        }

        // Read todos
        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.CreatedAppointments)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAppointmentsCount = u.CreatedAppointments.Count
                })
                .ToListAsync();
        }

        // Update
        public async Task<UserResponseDto?> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            var user = await _context.Users
                .Include(u => u.CreatedAppointments)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            if (!string.IsNullOrEmpty(dto.FullName))
                user.FullName = dto.FullName;

            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.Role))
                user.Role = dto.Role;

            await _context.SaveChangesAsync();

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                CreatedAppointmentsCount = user.CreatedAppointments.Count
            };
        }

        // DElete
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // Hash simple (mejorable con Identity, pero suficiente para tu API)
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
