namespace PFIII_ApiRest.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        
        public DateTime Date { get; set; }
        public string Reason { get; set; }
        public decimal Price { get; set; }
        // Patient relationship
        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        // Doctor relationship
        public int? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        // User who created the appointment
        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
