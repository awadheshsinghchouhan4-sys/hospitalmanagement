namespace hospitalmanagement.DTOs.Appointment
{
    public class UpdateAppointmentStatusDto
    {
        public int AppointmentId { get; set; }
        public string Status { get; set; } = string.Empty; // Completed / Cancelled
    }
}
