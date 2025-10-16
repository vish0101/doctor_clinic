using backend_api.DTOs;
using backend_api.ExceptionHandler;
using backend_api.Models;
using backend_api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace backend_api.Controllers
{
    [Route("api/doctor")]
    [ApiController]
    [Authorize(Roles ="Doctor")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;
        private readonly IDoctorSettingService _doctorSettingService;
        private readonly IBookingService _bookingService;
        private readonly IDoctorVacationService _doctorVacationService;
        public DoctorsController(IDoctorService doctorService,  IPatientService patientService, 
            IDoctorSettingService doctorSettingService,  IBookingService  bookingService,
            IDoctorVacationService doctorVacationService
            )
        {
            _doctorService = doctorService;
            _patientService = patientService;
            _doctorSettingService = doctorSettingService;
            _bookingService = bookingService;
            _doctorVacationService = doctorVacationService;
        }

        [HttpGet("patients")]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _doctorService.GetAllPatientsAsync();
            if (patients == null)
                throw new NotFoundException("No patients found");

            return Ok(patients);

           //return Ok(patients ?? new List<PatientDTO>());
        }

        [HttpPut("patients/{patientId}/block_unblock")]
        public async Task<IActionResult> PatientsBlockUnblock(Guid patientId)
        {  
            var result = await _doctorService.BlockUnblockPatientAsync(patientId);
            if (!result)
                throw new NotFoundException("Patient not found");

            return Ok(new { Message = "Patient block status updated successfully." });
        }

        [HttpGet("settings")]
        public async Task<IActionResult> GetDoctorSetting()
        {
            var setting = await _doctorSettingService.GetDoctorSettingAsync();
            if (setting == null)
                throw new NotFoundException("Settings not found");
            return Ok(setting);
        }

        [HttpPut("settings")]
        public async Task<IActionResult> UpdateDoctorSetting([FromBody] UpdateDoctorSettingDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _doctorSettingService.UpdateDoctorSettingAsync(dto);

            return Ok(updated);
        }

        


        [HttpGet("vacations")]
        public async Task<IActionResult> GetVacations()
        {
            var vacations = await _doctorVacationService.GetVacationsAsync();
            return Ok(vacations);
        }

        [HttpPost("vacations")]
        public async Task<IActionResult> AddVacation([FromBody] DoctorVacationDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var vacation = await _doctorVacationService.AddVacationAsync(dto);
            return Ok(vacation);
        }

        [HttpDelete("vacations/{id}")]
        public async Task<IActionResult> DeleteVacation(int id)
        {
            var result = await _doctorVacationService.DeleteVacationAsync(id);
            if (!result) return NotFound();

            return Ok(new { Message = "Vacation deleted successfully" });
        }



        //===============================================================
        [HttpPost("settings/check-conflict")]
        public async Task<IActionResult> CheckConflict([FromBody] CheckDoctorSettingConflictDTO dto)
        {
            if (dto == null)
                return BadRequest(new { Message = "Invalid request" });

            bool hasConflict = await _doctorSettingService.CheckConflictAsync(dto);


            return Ok(new { Conflict = hasConflict });  //true false
        }


        //========================================================

        ////doctor/bookingss
        //[HttpGet("bookings")]
        //public async Task<IActionResult> GetAllAppointment()
        //{
        //    var result = await _bookingService.GetAllBookingsAsync();
        //    if (result == null) return NotFound();
        //    return Ok(result);
        //}


        //[HttpPut("booking/{bookingId}/status")]
        //public async Task<IActionResult> UpdateBookingStatus(int bookingId, [FromBody] UpdateBookingStatusDTO dto)
        //{
        //    var updatedBooking = await _bookingService.UpdateBookingStatusAsync(bookingId, dto.Status);
        //    Console.WriteLine("====================================   "+dto.Status);
        //    if (updatedBooking == null) return NotFound();
        //    return Ok(updatedBooking);
        //}
    }
}
