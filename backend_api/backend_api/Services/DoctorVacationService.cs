using backend_api.DTOs;
using backend_api.Models;
using backend_api.Repositories;

namespace backend_api.Services
{
    public class DoctorVacationService:IDoctorVacationService
    {
        private readonly IDoctorSettingRepository _doctorSettingRepository;
        private readonly IDoctorVacationRepository _doctorVacationRepository;
        private readonly IBookingRepository _bookingRepository;

        public DoctorVacationService(IDoctorVacationRepository doctorVacationRepository,IDoctorSettingRepository doctorSettingRepository
            , IBookingRepository bookingRepository)
        {
            _doctorSettingRepository = doctorSettingRepository;
            _doctorVacationRepository = doctorVacationRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<List<DoctorVacationResponseDTO>> GetVacationsAsync()
        {
            var setting = await _doctorSettingRepository.GetAsync();
            if (setting == null) throw new Exception("Doctor setting not found");

            var vacations = await _doctorVacationRepository.GetAllAsync();
            return vacations
                .Where(v => v.DoctorSettingId == setting.Id)
                .Select(v => new DoctorVacationResponseDTO
                {
                    Id = v.Id,
                    StartDate = v.StartDate,
                    EndDate = v.EndDate,
                    Reason = v.Reason
                }).ToList();
        }

        public async Task<DoctorVacationResponseDTO> AddVacationAsync(DoctorVacationDTO dto)
        {
            // 1️⃣ Get the doctor setting
            var setting = await _doctorSettingRepository.GetAsync();
            if (setting == null) throw new Exception("Doctor setting not found");

            // 2️⃣ Create the vacation entity
            var vacation = new DoctorVacation
            {
                DoctorSettingId = setting.Id,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason
            };

            var savedVacation = await _doctorVacationRepository.AddAsync(vacation);

            // 3️⃣ Find all future bookings that overlap with this vacation
            var allBookings = await _bookingRepository.GetAllAsync();
            var bookingsToReject = allBookings
                .Where(b => b.AppointmentDateTime.Date >= dto.StartDate.Date &&
                            b.AppointmentDateTime.Date <= dto.EndDate.Date &&
                            (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed))
                .ToList();

            // 4️⃣ Mark affected bookings as Rejected
            foreach (var booking in bookingsToReject)
            {
                booking.Status = BookingStatus.Rejected;
                booking.UpdatedAt = DateTime.UtcNow;
                await _bookingRepository.UpdateAsync(booking);

                // Optionally, keep payment info or handle refund logic here
            }

            // 5️⃣ Return DTO
            return new DoctorVacationResponseDTO
            {
                Id = savedVacation.Id,
                StartDate = savedVacation.StartDate,
                EndDate = savedVacation.EndDate,
                Reason = savedVacation.Reason
            };
        }


        public async Task<bool> DeleteVacationAsync(int id)
        {
            return await _doctorVacationRepository.DeleteAsync(id);
        }
    }
}
