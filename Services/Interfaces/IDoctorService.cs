using PFIII_ApiRest.DTOs.Doctors;

namespace PFIII_ApiRest.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<List<DoctorResponseDto>> GetAllAsync();
        Task<DoctorResponseDto?> GetByIdAsync(int id);
        Task<DoctorDetailDto?>GetDoctorByIdDetailedAsync(int id);
        Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto);
        Task<DoctorResponseDto?> UpdateAsync(int id, DoctorUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
