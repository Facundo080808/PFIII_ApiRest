namespace PFIII_ApiRest.DTOs.Users
{
    public class UserCreateDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }

        // Contraseña en texto plano para crear el usuario
        public string Password { get; set; }

        public string Role { get; set; }
    }
}
