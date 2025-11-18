using PFIII_ApiRest.DTOs.Doctors;
using PFIII_ApiRest.DTOs.Patients;
using PFIII_ApiRest.DTOs.Users;

namespace PFIII_ApiRest.DTOs.Appointments
{
    public class AppointmentDetailDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Reason { get; set; }
        public decimal? Price { get; set; }

        // Useful display info
        public PatientResponseDto? Patient { get; set; }
        public DoctorResponseDto? Doctor { get; set; }
        public UserResponseDto? User { get; set; }
    }
}
