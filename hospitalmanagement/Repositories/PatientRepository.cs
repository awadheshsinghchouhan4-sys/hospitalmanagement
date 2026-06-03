using hospitalmanagement.Data;
using hospitalmanagement.DTOs;
using hospitalmanagement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace hospitalmanagement.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DbHelper _dbHelper;

        public PatientRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // ADD PATIENT
        public async Task<int> AddPatientAsync(CreatePatientDto dto)
        {
            using SqlConnection con = _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_AddPatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientCode", dto.Code);

            cmd.Parameters.AddWithValue("@FullName", dto.FullName);

            cmd.Parameters.AddWithValue("@DOB", dto.DOB);

            cmd.Parameters.AddWithValue("@Gender", dto.Gender);

            cmd.Parameters.AddWithValue("@Phone", dto.PhoneNumber);

            cmd.Parameters.AddWithValue(
                "@Email",
                (object?)dto.Email ?? DBNull.Value);

            await con.OpenAsync();

            var result = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // GET ALL ACTIVE PATIENTS
        public async Task<List<PatientResponseDto>> GetAllPatientsAsync()
        {
            List<PatientResponseDto> patients = new();

            using SqlConnection con = _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_GetActivePatients", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new PatientResponseDto
                {
                    Id = Convert.ToInt32(reader["PatientId"]),

                    Code = reader["PatientCode"].ToString()!,

                    FullName = reader["FullName"].ToString()!,

                    DOB = Convert.ToDateTime(reader["DOB"]),

                    Gender = reader["Gender"].ToString()!,

                    PhoneNumber = reader["Phone"].ToString()!,

                    Email = reader["Email"]?.ToString(),

                    IsActive =
                        Convert.ToBoolean(reader["IsActive"])
                });
            }

            return patients;
        }

        // GET PATIENT BY ID
        public async Task<PatientResponseDto?> GetPatientByIdAsync(int id)
        {
            PatientResponseDto? patient = null;

            using SqlConnection con = _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_GetPatientById", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId", id);

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                patient = new PatientResponseDto
                {
                    Id = Convert.ToInt32(reader["PatientId"]),

                    Code = reader["PatientCode"].ToString()!,

                    FullName = reader["FullName"].ToString()!,

                    DOB = Convert.ToDateTime(reader["DOB"]),

                    Gender = reader["Gender"].ToString()!,

                    PhoneNumber = reader["Phone"].ToString()!,

                    Email = reader["Email"]?.ToString(),

                    IsActive =
                        Convert.ToBoolean(reader["IsActive"])
                };
            }

            return patient;
        }

        // UPDATE PATIENT
        public async Task<bool> UpdatePatientAsync(
            int id,
            UpdatePatientDto dto)
        {
            using SqlConnection con = _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_UpdatePatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId", id);

            cmd.Parameters.AddWithValue("@FullName", dto.FullName);

            cmd.Parameters.AddWithValue("@DOB", dto.DOB);

            cmd.Parameters.AddWithValue("@Gender", dto.Gender);

            cmd.Parameters.AddWithValue("@Phone", dto.PhoneNumber);

            cmd.Parameters.AddWithValue(
                "@Email",
                (object?)dto.Email ?? DBNull.Value);

            await con.OpenAsync();

            int rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // DEACTIVATE PATIENT
        public async Task<bool> DeactivatePatientAsync(int id)
        {
            using SqlConnection con = _dbHelper.GetConnection();

            using SqlCommand cmd =
                new SqlCommand("sp_DeactivatePatient", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PatientId", id);

            await con.OpenAsync();

            int rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
