using hospitalmanagement.DTOs;
using static hospitalmanagement.DTOs.CreateDoctorDto;

namespace hospitalmanagement.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<int> AddDoctorAsync(CreateDoctorDto dto);

        Task<IEnumerable<DoctorResponseDto>>
            GetAllDoctorsAsync();

        Task<IEnumerable<DoctorResponseDto>>
            GetDoctorsBySpecialAndAvailability(
                string specialization);
    }
}
