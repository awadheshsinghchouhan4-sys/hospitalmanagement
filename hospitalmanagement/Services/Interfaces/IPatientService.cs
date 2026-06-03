using hospitalmanagement.DTOs;

namespace hospitalmanagement.Services.Interfaces
{
    public interface IPatientService
    {
        Task<int> AddPatientAsync(CreatePatientDto dto);

        Task<List<PatientResponseDto>> GetAllPatientsAsync();

        Task<PatientResponseDto> GetPatientByIdAsync(int id);

        Task UpdatePatientAsync(int id, UpdatePatientDto dto);

        Task<bool> DeactivatePatientAsync(int id);
    }
}
