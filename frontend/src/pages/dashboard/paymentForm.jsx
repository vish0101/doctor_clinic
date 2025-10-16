import React, { useState } from "react";
import PropTypes from "prop-types";
import { loadStripe } from "@stripe/stripe-js";
import { Elements, CardElement, useStripe, useElements } from "@stripe/react-stripe-js";
import { Card, CardHeader, CardBody, Typography, Button, Spinner } from "@material-tailwind/react";
import apiClient from "@/api/axios";

// Load Stripe key from Vite env
const stripePromise = loadStripe(import.meta.env.VITE_STRIPE_PUBLISHABLE_KEY);

function PaymentForm({ amountCents, currency, onPaymentSuccess, onCancel }) {
  const stripe = useStripe();
  const elements = useElements();
  const [loading, setLoading] = useState(false);
  const [statusMsg, setStatusMsg] = useState("");

  const handlePayment = async () => {
    if (!stripe || !elements) return;
    setLoading(true);
    setStatusMsg("");

    try {
      // 1️⃣ Create PaymentIntent
      const { data } = await apiClient.post("/payment/create-intent", { amountCents, currency });

      if (!data?.clientSecret) throw new Error("ClientSecret not received");

      // 2️⃣ Confirm Payment via Stripe.js
      const result = await stripe.confirmCardPayment(data.clientSecret, {
        payment_method: { card: elements.getElement(CardElement) },
      });

      if (result.error) {
        setStatusMsg(`Payment failed: ${result.error.message}`);
      } else if (result.paymentIntent.status === "succeeded") {
        setStatusMsg("Payment successful!");
        if (onPaymentSuccess) onPaymentSuccess(result.paymentIntent.id);
      }
    } catch (err) {
      console.error(err);
      setStatusMsg("Error processing payment.");
    }

    setLoading(false);
  };

  return (
    <Card color="transparent" shadow={false}>
      <CardHeader color="transparent" shadow={false} floated={false} className="mx-0 mt-0 mb-4">
        <Typography variant="h6" color="blue-gray">
          Payment
        </Typography>
      </CardHeader>

      <CardBody className="p-0">
        <Typography variant="small" className="font-normal text-blue-gray-500 mb-4">
          Amount: ₹{(amountCents / 100).toFixed(2)} {currency.toUpperCase()}
        </Typography>

        <div className="border p-3 rounded mb-4">
          <CardElement options={{ hidePostalCode: true }} />
        </div>

        <div className="flex gap-2">
          <Button color="blue" onClick={handlePayment} disabled={loading || !stripe}>
            {loading ? <Spinner size="sm" /> : `Pay ₹${(amountCents / 100).toFixed(2)}`}
          </Button>
          {onCancel && (
            <Button variant="outlined" onClick={onCancel} disabled={loading}>
              Cancel
            </Button>
          )}
        </div>

        {statusMsg && (
          <Typography
            variant="small"
            className={`mt-4 font-medium ${
              statusMsg.includes("successful") ? "text-green-600" : "text-red-600"
            }`}
          >
            {statusMsg}
          </Typography>
        )}
      </CardBody>
    </Card>
  );
}

PaymentForm.propTypes = {
  amountCents: PropTypes.number.isRequired,
  currency: PropTypes.string,
  onPaymentSuccess: PropTypes.func,
  onCancel: PropTypes.func,
};

export default function PaymentFormWrapper(props) {
  return (
    <Elements stripe={stripePromise}>
      <PaymentForm {...props} />
    </Elements>
  );
}
