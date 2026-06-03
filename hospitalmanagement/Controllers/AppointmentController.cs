using hospitalmanagement.DTOs.Appointment;
using hospitalmanagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hospitalmanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentController(
            IAppointmentService service)
        {
            _service = service;
        }

        // POST: api/Appointment
        [HttpPost]
        public async Task<IActionResult> BookAppointment(
            [FromBody] CreateAppointmentDto dto)
        {
            int appointmentId =
                await _service.BookAppointmentAsync(dto);

            return CreatedAtAction(
                nameof(BookAppointment),
                new { id = appointmentId },
                new
                {
                    AppointmentId = appointmentId,
                    Message = "Appointment booked successfully."
                });
        }

        // PUT: api/Appointment/cancel/1
        [HttpPut("cancel/{appointmentId}")]
        public async Task<IActionResult> CancelAppointment(
            int appointmentId)
        {
            await _service
                .CancelAppointmentAsync(appointmentId);

            return Ok(new
            {
                success = true,
                message = "Appointment cancelled successfully."
            });
        }

        // PUT: api/Appointment/complete/1
        [HttpPut("complete/{appointmentId}")]
        public async Task<IActionResult> CompleteAppointment(
            int appointmentId)
        {
            await _service
                .CompleteAppointmentAsync(appointmentId);

            return Ok(new
            {
                success = true,
                message = "Appointment completed successfully."
            });
        }

        // GET: api/Appointment/upcoming
        [HttpGet("upcoming")]
        public async Task<IActionResult>
            GetUpcomingAppointments()
        {
            var appointments =
                await _service
                    .GetUpcomingAppointmentsAsync();

            return Ok(appointments);
        }

        // GET: api/Appointment/doctor/101
        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult>
            GetAppointmentsByDoctorId(
                int doctorId)
        {
            var appointments =
                await _service
                    .GetAppointmentsByDoctorIdAsync(
                        doctorId);

            return Ok(appointments);
        }
    }
}
