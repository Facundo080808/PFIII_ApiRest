using PFIII_ApiRest.DTOs.Appointments;

namespace PFIII_ApiRest.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<AppointmentResponseDto>> GetAllAsync();
        Task<AppointmentResponseDto?> GetByIdAsync(int id);
        Task<AppointmentDetailDto?> GetByIdDetailedAsync(int id);
        Task<AppointmentResponseDto> CreateAsync(AppointmentCreateDto dto);
        Task<AppointmentResponseDto?> UpdateAsync(int id, AppointmentUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
