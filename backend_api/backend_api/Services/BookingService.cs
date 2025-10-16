using backend_api.DTOs;
using backend_api.Models;
using backend_api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace backend_api.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IDoctorSettingRepository _settingRepository;
        private readonly IDoctorVacationRepository _vacationRepository;
        private readonly ICommonRepository<Payment> _paymentRepository;
        private readonly IEmailService _emailService;

        public BookingService(IBookingRepository bookingRepository, IDoctorSettingRepository settingRepository,
            IDoctorVacationRepository doctorVacationRepository, ICommonRepository<Payment> paymentRepository,
            IEmailService emailService)
        {
            _bookingRepository = bookingRepository;
            _settingRepository = settingRepository;
            _vacationRepository = doctorVacationRepository;
            _paymentRepository = paymentRepository;
            _emailService = emailService;
        }

        public async Task<bool> checkBookingEligible(string userId)
        {
            var status = _bookingRepository.GetByPatientIdAsync(userId).Result
                .Where(b=>b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed || b.AppointmentDateTime.Date == DateTime.UtcNow).FirstOrDefault();

            if (status == null) {
                return false;
            }
            return true;
        }

        public async Task<BookingResponseDTO?> CreateBookingAsync(BookingRequestDTO bookingDto)
        {
            var patientAllbookings = await _bookingRepository.GetByPatientIdAsync(bookingDto.PatientUserId);
            var pendingBooking = patientAllbookings
                .FirstOrDefault(b => b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed);

            if (pendingBooking != null)
                return null; // Prevent duplicate bookings

            var booking = new Booking
            {
                PatientUserId = bookingDto.PatientUserId,
                Reason = bookingDto.Reason,
                AppointmentDateTime = bookingDto.AppointmentDateTime,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var savedBooking = await _bookingRepository.AddAsync(booking);

            // ✅ Link payment to booking (using StripePaymentIntentId)
            if (!string.IsNullOrEmpty(bookingDto.PaymentIntentId))
            {
                var payment = await _paymentRepository
                    .GetAll()
                    .FirstOrDefaultAsync(p => p.StripePaymentIntentId == bookingDto.PaymentIntentId);

                if (payment != null)
                {
                    payment.BookingId = savedBooking.Id;
                    payment.Status = PaymentStatus.Succeeded;
                    payment.UpdatedAt = DateTime.UtcNow;
                    await _paymentRepository.UpdateAsync(payment);
                }
            }

            savedBooking = await _bookingRepository.GetAll()
                .Include(b => b.Patient)
                .FirstOrDefaultAsync(b => b.Id == savedBooking.Id);

            return MapToResponse(savedBooking);
        }

        //public async Task<BookingResponseDTO?> GetBookingByIdAsync(int bookingId)
        //{
        //    var booking = await _bookingRepository.GetByIdAsync(bookingId);
        //    if (booking == null) return null;

        //    return MapToResponse(booking);
        //}

        public async Task<List<BookingResponseDTO>> GetAllBookingsAsync()
        {
            var bookingList = await _bookingRepository.GetAll()
                    .Include(b => b.Patient).ToListAsync();

            return bookingList.Select(MapToResponse).ToList();
        }

        public async Task<List<BookingResponseDTO>> GetBookingsByPatientAsync(string patientUserId)
        {
            var bookings = await _bookingRepository.GetByPatientIdAsync(patientUserId);

            return bookings.Select(MapToResponse).ToList();
        }


        private BookingResponseDTO MapToResponse(Booking booking)
        {
            Console.WriteLine("===========================================");
            //Console.WriteLine(booking.Patient.FirstName);

            return new BookingResponseDTO
            {
                Id = booking.Id,
                PatientUserId = booking.PatientUserId,
                PatientName = booking.Patient.FirstName + " " + booking.Patient.LastName,
                Reason = booking.Reason,
                AppointmentDateTime = booking.AppointmentDateTime,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                profileUrl = booking.Patient.ProfilePictureUrl,
                UpdatedAt = booking.UpdatedAt,
                Payment = booking.Payment == null ? null : new PaymentResponseDTO
                {
                    Id = booking.Payment.Id,
                    BookingId = booking.Payment.BookingId,
                    AmountCents = booking.Payment.AmountCents,
                    Currency = booking.Payment.Currency,
                    PaymentIntentId = booking.Payment.StripePaymentIntentId,
                    Status = booking.Payment.Status,
                    CreatedAt = booking.Payment.CreatedAt,
                    UpdatedAt = booking.Payment.UpdatedAt
                }
            };
        }


        public async Task<BookingResponseDTO> UpdateBookingStatusAsync(int bookingId, BookingStatus status, bool updatedByDoctor)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null) return null;

            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);

            // ✅ Prepare email
            string subject = $"Booking Status Updated to {status}";
            string body = $"Your appointment on {booking.AppointmentDateTime} has been updated to {status}.";

            if (updatedByDoctor)
            {
                // Doctor updated → send email to patient
                if (booking.Patient != null)
                {
                    await _emailService.SendEmailAsync(booking.Patient.Email, subject, body);
                }
            }
            else
            {
                // Patient updated → send email to doctor
                string doctorEmail = "abdulsohailmollick@gmail.com"; // Replace with real doctor email
                await _emailService.SendEmailAsync(doctorEmail, subject, body);
            }

            return MapToResponse(booking);
        }


        // Update booking status (for doctors)


        public async Task<BookingAvailabilityResponseDTO> GetAvailableSlotsAsync(DateTime date)
        {
            var response = new BookingAvailabilityResponseDTO();

            // 1. Get doctor setting
            var setting = await _settingRepository.GetAsync();
            if (setting == null) return response;

            // 2. Check advance booking limit
            var maxDate = DateTime.UtcNow.Date.AddDays(setting.AdvanceBookingDays);
            if (date.Date > maxDate) return response;

            var vacationToday = _vacationRepository.GetAll()
                .Where(v => date.Date >= v.StartDate.Date && date.Date <= v.EndDate.Date)
                .Select(v => new ClinicVacationDTO
                {
                    StartDate = v.StartDate,
                    EndDate = v.EndDate,
                    Reason = v.Reason
                })
                .ToList();

            response.Vacations = vacationToday;
            foreach (var vacation in vacationToday)
            {
                Console.WriteLine(vacation);
            }

            // 4. If vacation exists, no slots available
            if (vacationToday.Any()) return response;

            // 5. Generate slot times
            var start = date.Date.Add(setting.ClinicStartTime);
            var end = date.Date.Add(setting.ClinicEndTime);
            var slotDuration = TimeSpan.FromMinutes(setting.SlotDurationMinutes);

            for (var slotTime = start; slotTime < end; slotTime = slotTime.Add(slotDuration))
            {
                bool taken = await _bookingRepository.GetAll()
                    .AnyAsync(b => b.AppointmentDateTime == slotTime && b.Status != BookingStatus.Cancelled);

                response.AvailableSlots.Add(new BookingSlotDTO
                {
                    Time = slotTime,
                    Available = !taken
                });
            }

            return response;
        }


        public async Task<UpdateBookingResponse> UpdateBookingAsync(int id, UpdateBookingDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
                throw new Exception("Booking not found");

            // Prevent updating if the new appointment is on the same day
            if (DateTime.UtcNow == dto.AppointmentDateTime.Date)
                throw new Exception("Cannot update booking to the same day");

            // Check if the new appointment slot is already taken
            bool slotTaken = await _bookingRepository.ExistsAsync(
                b => b.Id != id && b.AppointmentDateTime == dto.AppointmentDateTime
            );
            if (slotTaken)
                throw new Exception("The chosen slot is already booked");

            // Restrict updates based on booking status
            if (booking.Status == BookingStatus.Rejected || booking.Status == BookingStatus.Completed)
                throw new Exception("Cannot update a rejected or completed booking");

            // Update fields
            booking.Reason = dto.Reason;
            booking.AppointmentDateTime = dto.AppointmentDateTime;
            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);

            // Map to response DTO
            var response = new UpdateBookingResponse
            {
                Id = booking.Id,
                PatientUserId = booking.PatientUserId,
                Reason = booking.Reason,
                AppointmentDateTime = booking.AppointmentDateTime
            };

            return response;
        }



    }
}
