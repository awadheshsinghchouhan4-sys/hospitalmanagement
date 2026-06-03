using hospitalmanagement.DTOs.Appointment;

namespace hospitalmanagement.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<int> BookAppointmentAsync(CreateAppointmentDto dto);

        Task<bool> CancelAppointmentAsync(int appointmentId);

        Task<bool> CompleteAppointmentAsync(int appointmentId);

        Task<IEnumerable<AppointmentResponseDto>>
            GetUpcomingAppointmentsAsync();

        Task<IEnumerable<AppointmentResponseDto>>
            GetAppointmentsByDoctorIdAsync(int doctorId);
    }
}
