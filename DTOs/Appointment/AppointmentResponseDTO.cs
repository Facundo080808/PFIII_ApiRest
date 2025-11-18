namespace PFIII_ApiRest.DTOs.Appointments
{
    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Reason { get; set; }
        public decimal? Price { get; set; }
        // Relationship IDs
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? CreatedByUserId { get; set; }

        // Useful display info
        public string? PatientFullName { get; set; }
        public string? DoctorFullName { get; set; }
        public string? UserFullName { get; set; }
    }
}
