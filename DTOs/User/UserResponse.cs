namespace PFIII_ApiRest.DTOs.Users
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public int CreatedAppointmentsCount { get; set; }
    }
}
