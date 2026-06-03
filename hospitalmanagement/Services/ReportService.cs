using hospitalmanagement.DTOs.Reports;
using hospitalmanagement.Repositories.Interfaces;
using hospitalmanagement.Services.Interfaces;

namespace hospitalmanagement.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repository;

        public ReportService(
            IReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentReportAsync()
        {
            return await _repository
                .GetAppointmentReportAsync();
        }

        public async Task<IEnumerable<DoctorAppointmentCountDto>>
            GetDoctorAppointmentCountsAsync()
        {
            return await _repository
                .GetDoctorAppointmentCountsAsync();
        }

        public async Task<IEnumerable<SpecializationRevenueDto>>
            GetRevenueBySpecializationAsync()
        {
            return await _repository
                .GetRevenueBySpecializationAsync();
        }

        public async Task<IEnumerable<DuplicateBookingDto>>
            GetDuplicateBookingsAsync()
        {
            return await _repository
                .GetDuplicateBookingsAsync();
        }

        public async Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentsNext7DaysAsync()
        {
            return await _repository
                .GetAppointmentsNext7DaysAsync();
        }
    }
}
