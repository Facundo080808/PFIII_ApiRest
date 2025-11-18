using PFIII_ApiRest.DTOs.Appointments;

namespace PFIII_ApiRest.DTOs.Users
{
    public class UserDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public List<AppointmentResponseDto>Appointments { get; set; }
    }
}
