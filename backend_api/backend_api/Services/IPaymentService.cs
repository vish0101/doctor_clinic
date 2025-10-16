using backend_api.DTOs;
using backend_api.Models;

namespace backend_api.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDTO> CreatePaymentIntent(PaymentRequestDTO dto);
        Task UpdatePaymentStatusAsync(string paymentIntentId, PaymentStatus status);
    }
}
