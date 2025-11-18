using PFIII_ApiRest.DTOs.Patients;

namespace PFIII_ApiRest.Services.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientResponseDto>> GetAllAsync();
        Task<PatientDetailDto?> GetByIdDetailedAsync(int id);
        Task<PatientResponseDto?> GetByIdAsync(int id);
        Task<PatientResponseDto> CreateAsync(PatientCreateDto dto);
        Task<PatientResponseDto?> UpdateAsync(int id, PatientUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
