using hospitalmanagement.Data;
using hospitalmanagement.DTOs.Reports;
using hospitalmanagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace hospitalmanagement.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly DbHelper _dbHelper;

        public ReportRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentReportAsync()
        {
            List<AppointmentReportDto> reports = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetAppointmentReport",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(new AppointmentReportDto
                {
                    PatientName =
                        reader["PatientName"].ToString()!,

                    DoctorName =
                        reader["DoctorName"].ToString()!,

                    Specialization =
                        reader["Specialization"].ToString()!,

                    AppointmentDate =
                        Convert.ToDateTime(
                            reader["AppointmentDate"]),

                    Status =
                        reader["Status"].ToString()!,

                    ConsultationFee =
                        Convert.ToDecimal(
                            reader["ConsultationFee"])
                });
            }

            return reports;
        }

        // FIX 2: Corrected SP name from sp_GetDoctorAppointmentCount to sp_GetDoctorAppointmentCounts
        public async Task<IEnumerable<DoctorAppointmentCountDto>>
            GetDoctorAppointmentCountsAsync()
        {
            List<DoctorAppointmentCountDto> doctors = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetDoctorAppointmentCounts",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new DoctorAppointmentCountDto
                {
                    DoctorId =
                        Convert.ToInt32(
                            reader["DoctorId"]),

                    DoctorName =
                        reader["DoctorName"].ToString()!,

                    TotalAppointments =
                        Convert.ToInt32(
                            reader["TotalAppointments"])
                });
            }

            return doctors;
        }

        public async Task<IEnumerable<SpecializationRevenueDto>>
            GetRevenueBySpecializationAsync()
        {
            List<SpecializationRevenueDto> revenues = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetRevenueBySpecialization",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                revenues.Add(new SpecializationRevenueDto
                {
                    Specialization =
                        reader["Specialization"]
                        .ToString()!,

                    TotalRevenue =
                        Convert.ToDecimal(
                            reader["TotalRevenue"])
                });
            }

            return revenues;
        }

        public async Task<IEnumerable<DuplicateBookingDto>>
            GetDuplicateBookingsAsync()
        {
            List<DuplicateBookingDto> bookings = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetDuplicateBookings",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                bookings.Add(new DuplicateBookingDto
                {
                    PatientName =
                        reader["PatientName"]
                        .ToString()!,

                    DoctorName =
                        reader["DoctorName"]
                        .ToString()!,

                    AppointmentDate =
                        Convert.ToDateTime(
                            reader["AppointmentDate"])
                });
            }

            return bookings;
        }

        public async Task<IEnumerable<AppointmentReportDto>>
            GetAppointmentsNext7DaysAsync()
        {
            List<AppointmentReportDto> appointments = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetAppointmentsNext7Days",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new AppointmentReportDto
                {
                    PatientName =
                        reader["PatientName"]
                        .ToString()!,

                    DoctorName =
                        reader["DoctorName"]
                        .ToString()!,

                    Specialization =
                        reader["Specialization"]
                        .ToString()!,

                    AppointmentDate =
                        Convert.ToDateTime(
                            reader["AppointmentDate"]),

                    Status =
                        reader["Status"]
                        .ToString()!,

                    ConsultationFee =
                        Convert.ToDecimal(
                            reader["ConsultationFee"])
                });
            }

            return appointments;
        }
    }
}
