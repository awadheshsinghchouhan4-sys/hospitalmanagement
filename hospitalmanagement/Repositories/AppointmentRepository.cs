using hospitalmanagement.Data;
using hospitalmanagement.DTOs.Appointment;
using hospitalmanagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace hospitalmanagement.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DbHelper _dbHelper;

        public AppointmentRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<int> BookAppointmentAsync(
            CreateAppointmentDto dto)
        {
            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_BookAppointment",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@PatientId",
                dto.PatientId);

            command.Parameters.AddWithValue(
                "@DoctorId",
                dto.DoctorId);

            command.Parameters.AddWithValue(
                "@AppointmentDate",
                dto.AppointmentDate);

            await connection.OpenAsync();

            object result =
                await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> CancelAppointmentAsync(
            int appointmentId)
        {
            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_CancelAppointment",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@AppointmentId",
                appointmentId);

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> CompleteAppointmentAsync(
            int appointmentId)
        {
            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_CompleteAppointment",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@AppointmentId",
                appointmentId);

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<AppointmentResponseDto>>
            GetUpcomingAppointmentsAsync()
        {
            List<AppointmentResponseDto> appointments = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetUpcomingAppointments",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(
                    new AppointmentResponseDto
                    {
                        AppointmentId =
                            Convert.ToInt32(
                                reader["AppointmentId"]),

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
                            .ToString()!
                    });
            }

            return appointments;
        }

        // FIX 4: Reads DoctorName and Specialization now returned by the fixed SP
        public async Task<IEnumerable<AppointmentResponseDto>>
            GetAppointmentsByDoctorIdAsync(
                int doctorId)
        {
            List<AppointmentResponseDto> appointments = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetAppointmentsByDoctor",
                    connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@DoctorId",
                doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(
                    new AppointmentResponseDto
                    {
                        AppointmentId =
                            Convert.ToInt32(
                                reader["AppointmentId"]),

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
                            .ToString()!
                    });
            }

            return appointments;
        }
    }
}
