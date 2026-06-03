using hospitalmanagement.Data;
using hospitalmanagement.DTOs;
using hospitalmanagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using static hospitalmanagement.DTOs.CreateDoctorDto;

namespace hospitalmanagement.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DbHelper _dbHelper;

        public DoctorRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // Add Doctor
        public async Task<int> AddDoctorAsync(CreateDoctorDto dto)
        {
            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand("sp_AddDoctor", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@DoctorCode",
                dto.DoctorCode);

            command.Parameters.AddWithValue(
                "@FullName",
                dto.FullName);

            command.Parameters.AddWithValue(
                "@Specialization",
                dto.Specialization);

            command.Parameters.AddWithValue(
                "@Phone",
                dto.Phone);

            command.Parameters.AddWithValue(
                "@ConsultationFee",
                dto.ConsultationFee);

            await connection.OpenAsync();

            object result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // Get All Doctors
        public async Task<IEnumerable<DoctorResponseDto>>
            GetAllDoctorsAsync()
        {
            List<DoctorResponseDto> doctors = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand("sp_GetAllDoctors", connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new DoctorResponseDto
                {
                    DoctorId = Convert.ToInt32(
                        reader["DoctorId"]),

                    DoctorCode = reader["DoctorCode"]
                        .ToString()!,

                    FullName = reader["FullName"]
                        .ToString()!,

                    Specialization = reader["Specialization"]
                        .ToString()!,

                    Phone = reader["Phone"]
                        .ToString()!,

                    ConsultationFee = Convert.ToDecimal(
                        reader["ConsultationFee"]),

                    IsAvailable =
                        Convert.ToBoolean(reader["IsAvailable"])
                });
            }

            return doctors;
        }

        // Get Doctors By Specialization and Availability
        public async Task<IEnumerable<DoctorResponseDto>>
            GetDoctorsBySpecialAndAvailability(
                string specialization)
        {
            List<DoctorResponseDto> doctors = new();

            using SqlConnection connection =
                _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand(
                    "sp_GetDoctorsBySpecialAndAvailability",
                    connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Specialization",
                specialization);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new DoctorResponseDto
                {
                    DoctorId = Convert.ToInt32(
                        reader["DoctorId"]),

                    DoctorCode = reader["DoctorCode"]
                        .ToString()!,

                    FullName = reader["FullName"]
                        .ToString()!,

                    Specialization = reader["Specialization"]
                        .ToString()!,

                    Phone = reader["Phone"]
                        .ToString()!,

                    ConsultationFee = Convert.ToDecimal(
                        reader["ConsultationFee"]),

                    IsAvailable = Convert.ToBoolean(
                        reader["IsAvailable"])
                });
            }

            return doctors;
        }
    }
}
