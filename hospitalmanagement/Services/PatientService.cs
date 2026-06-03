using hospitalmanagement.DTOs;
using hospitalmanagement.Exceptions;
using hospitalmanagement.Repositories.Interfaces;
using hospitalmanagement.Services.Interfaces;

namespace hospitalmanagement.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        // ADD PATIENT
        public async Task<int> AddPatientAsync(CreatePatientDto dto)
        {
            ValidatePatient(dto.DOB, dto.Gender);

            int patientId = await _patientRepository.AddPatientAsync(dto);

            return patientId;
        }

        // GET ALL PATIENTS
        public async Task<List<PatientResponseDto>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllPatientsAsync();
        }

        // GET PATIENT BY ID
        public async Task<PatientResponseDto> GetPatientByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid patient id");
            }

            PatientResponseDto? patient =
                await _patientRepository.GetPatientByIdAsync(id);

            if (patient == null)
            {
                throw new NotFoundException("Patient not found");
            }

            return patient;
        }

        // UPDATE PATIENT
        public async Task UpdatePatientAsync(int id, UpdatePatientDto dto)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid patient id");
            }

            ValidatePatient(dto.DOB, dto.Gender);

            PatientResponseDto? existingPatient =
                await _patientRepository.GetPatientByIdAsync(id);

            if (existingPatient == null)
            {
                throw new NotFoundException("Patient not found");
            }

            bool updated =
                await _patientRepository.UpdatePatientAsync(id, dto);

            if (!updated)
            {
                throw new Exception("Failed to update patient");
            }
        }

        // DEACTIVATE PATIENT
        public async Task<bool> DeactivatePatientAsync(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid patient id");
            }

            PatientResponseDto? existingPatient =
                await _patientRepository.GetPatientByIdAsync(id);

            if (existingPatient == null)
            {
                throw new NotFoundException("Patient not found");
            }

            bool deleted =
                await _patientRepository.DeactivatePatientAsync(id);

            if (!deleted)
            {
                throw new Exception("Failed to deactivate patient");
            }

            return deleted;
        }

        // PRIVATE VALIDATION METHOD
        private void ValidatePatient(DateTime dob, string gender)
        {
            if (dob > DateTime.Now)
            {
                throw new ValidationException(
                    "Date of birth cannot be a future date");
            }

            string[] validGenders =
            {
                "male",
                "female",
                "other"
            };

            if (!validGenders.Contains(gender.ToLower()))
            {
                throw new ValidationException(
                    "Invalid gender. Accepted values: male, female, other");
            }
        }
    }
}
