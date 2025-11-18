using PFIII_ApiRest.DTOs.Users;

namespace PFIII_ApiRest.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> CreateUserAsync(UserCreateDto dto);
        Task<UserResponseDto?> LoginAsync(UserLoginDto dto);
        Task<UserResponseDto?> GetUserByIdAsync(int id);
        Task<UserDetailDto?> GetUserDetailsByIdAsync(int id);
        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto?> UpdateUserAsync(int id, UserUpdateDto dto);
        Task<bool> DeleteUserAsync(int id);
    }
}
