using hospitalmanagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace hospitalmanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _service;

        public ReportController(
            IReportService service)
        {
            _service = service;
        }

        // GET: api/Report/appointments
        [HttpGet("appointments")]
        public async Task<IActionResult>
            GetAppointmentReport()
        {
            var result =
                await _service
                    .GetAppointmentReportAsync();

            return Ok(result);
        }

        // GET: api/Report/doctor-appointments
        [HttpGet("doctor-appointments")]
        public async Task<IActionResult>
            GetDoctorAppointmentCounts()
        {
            var result =
                await _service
                    .GetDoctorAppointmentCountsAsync();

            return Ok(result);
        }

        // GET: api/Report/revenue-by-specialization
        [HttpGet("revenue-by-specialization")]
        public async Task<IActionResult>
            GetRevenueBySpecialization()
        {
            var result =
                await _service
                    .GetRevenueBySpecializationAsync();

            return Ok(result);
        }

        // GET: api/Report/duplicate-bookings
        [HttpGet("duplicate-bookings")]
        public async Task<IActionResult>
            GetDuplicateBookings()
        {
            var result =
                await _service
                    .GetDuplicateBookingsAsync();

            return Ok(result);
        }

        // GET: api/Report/next-7-days
        [HttpGet("next-7-days")]
        public async Task<IActionResult>
            GetAppointmentsNext7Days()
        {
            var result =
                await _service
                    .GetAppointmentsNext7DaysAsync();

            return Ok(result);
        }
    }
}
