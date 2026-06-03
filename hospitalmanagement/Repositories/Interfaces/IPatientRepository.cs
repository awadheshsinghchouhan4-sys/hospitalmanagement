using hospitalmanagement.DTOs;

namespace hospitalmanagement.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<int> AddPatientAsync(CreatePatientDto dto);

        Task<List<PatientResponseDto>> GetAllPatientsAsync();

        Task<PatientResponseDto?> GetPatientByIdAsync(int id);

        Task<bool> UpdatePatientAsync(int id, UpdatePatientDto dto);

        Task<bool> DeactivatePatientAsync(int id);
    }
}
