using backend_api.Models;
using backend_api.Services;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace backend_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StripeWebhookController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IConfiguration _configuration;

        public StripeWebhookController(IPaymentService paymentService, IConfiguration configuration)
        {
            _paymentService = paymentService;
            _configuration = configuration;
        }

        //[HttpPost("webhook")]
        //public async Task<IActionResult> StripeWebhook()
        //{
        //    var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        //    var endpointSecret = _configuration["Stripe:WebhookSecret"];
        //    Event stripeEvent;

        //    try
        //    {
        //        var signatureHeader = Request.Headers["Stripe-Signature"];
        //        stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, endpointSecret);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest($"Webhook error: {ex.Message}");
        //    }

        //    // ✅ Use string literals for event types
        //    if (stripeEvent.Type == "payment_intent.succeeded")
        //    {
        //        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        //        await _paymentService.UpdatePaymentStatusAsync(paymentIntent.Id, PaymentStatus.Succeeded);
        //    }
        //    else if (stripeEvent.Type == "payment_intent.payment_failed")
        //    {
        //        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        //        await _paymentService.UpdatePaymentStatusAsync(paymentIntent.Id, PaymentStatus.Failed);
        //    }

        //    return Ok();
        //}
    }
}
