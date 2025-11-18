namespace PFIII_ApiRest.DTOs.Appointments
{
    public class AppointmentCreateDto
    {
        public DateTime Date { get; set; }
        public string Reason { get; set; }
        public decimal Price { get; set; }
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }

        public int? CreatedByUserId { get; set; }
    }
}
