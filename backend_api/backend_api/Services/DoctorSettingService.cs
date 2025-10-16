using backend_api.DTOs;
using backend_api.Models;
using backend_api.Repositories;
using NuGet.Protocol.Core.Types;

namespace backend_api.Services
{
    public class DoctorSettingService: IDoctorSettingService
    {
        private readonly IDoctorSettingRepository _doctorSettingRepository;
        private readonly IDoctorVacationRepository _doctorVacationRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ICommonRepository<Payment> _paymentRepository;

        public DoctorSettingService(IDoctorSettingRepository doctorSettingRepository,
            IDoctorVacationRepository doctorVacationRepository,
            IBookingRepository bookingRepository,
            ICommonRepository<Payment> commonRepository)
        {
            _doctorSettingRepository = doctorSettingRepository;
            _doctorVacationRepository = doctorVacationRepository;
            _bookingRepository = bookingRepository;
            _paymentRepository = commonRepository;
        }

        public async Task<DoctorSettingResponseDTO?> GetDoctorSettingAsync()
        {
            var setting = await _doctorSettingRepository.GetAsync();

            Console.WriteLine("========================================="+setting.DoctorId);
            if (setting == null) return null;

            return new DoctorSettingResponseDTO
            {
                ClinicStartTime = setting.ClinicStartTime,
                ClinicEndTime = setting.ClinicEndTime,
                SlotDurationMinutes = setting.SlotDurationMinutes,
                AdvanceBookingDays = setting.AdvanceBookingDays,
                CreatedAt = setting.CreatedAt,
                Vacations = (setting.Vacations ?? new List<DoctorVacation>()).Select(v => new DoctorVacationDTO
                {
                    StartDate = v.StartDate,
                    EndDate = v.EndDate,
                    Reason = v.Reason
                }).ToList()

                //var vacationsDto = (setting.Vacations ?? new List<Vacation>()).Select(v => new DoctorVacationDTO
                //{
                //    StartDate = v.StartDate,
                //    EndDate = v.EndDate,
                //    Reason = v.Reason
                //}).ToList();
            };
        }

        //public async Task<DoctorSetting> UpdateDoctorSettingAsync(UpdateDoctorSettingDTO dto)
        //{
        //    var setting = await _doctorSettingRepository.GetAsync();

        //    if (setting == null)
        //    {
        //        setting = new DoctorSetting
        //        {
        //            ClinicStartTime = dto.ClinicStartTime,
        //            ClinicEndTime = dto.ClinicEndTime,
        //            SlotDurationMinutes = dto.SlotDurationMinutes,
        //            AdvanceBookingDays = dto.AdvanceBookingDays
        //        };
        //        await _doctorSettingRepository.AddAsync(setting);
        //    }
        //    else
        //    {
        //        setting.ClinicStartTime = dto.ClinicStartTime;
        //        setting.ClinicEndTime = dto.ClinicEndTime;
        //        setting.SlotDurationMinutes = dto.SlotDurationMinutes;
        //        setting.AdvanceBookingDays = dto.AdvanceBookingDays;

        //        await _doctorSettingRepository.UpdateAsync(setting);
        //    }
        //    return setting;
        //}


        public async Task<DoctorSetting> UpdateDoctorSettingAsync(UpdateDoctorSettingDTO dto)
        {
            // 1️⃣ Get the single doctor setting (if exists)
            var setting = await _doctorSettingRepository.GetAsync();

            if (setting != null)
            {
                // 2️⃣ Find future bookings that will be invalid after the update
                var allBookings = await _bookingRepository.GetAllAsync();
                var bookingsToReject = allBookings
                    .Where(b => b.AppointmentDateTime >= DateTime.UtcNow &&
                                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed) &&
                                (
                                    // Booking time outside new clinic hours
                                    b.AppointmentDateTime.TimeOfDay < dto.ClinicStartTime ||
                                    b.AppointmentDateTime.TimeOfDay >= dto.ClinicEndTime
                                    ||
                                    // Booking exceeds new advance booking days
                                    (b.AppointmentDateTime - DateTime.UtcNow).TotalDays > dto.AdvanceBookingDays
                                ))
                    .ToList();

                // 3️⃣ Mark affected bookings as Rejected
                foreach (var booking in bookingsToReject)
                {
                    booking.Status = BookingStatus.Rejected;
                    booking.UpdatedAt = DateTime.UtcNow;
                    await _bookingRepository.UpdateAsync(booking);

                    // Optionally, you can also keep payment record or mark it as refunded if needed
                }

                // 4️⃣ Update the single doctor setting
                setting.ClinicStartTime = dto.ClinicStartTime;
                setting.ClinicEndTime = dto.ClinicEndTime;
                setting.SlotDurationMinutes = dto.SlotDurationMinutes;
                setting.AdvanceBookingDays = dto.AdvanceBookingDays;

                await _doctorSettingRepository.UpdateAsync(setting);
            }
            else
            {
                // 5️⃣ If no setting exists (rare case), create it
                setting = new DoctorSetting
                {
                    ClinicStartTime = dto.ClinicStartTime,
                    ClinicEndTime = dto.ClinicEndTime,
                    SlotDurationMinutes = dto.SlotDurationMinutes,
                    AdvanceBookingDays = dto.AdvanceBookingDays
                };
                await _doctorSettingRepository.AddAsync(setting);
            }

