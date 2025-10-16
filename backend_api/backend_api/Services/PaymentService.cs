using backend_api.DTOs;
using backend_api.Models;
using backend_api.Repositories;
using Stripe;

namespace backend_api.Services
{
    public class PaymentService:IPaymentService
    {
        private readonly ICommonRepository<Payment> _PaymentRepository;

        public PaymentService(ICommonRepository<Payment> repository, IConfiguration config)
        {
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
            _PaymentRepository = repository;

        }


        public async Task<PaymentResponseDTO> CreatePaymentIntent(PaymentRequestDTO dto)
        {
            // 1️⃣ Create Stripe PaymentIntent
            var options = new PaymentIntentCreateOptions
            {
                Amount = dto.AmountCents,
                Currency = dto.Currency,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true
                }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            // 2️⃣ Save Payment in DB (BookingId null for now)
            var payment = new Payment
            {
                //BookingId = null,  // 👈 null for now
                AmountCents = dto.AmountCents,
                Currency = dto.Currency,
                StripePaymentIntentId = intent.Id,
                Status = PaymentStatus.Created,
                CreatedAt = DateTime.UtcNow
            };

            await _PaymentRepository.AddAsync(payment);

            return new PaymentResponseDTO
            {
                ClientSecret = intent.ClientSecret,
                PaymentIntentId = intent.Id,
                Status = payment.Status,
                AmountCents = payment.AmountCents,
                Currency = payment.Currency,
                CreatedAt = payment.CreatedAt
            };
        }


        // 🔹 Update Payment Status (for webhook or manual update)
        public async Task UpdatePaymentStatusAsync(string paymentIntentId, PaymentStatus status)
        {
            var payments = await _PaymentRepository.GetAllAsync();
            var payment = payments.FirstOrDefault(p => p.StripePaymentIntentId == paymentIntentId);

            if (payment != null)
            {
                payment.Status = status;
                payment.UpdatedAt = DateTime.UtcNow;

                await _PaymentRepository.UpdateAsync(payment);
            }
        }


    }
}

