namespace hospitalmanagement.DTOs.Reports
{
    public class DuplicateBookingDto
    {
        public string PatientName { get; set; } = string.Empty;

        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }
    }
}