            return setting;
        }


        //check conflict
        public async Task<bool> CheckConflictAsync(CheckDoctorSettingConflictDTO dto)
        {
            // Fetch all bookings
            var allBookings = await _bookingRepository.GetAllAsync();

            // Only consider future bookings that are confirmed or pending
            var bookings = allBookings?
                .Where(b => b.AppointmentDateTime >= DateTime.UtcNow &&
                            (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed))
                .ToList() ?? new List<Booking>();

            Console.WriteLine("============================"+bookings.First());
            foreach (var booking in bookings)
            {
                Console.WriteLine(booking.Id+"=========================="+booking.AppointmentDateTime);
                // 1️⃣ Clinic hours conflict
                if (dto.ClinicStartTime.HasValue && dto.ClinicEndTime.HasValue)
                {
                    var appointmentTime = booking.AppointmentDateTime.TimeOfDay;
                    if (appointmentTime < dto.ClinicStartTime.Value || appointmentTime >= dto.ClinicEndTime.Value)
                    {
                        return true;
                    }
                }

                // 2️⃣ Advance booking days conflict
                if (dto.AdvanceBookingDays.HasValue)
                {
                    if ((booking.AppointmentDateTime - DateTime.UtcNow).TotalDays > dto.AdvanceBookingDays.Value)
                    {
                        return true;
                    }
                }

                // 3️⃣ Vacation overlap conflict
                if (dto.VacationStart.HasValue && dto.VacationEnd.HasValue)
                {
                    var appointmentDate = booking.AppointmentDateTime.Date;
                    if (appointmentDate >= dto.VacationStart.Value.Date && appointmentDate <= dto.VacationEnd.Value.Date)
                    {
                        return true;
                    }
                }
            }

            return false; // No conflicts
        }
    }
}



//// ================= Update Doctor Setting =================
//public async Task<DoctorSetting> UpdateDoctorSettingAsync(UpdateDoctorSettingDTO dto)
//{
//    // Check conflicts
//    var conflictDto = new CheckDoctorSettingConflictDTO
//    {
//        ClinicStartTime = dto.ClinicStartTime,
//        ClinicEndTime = dto.ClinicEndTime,
//        AdvanceBookingDays = dto.AdvanceBookingDays
//    };

//    if (await CheckConflictAsync(conflictDto))
//        throw new InvalidOperationException("Updating settings conflicts with existing appointments.");

//    // Fetch or create setting
//    var setting = await _doctorSettingRepository.GetAsync();
//    if (setting == null)
//    {
//        setting = new DoctorSetting
//        {
//            ClinicStartTime = dto.ClinicStartTime,
//            ClinicEndTime = dto.ClinicEndTime,
//            SlotDurationMinutes = dto.SlotDurationMinutes,
//            AdvanceBookingDays = dto.AdvanceBookingDays
//        };
//        await _doctorSettingRepository.AddAsync(setting);
//    }
//    else
//    {
//        setting.ClinicStartTime = dto.ClinicStartTime;
//        setting.ClinicEndTime = dto.ClinicEndTime;
//        setting.SlotDurationMinutes = dto.SlotDurationMinutes;
//        setting.AdvanceBookingDays = dto.AdvanceBookingDays;

//        await _doctorSettingRepository.UpdateAsync(setting);
//    }

//    return setting;
//}

//// ================= Add Vacation =================
//public async Task<DoctorVacation> AddVacationAsync(DoctorVacationDTO dto)
//{
//    // Check conflicts with existing bookings
//    var conflictDto = new CheckDoctorSettingConflictDTO
//    {
//        VacationStart = dto.StartDate,
//        VacationEnd = dto.EndDate
//    };

//    if (await CheckConflictAsync(conflictDto))
//        throw new InvalidOperationException("Vacation overlaps with existing appointments.");

//    var vacation = new DoctorVacation
//    {
//        StartDate = dto.StartDate,
//        EndDate = dto.EndDate,
//        Reason = dto.Reason
//    };

//    await _doctorVacationRepository.AddAsync(vacation);
//    return vacation;
//}
//    }
