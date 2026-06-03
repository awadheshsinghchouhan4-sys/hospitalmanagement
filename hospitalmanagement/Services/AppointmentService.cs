using hospitalmanagement.DTOs.Appointment;
using hospitalmanagement.Exceptions;
using hospitalmanagement.Repositories.Interfaces;
using hospitalmanagement.Services.Interfaces;

namespace hospitalmanagement.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(
            IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> BookAppointmentAsync(
            CreateAppointmentDto dto)
        {
            if (dto.AppointmentDate <= DateTime.Now)
            {
                throw new ValidationException(
                    "Appointment date must be in the future.");
            }

            return await _repository
                .BookAppointmentAsync(dto);
        }

        public async Task CancelAppointmentAsync(
            int appointmentId)
        {
            bool result =
                await _repository
                    .CancelAppointmentAsync(
                        appointmentId);

            if (!result)
            {
                throw new NotFoundException(
                    "Appointment not found.");
            }
        }

        public async Task CompleteAppointmentAsync(
            int appointmentId)
        {
            bool result =
                await _repository
                    .CompleteAppointmentAsync(
                        appointmentId);

            if (!result)
            {
                throw new NotFoundException(
                    "Appointment not found.");
            }
        }

        public async Task<IEnumerable<AppointmentResponseDto>>
            GetUpcomingAppointmentsAsync()
        {
            return await _repository
                .GetUpcomingAppointmentsAsync();
        }

        public async Task<IEnumerable<AppointmentResponseDto>>
            GetAppointmentsByDoctorIdAsync(
                int doctorId)
        {
            return await _repository
                .GetAppointmentsByDoctorIdAsync(
                    doctorId);
        }
    }
}
