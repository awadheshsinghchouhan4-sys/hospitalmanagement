using hospitalmanagement.DTOs.Reports;

namespace hospitalmanagement.Repositories.Interfaces
{
    public interface IReportRepository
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
