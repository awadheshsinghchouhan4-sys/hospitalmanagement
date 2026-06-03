using hospitalmanagement.DTOs.Reports;

namespace hospitalmanagement.Services.Interfaces
{
    public interface IReportService
    {
        Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentReportAsync();

        Task<IEnumerable<DoctorAppointmentCountDto>>
            GetDoctorAppointmentCountsAsync();

        Task<IEnumerable<SpecializationRevenueDto>>
            GetRevenueBySpecializationAsync();

        Task<IEnumerable<DuplicateBookingDto>>
            GetDuplicateBookingsAsync();

        Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentsNext7DaysAsync();
    }
}
