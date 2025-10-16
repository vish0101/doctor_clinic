import React, { useState, useEffect } from "react";
import {
  Card,
  CardHeader,
  CardBody,
  CardFooter,
  Typography,
  Button,
  Textarea,
  Input,
  Spinner,
  Tooltip,
} from "@material-tailwind/react";
import { CalendarDaysIcon, ClockIcon, CheckCircleIcon, ExclamationTriangleIcon } from "@heroicons/react/24/solid";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import apiClient from "@/api/axios";
import PaymentFormWrapper from "./PaymentForm";

export default function AppointmentBooking() {
  const { user } = useAuth();
  const navigate = useNavigate();

  const [reason, setReason] = useState("");
  const [appointmentDate, setAppointmentDate] = useState("");
  const [availableSlots, setAvailableSlots] = useState([]);
  const [selectedSlot, setSelectedSlot] = useState("");
  const [eligible, setEligible] = useState(null);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);
  const [showPayment, setShowPayment] = useState(false);
  const [paymentIntentId, setPaymentIntentId] = useState("");

  // ✅ Check eligibility
  useEffect(() => {
    const checkEligibility = async () => {
      try {
        const res = await apiClient.get("/patient/booking/eligible");
        setEligible(res.data === true);
      } catch (err) {
        console.error(err);
        setEligible(false);
        setMessage("Error verifying eligibility.");
      }
    };
    checkEligibility();
  }, []);

  // ✅ Fetch slots
  useEffect(() => {
    if (!appointmentDate || !eligible) return;

    const fetchSlots = async () => {
      try {
        const res = await apiClient.get("/patient/available-slots", { params: { date: appointmentDate } });
        setAvailableSlots(res.data.availableSlots || []);
      } catch (err) {
        console.error(err);
        setAvailableSlots([]);
        setMessage("Failed to fetch slots.");
      }
    };
    fetchSlots();
  }, [appointmentDate, eligible]);

  // ✅ Proceed to payment
  const handleProceedToPayment = () => {
    if (!reason || !selectedSlot) {
      setMessage("Please fill all fields and select a time slot.");
      return;
    }
    setShowPayment(true);
  };

  // ✅ After payment success, create booking
  const handlePaymentSuccess = async (paymentId) => {
    setPaymentIntentId(paymentId);
    setLoading(true);
    setMessage("");

    try {
      await apiClient.post("/patient/bookings", {
        patientUserId: user.id,
        reason,
        appointmentDateTime: selectedSlot,
        paymentIntentId: paymentId,
      });

      setMessage("Booking successful!");
      setTimeout(() => navigate("/dashboard/appointmentList"), 1500);
    } catch (err) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to book appointment.");
    } finally {
      setLoading(false);
      setShowPayment(false);
    }
  };

  if (eligible === null)
    return (
      <div className="flex justify-center items-center h-[60vh]">
        <Spinner className="h-10 w-10 text-blue-600" />
      </div>
    );

  return (
    <div className="mx-auto mt-8 max-w-3xl">
      <Card className="border shadow-md">
        <CardHeader
          variant="gradient"
          color={eligible ? "blue" : "red"}
          floated={false}
          shadow={false}
          className="flex items-center gap-3 px-6 py-4"
        >
          {eligible ? <CalendarDaysIcon className="h-6 w-6 text-white" /> : <ExclamationTriangleIcon className="h-6 w-6 text-white" />}
          <Typography variant="h5" color="white">
            {eligible ? "Book an Appointment" : "Booking Not Allowed"}
          </Typography>
        </CardHeader>

        <CardBody className="space-y-6">
          {!eligible ? (
            <div className="p-4 rounded-md bg-red-50 border border-red-200">
              <Typography variant="h6" color="red">
                You already have an active appointment.
              </Typography>
            </div>
          ) : showPayment ? (
            <PaymentFormWrapper
              amountCents={500}
              currency="INR"
              onPaymentSuccess={handlePaymentSuccess}
              onCancel={() => setShowPayment(false)}
            />
          ) : (
            <>
              {message && (
                <div className={`p-3 rounded-md text-sm ${message.includes("successful") ? "bg-green-50 text-green-700 border-green-300" : "bg-red-50 text-red-700 border-red-300"}`}>
                  {message}
                </div>
              )}

              <Textarea label="Reason for Visit" value={reason} onChange={(e) => setReason(e.target.value)} rows={4} />

              <Input type="date" label="Appointment Date" value={appointmentDate} onChange={(e) => setAppointmentDate(e.target.value)} min={new Date().toISOString().slice(0, 10)} />

              {availableSlots.length > 0 && (
                <div>
                  <Typography variant="small" color="blue-gray" className="mb-2 font-semibold">
                    Available Slots
                  </Typography>
                  <div className="flex flex-wrap gap-2">
                    {availableSlots.map((slot) => (
                      <Tooltip key={slot.time} content="Click to select">
                        <Button
                          size="sm"
                          color={slot.available ? (selectedSlot === slot.time ? "blue" : "blue-gray") : "gray"}
                          variant={slot.available ? "outlined" : "text"}
                          disabled={!slot.available}
                          onClick={() => slot.available && setSelectedSlot(slot.time)}
                        >
                          <ClockIcon className="h-4 w-4" />
                          {new Date(slot.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}
                        </Button>
                      </Tooltip>
                    ))}
                  </div>
                </div>
              )}
            </>
          )}
        </CardBody>

        {!showPayment && (
          <CardFooter className="flex justify-end gap-3 px-6 py-4 border-t border-blue-gray-50">
            <Button variant="outlined" color="blue-gray" onClick={() => navigate("/dashboard")}>
              Back
            </Button>
            <Button color="blue" onClick={handleProceedToPayment} disabled={loading || !eligible || !selectedSlot || !reason}>
              {loading ? <Spinner className="h-4 w-4" /> : "Proceed to Payment"}
              <CheckCircleIcon className="h-4 w-4" />
            </Button>
          </CardFooter>
        )}
      </Card>
    </div>
  );
}
