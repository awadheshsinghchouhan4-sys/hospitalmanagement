namespace hospitalmanagement.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";
        public DateTime? CancelledAt { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsValidAppointmentDate()
        {
            return AppointmentDate > DateTime.Now;
        }

        public bool CanCancel()
        {
            return Status == "Scheduled";
        }

        public bool CanComplete()
        {
            return Status == "Scheduled";
        }

        public void Cancel()
        {
            if (!CanCancel())
                throw new InvalidOperationException("Only scheduled appointments can be cancelled");

            Status = "Cancelled";
            CancelledAt = DateTime.Now;
        }

        public void Complete()
        {
            if (!CanComplete())
                throw new InvalidOperationException("Only scheduled appointments can be completed");

            Status = "Completed";
        }
    }
}
