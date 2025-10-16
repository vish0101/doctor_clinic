using backend_api.DTOs;
using backend_api.ExceptionHandler;
using backend_api.Models;
using backend_api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static System.Reflection.Metadata.BlobBuilder;

namespace backend_api.Controllers
{
    [Route("api/patient")]
    [ApiController]
    [Authorize(Roles ="Patient")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly IBookingService _bookingService;

        public PatientsController(IPatientService patientService, IBookingService bookingService)
        {
            _patientService = patientService;
            _bookingService = bookingService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetPatientProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User ID not found in token");

            var userId = Guid.Parse(userIdClaim);
            var patient =await _patientService.GetPatientByUserId(userId);

            if (patient == null)
               return NotFound();

            return Ok(patient);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdatePatientProfile([FromBody] PatientProfileUpdateDTO updatedProfile)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User ID not found in token");
            Console.WriteLine(userIdClaim);
           
            var result  = await _patientService.UpdatePatientProfile(userIdClaim, updatedProfile);
            if (result == false)
            {
                return NotFound();
            }

            return Ok("user updated");
        }

        [HttpGet("booking/eligible")]
        public async Task<IActionResult> checkBookingEligible()
        {
            Console.WriteLine("=====================   CHECK BOOK ELIGIBLE");
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User ID not found in token");

           
            var result = await _bookingService.checkBookingEligible(userIdClaim);
            
            return Ok(!result);
        }

        [HttpPost("bookings")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequestDTO bookingDto)
        {
           // var userId = User.FindFirst("userId")?.Value;
          

            if (bookingDto == null) return BadRequest("Booking data is required");

            var result = await _bookingService.CreateBookingAsync(bookingDto);
            if (result == null) return BadRequest(new { message = "Unable to create booking" });

            return Ok(result);
        }

        //        [
        //        { "time": "2025-10-08T09:00:00", "available": true },
        //        { "time": "2025-10-08T10:00:00", "available": false },
        //        { "time": "2025-10-08T11:00:00", "available": true }
        //      ]

        [HttpGet("available-slots")] // GET /available-slots? date = 2025 - 10 - 08
        public async Task<IActionResult> GetAvailableSlots([FromQuery] DateTime date)
        {
            if (date == default) return BadRequest("Invalid date");

            var response = await _bookingService.GetAvailableSlotsAsync(date);

            if (!response.AvailableSlots.Any() && response.Vacations.Any())
                return Ok(new
                {
                    Message = "Clinic is closed for vacation",
                    Vacations = response.Vacations
                });

            return Ok(response);
        }

        //[HttpGet("bookings")]
        //public async Task<IActionResult> GetAllBookingsByPatint()
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (string.IsNullOrEmpty(userIdClaim))
        //        return Unauthorized("User ID not found in token");

        //    var userId = userIdClaim;
        //    var result = await _bookingService.GetBookingsByPatientAsync(userId);
        //    if(result ==  null) return NotFound();
        //    return Ok(result);
        //}


    }
}
