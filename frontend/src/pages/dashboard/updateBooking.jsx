import React, { useState, useEffect } from "react";
import {
  Dialog,
  DialogHeader,
  DialogBody,
  DialogFooter,
  Button,
  Textarea,
  Input,
  Spinner,
  Tooltip,
} from "@material-tailwind/react";
import apiClient from "@/api/axios";

export function UpdateBookingModal({ booking, isOpen, onClose, onUpdate }) {
  const [reason, setReason] = useState("");
  const [appointmentDate, setAppointmentDate] = useState("");
  const [availableSlots, setAvailableSlots] = useState([]);
  const [selectedSlot, setSelectedSlot] = useState("");
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  // Initialize form when booking changes
  useEffect(() => {
    if (booking) {
      setReason(booking.reason);
      setAppointmentDate(new Date(booking.appointmentDateTime).toISOString().slice(0, 10));
      setSelectedSlot(new Date(booking.appointmentDateTime).toISOString());
      setAvailableSlots([]);
      setMessage("");
    }
  }, [booking]);

  // Fetch available slots when date changes
  useEffect(() => {
    const fetchSlots = async () => {
      if (!appointmentDate) return;

      const today = new Date().toISOString().slice(0, 10);
      if (appointmentDate === today) {
        setAvailableSlots([]);
        setMessage("Cannot select today's date for update.");
        return;
      }

      try {
        const res = await apiClient.get("/patient/available-slots", { params: { date: appointmentDate } });
        const slots = res.data.availableSlots || [];
        setAvailableSlots(slots);
        setMessage(slots.length === 0 ? "No available slots on this date." : "");
      } catch (error) {
        console.error(error);
        setMessage("Failed to fetch available slots.");
      }
    };

    fetchSlots();
  }, [appointmentDate]);

  const handleUpdate = async () => {
    if (!reason || !selectedSlot) {
      setMessage("Please fill all fields and select a time slot.");
      return;
    }

    setLoading(true);
    setMessage("");

    try {
      // Update booking on server
      await apiClient.put(`/bookings/${booking.id}`, {
        reason,
        appointmentDateTime: selectedSlot,
      });

      // Return only updated fields to parent
      onUpdate({ id: booking.id, reason, appointmentDateTime: selectedSlot });
      setMessage("Booking updated successfully");
      setTimeout(onClose, 1000);
    } catch (error) {
      console.error(error);
      setMessage(error.response?.data?.message || "Failed to update booking");
    } finally {
      setLoading(false);
    }
  };

  if (!booking) return null;

  return (
    <Dialog open={isOpen} handler={onClose} size="sm" container={document.body}>
      <DialogHeader>Update Booking</DialogHeader>
      <DialogBody className="space-y-4">
        {message && (
          <div className={`p-2 rounded text-sm ${message.toLowerCase().includes("success") ? "bg-green-50 text-green-700" : "bg-red-50 text-red-700"}`}>
            {message}
          </div>
        )}

        <Textarea
          label="Reason"
          value={reason}
          onChange={(e) => setReason(e.target.value)}
          maxLength={500}
          rows={3}
        />

        <Input
          type="date"
          label="Appointment Date"
          value={appointmentDate}
          onChange={(e) => setAppointmentDate(e.target.value)}
          min={new Date().toISOString().slice(0, 10)}
        />

        {availableSlots.length > 0 && (
          <div>
            <p className="font-medium mb-1">Available Slots:</p>
            <div className="flex flex-wrap gap-2">
              {availableSlots.map((slot) => (
                <Tooltip key={slot.time} content="Click to select">
                  <Button
                    size="sm"
                    color={selectedSlot === slot.time ? "blue" : "blue-gray"}
                    variant={selectedSlot === slot.time ? "filled" : "outlined"}
                    onClick={() => setSelectedSlot(slot.time)}
                  >
                    {new Date(slot.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}
                  </Button>
                </Tooltip>
              ))}
            </div>
          </div>
        )}
      </DialogBody>

      <DialogFooter>
        <Button variant="outlined" color="blue-gray" onClick={onClose}>
          Cancel
        </Button>
        <Button color="blue" onClick={handleUpdate} disabled={loading}>
          {loading ? <Spinner className="h-4 w-4" /> : "Update"}
        </Button>
      </DialogFooter>
    </Dialog>
  );
}
