namespace PFIII_ApiRest.DTOs.Patients
{
    public class PatientResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string DNI { get; set; }

        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public int AppointmentCount { get; set; }
    }
}
