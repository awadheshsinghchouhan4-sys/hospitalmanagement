namespace hospitalmanagement.DTOs.Reports
{
    public class DoctorAppointmentCountDto
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public int TotalAppointments { get; set; }
    }
}
