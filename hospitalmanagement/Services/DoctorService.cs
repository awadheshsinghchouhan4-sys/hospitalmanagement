using hospitalmanagement.DTOs;
using hospitalmanagement.Repositories.Interfaces;
using hospitalmanagement.Services.Interfaces;
using static hospitalmanagement.DTOs.CreateDoctorDto;

namespace hospitalmanagement.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(
            IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<int> AddDoctorAsync(
            CreateDoctorDto dto)
        {
            return await _doctorRepository
                .AddDoctorAsync(dto);
        }

        public async Task<IEnumerable<DoctorResponseDto>>
            GetAllDoctorsAsync()
        {
            return await _doctorRepository
                .GetAllDoctorsAsync();
        }

        public async Task<IEnumerable<DoctorResponseDto>>
            GetDoctorsBySpecialAndAvailability(
                string specialization)
        {
            return await _doctorRepository
                .GetDoctorsBySpecialAndAvailability(
                    specialization);
        }
    }
}
