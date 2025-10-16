using backend_api.DTOs;
using backend_api.Models;

namespace backend_api.Services
{
    public interface IBookingService
    {
        Task<BookingResponseDTO> CreateBookingAsync(BookingRequestDTO bookingDto);
        //Task<BookingResponseDTO?> GetBookingByIdAsync(int bookingId);
        Task<List<BookingResponseDTO>> GetBookingsByPatientAsync(string patientUserId);
        Task<List<BookingResponseDTO>> GetAllBookingsAsync();
        Task<bool> checkBookingEligible(string userId);
       

        //Task<List<BookingResponseDTO>> GetBookingsAsync(string userId);
        Task<BookingResponseDTO> UpdateBookingStatusAsync(int bookingId, BookingStatus status, bool updatedByDoctor);

        Task<BookingAvailabilityResponseDTO> GetAvailableSlotsAsync(DateTime date);

        Task<UpdateBookingResponse> UpdateBookingAsync(int id, UpdateBookingDto dto);
    }
}
