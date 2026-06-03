using hospitalmanagement.DTOs.Appointment;

namespace hospitalmanagement.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<int> BookAppointmentAsync(CreateAppointmentDto dto);

        Task CancelAppointmentAsync(int appointmentId);

        Task CompleteAppointmentAsync(int appointmentId);

        Task<IEnumerable<AppointmentResponseDto>>
            GetUpcomingAppointmentsAsync();

        Task<IEnumerable<AppointmentResponseDto>>
            GetAppointmentsByDoctorIdAsync(int doctorId);
    }
}
