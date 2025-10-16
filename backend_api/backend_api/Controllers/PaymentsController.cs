using backend_api.DTOs;
using backend_api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_api.Controllers
{
    [Route("api/payment")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // ✅ Endpoint to create a payment
        [HttpPost("create-intent")]
        public async Task<ActionResult<PaymentResponseDTO>> CreatePayment([FromBody] PaymentRequestDTO dto)
        {
            // 1️⃣ Call service to create Stripe PaymentIntent + save Payment in DB
            var paymentResponse = await _paymentService.CreatePaymentIntent(dto);

            // 2️⃣ Return client secret to frontend for Stripe.js
            return Ok(paymentResponse);
        }
    }
}
