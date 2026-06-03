using hospitalmanagement.DTOs;
using static hospitalmanagement.DTOs.CreateDoctorDto;

namespace hospitalmanagement.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<int> AddDoctorAsync(CreateDoctorDto dto);

        Task<IEnumerable<DoctorResponseDto>> GetAllDoctorsAsync();

        Task<IEnumerable<DoctorResponseDto>> GetDoctorsBySpecialAndAvailability(string specialization);
    }
}
