using PFIII_ApiRest.DTOs.Appointments;

namespace PFIII_ApiRest.DTOs.Doctors
{
    public class DoctorDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public int DNI { get; set; }
        public List<AppointmentResponseDto>Appointments { get; set; }
    }
}
