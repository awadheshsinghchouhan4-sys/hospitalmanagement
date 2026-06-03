using hospitalmanagement.DTOs;
using hospitalmanagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static hospitalmanagement.DTOs.CreateDoctorDto;

namespace hospitalmanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(
            IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // Add Doctor
        [HttpPost]
        public async Task<IActionResult> AddDoctor(
            [FromBody] CreateDoctorDto dto)
        {
            int doctorId =
                await _doctorService
                    .AddDoctorAsync(dto);

            return CreatedAtAction(
                nameof(GetAllDoctors),
                new { id = doctorId },
                new
                {
                    Message = "Doctor created successfully.",
                    DoctorId = doctorId
                });
        }

        // Get All Doctors
        [HttpGet]
        public async Task<IActionResult>
            GetAllDoctors()
        {
            var doctors =
                await _doctorService
                    .GetAllDoctorsAsync();

            return Ok(doctors);
        }

        // Get Doctors By Specialization and Availability
        // FIX 6: Fixed typo in route Avibility -> Availability
        [HttpGet("specialization/Availability/{specialization}")]
        public async Task<IActionResult>
            GetDoctorsBySpecialization(
                string specialization)
        {
            var doctors =
                await _doctorService
                    .GetDoctorsBySpecialAndAvailability(
                        specialization);

            return Ok(doctors);
        }
    }
}
