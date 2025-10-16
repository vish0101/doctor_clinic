using backend_api.DTOs;
using backend_api.ExceptionHandler;
using backend_api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend_api.Controllers
{
    [Route("api/bookings")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public BookingsController(IBookingService bookingService, IPatientService patientService,
            IDoctorService doctorService)
        {
            _bookingService = bookingService;
            _patientService = patientService;
            _doctorService = doctorService;
        }


        //doctor/bookingss
        [HttpGet]
        public async Task<IActionResult> GetAllAppointment()
        {
            // Get role
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(roleClaim))
                return Unauthorized("Role not found in token");

            var role = roleClaim;
            
            // Now you can use both userId and role
            if (role == "Doctor")
            {
                var patients = await _bookingService.GetAllBookingsAsync();
                if (patients == null)
                    throw new NotFoundException("No patients found");

                return Ok(patients);
            }
            else if (role == "Patient")
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                    return Unauthorized("User ID not found in token");

                var userId = Guid.Parse(userIdClaim);
                var patient = await _bookingService.GetBookingsByPatientAsync(userIdClaim);

                if (patient == null)
                    return NotFound();

                return Ok(patient);
            }
            else            
                return Forbid("User role not authorized");
            
        }

        [HttpPatch("{bookingId}/status")]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, [FromBody] UpdateBookingStatusDTO dto)
        {
            // Get current user's ID and role
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value; // "Doctor" or "Patient"

            if (userId == null || role == null)
                return Unauthorized();

            bool updatedByDoctor = role.Equals("Doctor", StringComparison.OrdinalIgnoreCase);

            var updatedBooking = await _bookingService.UpdateBookingStatusAsync(bookingId, dto.Status, updatedByDoctor);

            if (updatedBooking == null) return NotFound();

            return Ok(updatedBooking);
        }


        [Authorize(Roles ="Patient")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, [FromBody] UpdateBookingDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object>("Invalid request", null));

            try
            {
                var updatedBooking = await _bookingService.UpdateBookingAsync(id, dto);

                return Ok(new ApiResponse<UpdateBookingResponse>(
                    "Booking updated successfully",
                    updatedBooking
                ));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>(ex.Message, null));
            }
        }

    }
}
