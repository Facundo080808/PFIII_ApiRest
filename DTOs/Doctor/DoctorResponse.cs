namespace PFIII_ApiRest.DTOs.Doctors
{
    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public int DNI { get; set; }
        public int PatientCount { get; set; }
        public int AppointmentCount { get; set; }
    }
}
