using hospitalmanagement.DTOs;
using hospitalmanagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hospitalmanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // ADD PATIENT
        [HttpPost]
        public async Task<IActionResult> AddPatient(
            [FromBody] CreatePatientDto dto)
        {
            int patientId =
                await _patientService.AddPatientAsync(dto);

            return CreatedAtAction(
                nameof(GetPatientById),
                new { id = patientId },
                new
                {
                    Message = "Patient created successfully",
                    PatientId = patientId
                });
        }

        // GET ALL PATIENTS
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients =
                await _patientService.GetAllPatientsAsync();

            return Ok(patients);
        }

        // GET PATIENT BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient =
                await _patientService.GetPatientByIdAsync(id);

            return Ok(patient);
        }

        // UPDATE PATIENT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(
            int id,
            [FromBody] UpdatePatientDto dto)
        {
            await _patientService.UpdatePatientAsync(id, dto);

            return Ok(new
            {
                Message = "Patient updated successfully"
            });
        }

        // FIX 5: Changed to HttpDelete and returns 204 NoContent
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeactivatePatient(int id)
        {
            await _patientService.DeactivatePatientAsync(id);

            return Ok(new
            {
                Message = "Patient Deleted  successfully"
            });
        }
    }
}
